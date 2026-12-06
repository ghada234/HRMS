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
using Microsoft.VisualBasic;
using static System.Runtime.InteropServices.JavaScript.JSType;



namespace HRMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExitController : BaseApiController
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly Repository.IGenericRepository<DAL.Employee> _RepoEmployee;
        private readonly Repository.IUnitOfWork<HRMSContext> _UnitOfWork;
        private readonly Repository.IGenericRepository<DAL.EmployeeExit> _Repo_Employee_Exit;
        public ExitController(
            IWebHostEnvironment webHostEnvironment, IHttpContextAccessor httpContextAccessor,
            Repository.IUnitOfWork<HRMSContext> unitofwork
            , Repository.IGenericRepository<DAL.EmployeeExit> RepoExit, Repository.IGenericRepository<DAL.Employee> RepoEmployee
            )
        {
            _webHostEnvironment = webHostEnvironment;
            _httpContextAccessor = httpContextAccessor;
            _UnitOfWork = unitofwork;
            _RepoEmployee = RepoEmployee;
            _Repo_Employee_Exit = RepoExit;
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<DTO.EmployeeExit>> GetExitById(int Id)
        {
            var Exit = await _Repo_Employee_Exit.All.Include(a => a.AddedByNavigation).Include(a => a.Employee).Where(a => a.Id == Id).FirstOrDefaultAsync();
            var mapper = MapperConfig.Exit();
            var CountriesToReturn = mapper.Map<DTO.EmployeeExit>(Exit);
            return Ok(CountriesToReturn);
        }
        [HttpGet]
        public async Task<ActionResult<IList<DTO.EmployeeExit>>> GetALL()
        {
            var Exit = await _Repo_Employee_Exit.All.Include(a => a.AddedByNavigation).Include(a => a.Employee).ToListAsync();
            var mapper = MapperConfig.Exit();
            var ExitDTO = mapper.Map<IList<DTO.EmployeeExit>>(Exit);
            return Ok(ExitDTO);
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult<IList<DTO.EmployeeExit>>> Delete(int id)
        {
            var Exit = await _Repo_Employee_Exit.All.Include(a => a.AddedByNavigation).Include(a => a.Employee).Where(a => a.Id == id).FirstOrDefaultAsync();
            if (Exit == null)
            {

                return NotFound();
            }
            _Repo_Employee_Exit.Remove(Exit);
            await _UnitOfWork.SaveAsync();
            return Ok(GetALL());
        }
        [HttpPost]
        public async Task<ActionResult<DTO.EmployeeExit>> Insert(DTO.EmployeeExit ExitDTO)
        {
            var Exit = new DAL.EmployeeExit
            {
                Describtion = ExitDTO.Describtion,
                CreationDate = DateTime.Now,
                Date = ExitDTO.Date,
                EmployeeId = ExitDTO.EmployeeId,
                IsConductedInterview = ExitDTO.IsConductedInterview,
                Type = ExitDTO.Type,
                AddedBy = ExitDTO.AddedBy,
            };

            _Repo_Employee_Exit.Add(Exit);
            var result = await _UnitOfWork.SaveAsync();
            if (result > 0)
            {
                var mapper = MapperConfig.Exit();
                var EmplyeeToReturn = mapper.Map<DTO.EmployeeExit>(Exit);
                return Ok(EmplyeeToReturn);
            }
            return BadRequest("can not add Exit");
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<DTO.EmployeeExit>> Update(int id, DTO.EmployeeExit ExitDTO)
        {
            var Exit = await _Repo_Employee_Exit.All.Where(a => a.Id == id).FirstOrDefaultAsync();
            if (Exit == null)
            {
                return NotFound();
            }
            Exit.Describtion = ExitDTO.Describtion;
            Exit.Date = ExitDTO.Date;
            //Exit.AddedBy = 1;
            Exit.EmployeeId = ExitDTO.EmployeeId;
            Exit.IsConductedInterview = ExitDTO.IsConductedInterview;
            Exit.Type = ExitDTO.Type;


            _Repo_Employee_Exit.Add(Exit);
            _Repo_Employee_Exit.Update(Exit);
            var result = await _UnitOfWork.SaveAsync();
            if (result <= 0)
            {
                return BadRequest("couldn't update Exit");
            }
            return Ok(ExitDTO);
        }
    }
}
