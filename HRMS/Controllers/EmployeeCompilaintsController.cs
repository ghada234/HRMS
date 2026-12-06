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
    public class CompilaintsController : BaseApiController
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly Repository.IGenericRepository<DAL.Employee> _RepoEmployee;
        private readonly Repository.IUnitOfWork<HRMSContext> _UnitOfWork;
        private readonly Repository.IGenericRepository<DAL.Complaint> _RepoCompilaints;
        private readonly Repository.IGenericRepository<DAL.Employee_Compilaint> _Repo_Employee_Compilaints;
        public CompilaintsController(
            IWebHostEnvironment webHostEnvironment, IHttpContextAccessor httpContextAccessor,
            Repository.IUnitOfWork<HRMSContext> unitofwork
            , Repository.IGenericRepository<DAL.Complaint> RepoCompilaints, Repository.IGenericRepository<DAL.Employee> RepoEmployee
            , Repository.IGenericRepository<DAL.Employee_Compilaint> Repo_Employee_Compilaints
            )
        {
            _webHostEnvironment = webHostEnvironment;
            _httpContextAccessor = httpContextAccessor;
            _UnitOfWork = unitofwork;
            _RepoCompilaints = RepoCompilaints;
            _RepoEmployee = RepoEmployee;
            _Repo_Employee_Compilaints = Repo_Employee_Compilaints;
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<DTO.Complaint>> GetCompilaintsById(int Id)
        {
            var Compilaints = await _RepoCompilaints.All.Include(a => a.AddedByNavigation).Include(a=>a.FromEmployee).Include(a=>a.EmployeeCompilaints).ThenInclude(b=>b.Employee).Where(a => a.Id == Id).FirstOrDefaultAsync();
            var mapper = MapperConfig.Compilaint();


            List<int> Emplist = new List<int>();
            foreach (var item in Compilaints.EmployeeCompilaints)
            {
                Emplist.Add(item.EmployeeId);
            }

            var CountriesToReturn = mapper.Map<DTO.Complaint>(Compilaints);
            CountriesToReturn.EmpIds = Emplist;
            return Ok(CountriesToReturn);
        }
        [HttpGet]
        public async Task<ActionResult<IList<DTO.Complaint>>> GetALL()
        {
            var Compilaints = await _RepoCompilaints.All.Include(a => a.AddedByNavigation).Include(a=>a.FromEmployee).ToListAsync();
            var mapper = MapperConfig.Compilaint();
            var CompilaintsDTO = mapper.Map<IList<DTO.Complaint>>(Compilaints);
            return Ok(CompilaintsDTO);
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult<IList<DTO.Complaint>>> Delete(int id)
        {
            var Compilaints = await _RepoCompilaints.All.Where(a => a.Id == id).FirstOrDefaultAsync();
            if (Compilaints == null)
            {

                return NotFound();
            }
            _RepoCompilaints.Remove(Compilaints);
            await _UnitOfWork.SaveAsync();
            return Ok(GetALL());
        }
        [HttpPost]
        public async Task<ActionResult<DTO.Complaint>> Insert(DTO.Complaint CompilaintsDTO)
        {
            var Compilaints = new DAL.Complaint
            {
                Describtion = CompilaintsDTO.Describtion,
                FromEmployeeId = CompilaintsDTO.FromEmployeeId,
                Title = CompilaintsDTO.Title,
                CreationDate = DateTime.Now,
                Date = CompilaintsDTO.Date,
                AddedBy = CompilaintsDTO.AddedBy,
            };
            List<DAL.Employee_Compilaint> _EmpCompilaints = new List<DAL.Employee_Compilaint>();
            foreach (var item in CompilaintsDTO.EmpIds)
            {
                _EmpCompilaints.Add(new DAL.Employee_Compilaint()
                {
                    EmployeeId = item,
                    ComplaintsId = Compilaints.Id,
                });
            }
            Compilaints.EmployeeCompilaints = _EmpCompilaints;
            _RepoCompilaints.Add(Compilaints);
            var result = await _UnitOfWork.SaveAsync();
            if (result > 0)
            {
                var mapper = MapperConfig.Compilaint();
                var EmplyeeToReturn = mapper.Map<DTO.Complaint>(Compilaints);
                return Ok(EmplyeeToReturn);
            }
            return BadRequest("can not add Compilaints");
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<DTO.Complaint>> Update(int id, DTO.Complaint CompilaintsDTO )
        {
            var Compilaints = await _RepoCompilaints.All.Include(a=>a.EmployeeCompilaints).ThenInclude(a=>a.Employee).Where(a => a.Id == id).FirstOrDefaultAsync();
            if (Compilaints == null)
            {
                return NotFound();
            }
            Compilaints.Describtion = CompilaintsDTO.Describtion;
            Compilaints.FromEmployeeId = CompilaintsDTO.FromEmployeeId;
            Compilaints.Title = CompilaintsDTO.Title;
            Compilaints.Date = CompilaintsDTO.Date;
            _Repo_Employee_Compilaints.RemoveRange(Compilaints.EmployeeCompilaints);
          

            List<DAL.Employee_Compilaint> _EmpCompilaints = new List<DAL.Employee_Compilaint>();
            foreach (var item in CompilaintsDTO.EmpIds)
            {
                _EmpCompilaints.Add(new DAL.Employee_Compilaint()
                {
                    EmployeeId = item,
                    ComplaintsId = Compilaints.Id,
                });
            }
            Compilaints.EmployeeCompilaints = _EmpCompilaints;
          
            _RepoCompilaints.Update(Compilaints);
            var result = await _UnitOfWork.SaveAsync();
            if (result <= 0)
            {
                return BadRequest("couldn't update Compilaints");
            }
            return Ok(CompilaintsDTO);
        }
    }
}
