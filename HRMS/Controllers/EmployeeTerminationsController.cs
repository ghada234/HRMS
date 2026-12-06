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



namespace HRMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TerminationController : BaseApiController
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly Repository.IGenericRepository<DAL.Employee> _RepoEmployee;
        private readonly Repository.IUnitOfWork<HRMSContext> _UnitOfWork;
        private readonly Repository.IGenericRepository<DAL.Termination> _RepoTermination;
        private readonly Repository.IGenericRepository<DAL.Employee_Termination> _Repo_Employee_Termination;
        public TerminationController(
            IWebHostEnvironment webHostEnvironment, IHttpContextAccessor httpContextAccessor,
            Repository.IUnitOfWork<HRMSContext> unitofwork
            , Repository.IGenericRepository<DAL.Termination> RepoTermination, Repository.IGenericRepository<DAL.Employee> RepoEmployee
            , Repository.IGenericRepository<DAL.Employee_Termination> Repo_Employee_Termination
            )
        {
            _webHostEnvironment = webHostEnvironment;
            _httpContextAccessor = httpContextAccessor;
            _UnitOfWork = unitofwork;
            _RepoTermination = RepoTermination;
            _RepoEmployee = RepoEmployee;
            _Repo_Employee_Termination = Repo_Employee_Termination;
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<DTO.Termination>> GetTerminationById(int Id)
        {
           
            
            var Termination = await _RepoTermination.All.Include(a => a.AddedByNavigation).Include(a => a.EmployeeTerminations).ThenInclude(b => b.Employee).Where(a => a.Id == Id).FirstOrDefaultAsync();


            List<int> Emplist = new List<int>();

            foreach (var item in Termination.EmployeeTerminations)
            {
                Emplist.Add(item.EmployeeId);
            }
            var mapper = MapperConfig.Termination();


            var CountriesToReturn = mapper.Map<DTO.Termination>(Termination);
            CountriesToReturn.EmpIds = Emplist;
               
            return Ok(CountriesToReturn);
        }
        [HttpGet]
        public async Task<ActionResult<IList<DTO.Termination>>> GetALL()
        {
            var Termination = await _RepoTermination.All.Include(a => a.AddedByNavigation).ToListAsync();
            var mapper = MapperConfig.Termination();
            var TerminationDTO = mapper.Map<IList<DTO.Termination>>(Termination);
            return Ok(TerminationDTO);
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult<IList<DTO.Termination>>> Delete(int id)
        {
            var Termination = await _RepoTermination.All.Where(a => a.Id == id).FirstOrDefaultAsync();
            if (Termination == null)
            {

                return NotFound();
            }
            _RepoTermination.Remove(Termination);
            await _UnitOfWork.SaveAsync();
            return Ok(GetALL());
        }
        [HttpPost]
        public async Task<ActionResult<DTO.Termination>> Insert(DTO.Termination TerminationDTO)
        {
            var Termination = new DAL.Termination
            {
                Describtion = TerminationDTO.Describtion,
                Title = TerminationDTO.Title,
                CreationDate = DateTime.Now,
                Date = TerminationDTO.Date,
                AddedBy = TerminationDTO.AddedBy,

            };
            foreach (var item in TerminationDTO.EmpIds)
            {
                Termination.EmployeeTerminations.Add(new DAL.Employee_Termination()
                {
                    EmployeeId = item,
                    TerminationId = Termination.Id,
                });
            }
            _RepoTermination.Add(Termination);
            var result = await _UnitOfWork.SaveAsync();
            if (result > 0)
            {
                var mapper = MapperConfig.Termination();
                var EmplyeeToReturn = mapper.Map<DTO.Termination>(Termination);
                return Ok(EmplyeeToReturn);
            }
            return BadRequest("can not add Termination");
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<DTO.Termination>> Update(int id, DTO.Termination TerminationDTO)
        {
            var Termination = await _RepoTermination.All.Include(a=>a.EmployeeTerminations).ThenInclude(a=>a.Employee).Where(a => a.Id == id).FirstOrDefaultAsync();
            if (Termination == null)
            {
                return NotFound();
            }
            Termination.Describtion = TerminationDTO.Describtion;
            Termination.Title = TerminationDTO.Title;
            Termination.Date = TerminationDTO.Date;
            _Repo_Employee_Termination.RemoveRange(Termination.EmployeeTerminations);
           

            List<DAL.Employee_Termination> _EmpTermination = new List<DAL.Employee_Termination>();
            foreach (var item in TerminationDTO.EmpIds)
            {
                Termination.EmployeeTerminations.Add(new DAL.Employee_Termination()
                {
                    EmployeeId = item,
                    TerminationId = Termination.Id,
                });
            }
           
            _RepoTermination.Update(Termination);
            var result = await _UnitOfWork.SaveAsync();
            if (result <= 0)
            {
                return BadRequest("couldn't update Termination");
            }
            return Ok(TerminationDTO);
        }
    }
}
