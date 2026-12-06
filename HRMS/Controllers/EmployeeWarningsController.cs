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
    public class WarningController : BaseApiController
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly Repository.IGenericRepository<DAL.Employee> _RepoEmployee;
        private readonly Repository.IUnitOfWork<HRMSContext> _UnitOfWork;
        private readonly Repository.IGenericRepository<DAL.Warning> _RepoWarning;
        private readonly Repository.IGenericRepository<DAL.Employee_Warning> _Repo_Employee_Warning;
        public WarningController(
            IWebHostEnvironment webHostEnvironment, IHttpContextAccessor httpContextAccessor,
            Repository.IUnitOfWork<HRMSContext> unitofwork
            , Repository.IGenericRepository<DAL.Warning> RepoWarning, Repository.IGenericRepository<DAL.Employee> RepoEmployee
            , Repository.IGenericRepository<DAL.Employee_Warning> Repo_Employee_Warning
            )
        {
            _webHostEnvironment = webHostEnvironment;
            _httpContextAccessor = httpContextAccessor;
            _UnitOfWork = unitofwork;
            _RepoWarning = RepoWarning;
            _RepoEmployee = RepoEmployee;
            _Repo_Employee_Warning = Repo_Employee_Warning;
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<DTO.Warning>> GetWarningById(int Id)
        {
            var Warning = await _RepoWarning.All.Include(a => a.AddedByNavigation).Include(a=>a.EmployeeWarnings).ThenInclude(b=>b.Employee).Where(a => a.Id == Id).FirstOrDefaultAsync();
            var mapper = MapperConfig.Warning();

            List<int> Emplist = new List<int>();

         foreach (var item in Warning.EmployeeWarnings)
         {
                Emplist.Add(item.EmployeeId);
            }

            var WarningToReturn = mapper.Map<DTO.Warning>(Warning);
            WarningToReturn.EmpIds = Emplist;
           

            return Ok(WarningToReturn);


        }
        [HttpGet]
        public async Task<ActionResult<IList<DTO.Warning>>> GetALL()
        {
            var Warning = await _RepoWarning.All.Include(a => a.AddedByNavigation).ToListAsync();
            var mapper = MapperConfig.Warning();
            var WarningDTO = mapper.Map<IList<DTO.Warning>>(Warning);
            return Ok(WarningDTO);
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult<IList<DTO.Warning>>> Delete(int id)
        {
            var Warning = await _RepoWarning.All.Where(a => a.Id == id).FirstOrDefaultAsync();
            if (Warning == null)
            {

                return NotFound();
            }
            _RepoWarning.Remove(Warning);
            await _UnitOfWork.SaveAsync();
            return Ok(GetALL());
        }
        [HttpPost]
        public async Task<ActionResult<DTO.Warning>> Insert(DTO.Warning WarningDTO)
        {
            var Warning = new DAL.Warning
            {
                Describtion = WarningDTO.Describtion,
                Title = WarningDTO.Title,
                CreationDate = DateTime.Now,
                Date = WarningDTO.Date,
                AddedBy = WarningDTO.AddedBy,

            };
            _RepoWarning.Add(Warning);
            var resultone = await _UnitOfWork.SaveAsync();
            if (resultone <= 0) {

                  return BadRequest("can not add Warning");
            }
 
            List<DAL.Employee_Warning > emplyeewarninglist= new List<DAL.Employee_Warning>();
            foreach (var item in WarningDTO.EmpIds)
            {
                emplyeewarninglist.Add(new DAL.Employee_Warning() { 
                EmployeeId=item,
                WarningId = Warning.Id,

                });
                
            }

            Warning.EmployeeWarnings = emplyeewarninglist;

            _RepoWarning.Update(Warning);


            var result = await _UnitOfWork.SaveAsync();
            if (result > 0)
            {
                var mapper = MapperConfig.Warning();
                var EmplyeeToReturn = mapper.Map<DTO.Warning>(Warning);
                return Ok(EmplyeeToReturn);
            }
            return BadRequest("can not add Warning");
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<DTO.Warning>> Update(int id, DTO.Warning WarningDTO)
        {
            var Warning = await _RepoWarning.All.Where(a => a.Id == id).Include(a=>a.EmployeeWarnings).ThenInclude(a=>a.Employee).FirstOrDefaultAsync();
            if (Warning == null)
            {
                return NotFound();
            }
            Warning.Describtion = WarningDTO.Describtion;
            Warning.Title = WarningDTO.Title;
            Warning.Date = WarningDTO.Date;
            _Repo_Employee_Warning.RemoveRange(Warning.EmployeeWarnings);
         

            foreach (var item in WarningDTO.EmpIds)
            {
                Warning.EmployeeWarnings.Add(new DAL.Employee_Warning()
                {
                    EmployeeId = item,
                    WarningId = Warning.Id,
                });
            }
           
            _RepoWarning.Update(Warning);
            var result = await _UnitOfWork.SaveAsync();
            if (result <= 0)
            {
                return BadRequest("couldn't update Warning");
            }
            return Ok(WarningDTO);
        }
    }
}
