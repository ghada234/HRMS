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
    public class MemoController : BaseApiController
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly Repository.IGenericRepository<DAL.Employee> _RepoEmployee;
        private readonly Repository.IUnitOfWork<HRMSContext> _UnitOfWork;
        private readonly Repository.IGenericRepository<DAL.Memo> _RepoMemo;
        private readonly Repository.IGenericRepository<DAL.Employee_Memo> _Repo_Employee_Memo;
        public MemoController(
            IWebHostEnvironment webHostEnvironment, IHttpContextAccessor httpContextAccessor,
            Repository.IUnitOfWork<HRMSContext> unitofwork
            , Repository.IGenericRepository<DAL.Memo> RepoMemo, Repository.IGenericRepository<DAL.Employee> RepoEmployee
            , Repository.IGenericRepository<DAL.Employee_Memo> Repo_Employee_Memo
            )
        {
            _webHostEnvironment = webHostEnvironment;
            _httpContextAccessor = httpContextAccessor;
            _UnitOfWork = unitofwork;
            _RepoMemo = RepoMemo;
            _RepoEmployee = RepoEmployee;
            _Repo_Employee_Memo = Repo_Employee_Memo;
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<DTO.Memo>> GetMemoById(int Id)
        {
            var Memo = await _RepoMemo.All.Include(a => a.AddedByNavigation).Include(a => a.FromEmployee).Include(a=>a.EmployeeMemos).ThenInclude(b=>b.Employee).Where(a => a.Id == Id).FirstOrDefaultAsync();


            List<int> Emplist = new List<int>();

            foreach (var item in Memo.EmployeeMemos)
            {
                Emplist.Add(item.EmployeeId);
            }

            var mapper = MapperConfig.Memo();
            var CountriesToReturn = mapper.Map<DTO.Memo>(Memo);
            CountriesToReturn.EmpIds=Emplist;
            return Ok(CountriesToReturn);
        }
        [HttpGet]
        public async Task<ActionResult<IList<DTO.Memo>>> GetALL()
        {
            var Memo = await _RepoMemo.All.Include(a => a.AddedByNavigation).Include(a => a.FromEmployee).ToListAsync();
            var mapper = MapperConfig.Memo();
            var MemoDTO = mapper.Map<IList<DTO.Memo>>(Memo);
            return Ok(MemoDTO);
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult<IList<DTO.Memo>>> Delete(int id)
        {
            var Memo = await _RepoMemo.All.Where(a => a.Id == id).FirstOrDefaultAsync();
            if (Memo == null)
            {

                return NotFound();
            }
            _RepoMemo.Remove(Memo);
            await _UnitOfWork.SaveAsync();
            return Ok(GetALL());
        }
        [HttpPost]
        public async Task<ActionResult<DTO.Memo>> Insert(DTO.Memo MemoDTO)
        {
            var Memo = new DAL.Memo
            {
                Describtion = MemoDTO.Describtion,
                FromEmployeeId = MemoDTO.FromEmployeeId,
                Title = MemoDTO.Title,
                CreationDate = DateTime.Now,
                Date = MemoDTO.Date,
                AddedBy = MemoDTO.AddedBy,
            };
            foreach (var item in MemoDTO.EmpIds)
            {
                Memo.EmployeeMemos.Add(new DAL.Employee_Memo()
                {
                    EmployeeId = item,
                    MemoId = Memo.Id,
                });
            }
            _RepoMemo.Add(Memo);
            var result = await _UnitOfWork.SaveAsync();
            if (result > 0)
            {
                var mapper = MapperConfig.Memo();
                var EmplyeeToReturn = mapper.Map<DTO.Memo>(Memo);
                return Ok(EmplyeeToReturn);
            }
            return BadRequest("can not add Memo");
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<DTO.Memo>> Update(int id, DTO.Memo MemoDTO)
        {
            var Memo = await _RepoMemo.All.Include(a=>a.EmployeeMemos).ThenInclude(a=>a.Employee).Where(a => a.Id == id).FirstOrDefaultAsync();
            if (Memo == null)
            {
                return NotFound();
            }
            Memo.Describtion = MemoDTO.Describtion;
            Memo.FromEmployeeId = MemoDTO.FromEmployeeId;
            Memo.Title = MemoDTO.Title;
            Memo.Date = MemoDTO.Date;
            _Repo_Employee_Memo.RemoveRange(Memo.EmployeeMemos);


            foreach (var item in MemoDTO.EmpIds)
            {
                Memo.EmployeeMemos.Add(new DAL.Employee_Memo()
                {
                    EmployeeId = item,
                    MemoId = Memo.Id,
                });
            }
         
            _RepoMemo.Update(Memo);
            var result = await _UnitOfWork.SaveAsync();
            if (result <= 0)
            {
                return BadRequest("couldn't update Memo");
            }
            return Ok(MemoDTO);
        }
    }
}
