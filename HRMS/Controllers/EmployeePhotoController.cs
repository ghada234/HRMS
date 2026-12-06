using System.Diagnostics.Metrics;
using System.Net;
using AutoMapper;

using DAL;
using DTO;
using Helper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;



namespace HRMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeePhotoController : BaseApiController
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly Repository.IUnitOfWork<HRMSContext> _UnitOfWork;
        private readonly Repository.IGenericRepository<DAL.Employee> _RepoEmployee;
        public EmployeePhotoController(
            IWebHostEnvironment webHostEnvironment, IHttpContextAccessor httpContextAccessor,
            Repository.IUnitOfWork<HRMSContext> unitofwork, Repository.IGenericRepository<DAL.Employee> RepoEmployee)
        {
            _webHostEnvironment = webHostEnvironment;
            _httpContextAccessor = httpContextAccessor;
            _UnitOfWork = unitofwork;
            _RepoEmployee = RepoEmployee;
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<DTO.Employee>> GetEmployeeById(int Id)
        {
            var countrie = await _RepoEmployee.All.Where(a=>a.Id== Id).FirstOrDefaultAsync();
            var mapper = MapperConfig.InitializeAutomapperEmployee();
            var CountriesToReturn = mapper.Map<DTO.Employee>(countrie);
            return Ok(CountriesToReturn);
        }
        [HttpPost("{empid}")]
        public async Task<ActionResult<DTO.Employee>> Photo(int empid)
        {
            var employee = await _RepoEmployee.All.Where(a => a.Id == empid).FirstOrDefaultAsync();
            if (employee == null) 
            {
                return NotFound();
            }
            string _Path = string.Empty;
            if (Request.Form.Files.Count > 0)
            {
                List<IFormFile> postedFile = Request.Form.Files.ToList();
                foreach (var item in postedFile)
                {
                    string path = this._webHostEnvironment.WebRootPath + "/Upload/Employee/Photo/";
                    if (!Directory.Exists(path))
                    {
                        Directory.CreateDirectory(path);
                    }

                    string FileName = Path.Combine(Guid.NewGuid() + Path.GetExtension(item.FileName));
                    using (FileStream stream = new FileStream(path + FileName, FileMode.Create))
                    {
                        item.CopyTo(stream);
                        _Path = "/Upload/Employee/Photo/" + FileName;
                    }
                }

            }
            employee.PhotoPath = _Path;
            _RepoEmployee.Update(employee);
            var result = await _UnitOfWork.SaveAsync();
            var mapper = MapperConfig.InitializeAutomapperEmployee();
            var employeeDTO = mapper.Map<DTO.Employee>(employee);
            if (result <= 0)
            {
                return BadRequest("Couldn't Update Photo");
            }
            return Ok(employeeDTO);
        }
    }
}
