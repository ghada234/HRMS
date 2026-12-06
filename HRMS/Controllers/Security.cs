using Azure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.VisualBasic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using DAL;
using System.Collections.ObjectModel;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using Microsoft.AspNetCore.Hosting;
using Repository;
using Helper;
using Microsoft.IdentityModel.Tokens;
using static HRMS.Controllers.SecurityController;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Security.Cryptography;
using Azure.Core;
using static HRMS.Controllers.JWTAuth;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel;

namespace HRMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SecurityController : BaseApiController
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly Repository.IUnitOfWork<HRMSContext> _UnitOfWork;
        private readonly Repository.IGenericRepository<DAL.Employee> _RepoEmployee;
        private readonly Repository.IGenericRepository<DAL.Permission> _RepoPer;
        private readonly IConfiguration _Config;
        private readonly JWTAuth _JWT;
        public SecurityController(
            IWebHostEnvironment webHostEnvironment, IHttpContextAccessor httpContextAccessor,
            Repository.IUnitOfWork<HRMSContext> unitofwork,
            Repository.IGenericRepository<DAL.Permission> RepoPer,
            Repository.IGenericRepository<DAL.Employee> RepoEmployee, IConfiguration Config)
        {
            _webHostEnvironment = webHostEnvironment;
            _httpContextAccessor = httpContextAccessor;
            _UnitOfWork = unitofwork;
            _RepoPer = RepoPer;
            _RepoEmployee = RepoEmployee;
            _Config = Config;
            _JWT = new JWTAuth(_Config);
        }
        [HttpPost]
        public async Task<ActionResult<string>> Login(UserDTO _Sec)
        {
            var email = _Sec.Email;
            var password = _Sec.Password;
            var Emp = await _RepoEmployee.All.Where(a => a.Email.ToLower() == email.ToLower() && a.Password == password).FirstOrDefaultAsync();

            if (Emp == null)
            {
                return Ok("Email or Password wrong");
            }
            else
            {
                Employee _Object = new Employee();
                //=========================================================
                /// JWT Auth
                //=========================================================
                _JWT.CreatePasswordHash(_Sec.Password, out byte[] passwordHash, out byte[] passwordSalt);
                _Object.Email = _Sec.Email;
                _Object.PasswordHash = passwordHash;
                _Object.PasswordSalt = passwordSalt;
                _Object.Id = Emp.Id;
                _Object.Email = email;
                _Object.FirstName = Emp.FirstName;
                _Object.MiddleName = Emp.MiddleName;
                _Object.LastName = Emp.LastName;
                List<Employee.Permissiomns> _Pers = new List<Employee.Permissiomns>();
                foreach (var item in _RepoPer.All.Include(a => a.MenuItems).Where(a => a.ToEmployeeId == _Object.Id).ToList())
                {
                    Employee.Permissiomns _Page = new Employee.Permissiomns();
                    _Page.Insertion = item.CanInsert;
                    _Page.Delete = item.CanDelete;
                    _Page.View = item.CanView;
                    _Page.Edit = item.CanEdit;
                    _Page.MenuURL = item.MenuItems.NavigateUrl;
                    _Pers.Add(_Page);
                }
                _Object._Permissiomns = _Pers;
                string token = _JWT.CreateToken(_Object);
                return Ok(new { Token = token, DisplayName = _Object.FirstName + " " + _Object.MiddleName + " " + _Object.LastName });
            }
        }

        [HttpGet]
        [Route("api/[controller]")]
        public IActionResult GetCurrentUserInfo()
        {
            // Get the current user's claims
            var currentUser = HttpContext.User;

            // Extract specific claim values if needed
            var userId = currentUser.FindFirst("Id")?.Value;
            var userEmail = currentUser.FindFirst("Email")?.Value;
            var userDisplayName = currentUser.FindFirst("DisplayName")?.Value;

            // Do something with the user info
            return Ok(new
            {
                UserId = userId,
                Email = userEmail,
                DisplayName = userDisplayName
            });
        }
    }

    public class Employee
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; } = string.Empty;
        public byte[] PasswordHash { get; set; }
        public byte[] PasswordSalt { get; set; }
        public List<Permissiomns> _Permissiomns { get; set; }

        public class Permissiomns
        {
            private int _Id;
            private bool _View;
            private bool _Insertion;
            private bool _Edit;
            private bool _Delete;
            private string _MenuURL;

            public int Id { get => _Id; set => _Id = value; }
            public bool View { get => _View; set => _View = value; }
            public bool Insertion { get => _Insertion; set => _Insertion = value; }
            public bool Edit { get => _Edit; set => _Edit = value; }
            public bool Delete { get => _Delete; set => _Delete = value; }
            public string MenuURL { get => _MenuURL; set => _MenuURL = value; }
        }
    }
    public class JWTAuth
    {
        private readonly IConfiguration _Config;
        public JWTAuth(IConfiguration Config)
        {
            _Config = Config;
        }
        public class UserDTO
        {
            public string Email { get; set; }
            public string Password { get; set; }
        }

        public void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt)
        {
            using (var hmac = new HMACSHA512())
            {
                passwordSalt = hmac.Key;
                passwordHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
            }
        }
        public bool VerifyPasswordHash(string password, byte[] passwordHash, byte[] passwordSalt)
        {
            using (var hmac = new HMACSHA512(passwordSalt))
            {
                var computedHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
                return computedHash.SequenceEqual(passwordHash);
            }
        }
        public string CreateToken(Employee _EMP)
        {
            SymmetricSecurityKey key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(GetJwtSettings().Key));
            List<Claim> claims = new List<Claim>();

            claims.Add(new Claim("Id", _EMP.Id.ToString()));
            claims.Add(new Claim("Email", _EMP.Email));
            claims.Add(new Claim("Permission", JsonConvert.SerializeObject(_EMP._Permissiomns)));
            claims.Add(new Claim("DisplayName", _EMP.FirstName + " " + _EMP.MiddleName + " " + _EMP.LastName));
            /////////////
            ///add nameidentifier claimtypes
            claims.Add(new Claim(ClaimTypes.NameIdentifier, _EMP.Id.ToString()));


            // Create the JwtSecurityToken object
            var token = new JwtSecurityToken(
                  issuer: GetJwtSettings().Issuer,
                  audience: GetJwtSettings().Audience,
                  claims: claims,
                  notBefore: DateTime.UtcNow,
                  expires: DateTime.UtcNow.AddMinutes(
                      GetJwtSettings().MinutesToExpiration),
                  signingCredentials: new SigningCredentials(key,
                              SecurityAlgorithms.HmacSha512Signature)
                );
            // Create a string representation of the Jwt token
            return new JwtSecurityTokenHandler().WriteToken(token); ;
        }
        public JwtSettings GetJwtSettings()
        {
            JwtSettings settings = new JwtSettings();

            settings.Key = _Config.GetSection("JwtSettings:key").Value;
            settings.Audience = _Config.GetSection("JwtSettings:audience").Value;
            settings.Issuer = _Config.GetSection("JwtSettings:issuer").Value;
            settings.MinutesToExpiration =
             Convert.ToInt32(
                _Config.GetSection("JwtSettings:minutesToExpiration").Value);

            return settings;
        }
        public class JwtSettings
        {
            public string Key { get; set; }
            public string Issuer { get; set; }
            public string Audience { get; set; }
            public int MinutesToExpiration { get; set; }
        }
    }
}
