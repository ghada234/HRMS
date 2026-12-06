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
    public class EmployeeOfTheMonthController : BaseApiController
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly Repository.IGenericRepository<DAL.Employee> _RepoEmployee;
        private readonly Repository.IUnitOfWork<HRMSContext> _UnitOfWork;
        private readonly Repository.IGenericRepository<DAL.EmployeeOfTheMonth> _RepoEmployeeOfTheMonth;
        public EmployeeOfTheMonthController(
            IWebHostEnvironment webHostEnvironment, IHttpContextAccessor httpContextAccessor,
            Repository.IUnitOfWork<HRMSContext> unitofwork
            , Repository.IGenericRepository<DAL.EmployeeOfTheMonth> RepoEmployeeOfTheMonth, Repository.IGenericRepository<DAL.Employee> RepoEmployee

            )
        {
            _webHostEnvironment = webHostEnvironment;
            _httpContextAccessor = httpContextAccessor;
            _UnitOfWork = unitofwork;
            _RepoEmployeeOfTheMonth = RepoEmployeeOfTheMonth;
            _RepoEmployee = RepoEmployee;
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<DTO.EmployeeOfTheMonth>> GetEmployeeOfTheMonthById(int Id)
        {
            var EmployeeOfTheMonth = await _RepoEmployeeOfTheMonth.All.Include(a => a.AddedByNavigation).Include(a => a.ToEmployee).Where(a => a.Id == Id).FirstOrDefaultAsync();
            var mapper = MapperConfig.EmployeeOfTheMonth();

            var CountriesToReturn = mapper.Map<DTO.EmployeeOfTheMonth>(EmployeeOfTheMonth);
            return Ok(CountriesToReturn);
        }
        [HttpGet]
        public async Task<ActionResult<DTO.EmployeeOfTheMonth>> GetEmployeeOfTheMonth()
        {
            var EmployeeOfTheMonth = await _RepoEmployeeOfTheMonth.All.Include(a => a.AddedByNavigation).Include(a => a.ToEmployee).Where(a => a.CreationDate.Year == DateTime.Now.Year && a.CreationDate.Month == DateTime.Now.Month).FirstOrDefaultAsync();
            var mapper = MapperConfig.EmployeeOfTheMonth();

            var CountriesToReturn = mapper.Map<DTO.EmployeeOfTheMonth>(EmployeeOfTheMonth);
            return Ok(CountriesToReturn);
        }
        [HttpGet("{date}")]
        public async Task<ActionResult<DTO.EmployeeOfTheMonth>> GetEmployeeOfTheMonthByDate(DateTime date)
        {
            var EmployeeOfTheMonth = await _RepoEmployeeOfTheMonth.All.Include(a => a.AddedByNavigation).Include(a => a.ToEmployee).Where(a => a.CreationDate.Year == date.Year && a.CreationDate.Month == date.Month).FirstOrDefaultAsync();
            var mapper = MapperConfig.EmployeeOfTheMonth();

            var CountriesToReturn = mapper.Map<DTO.EmployeeOfTheMonth>(EmployeeOfTheMonth);
            return Ok(CountriesToReturn);
        }
        //[HttpGet]
        //public async Task<ActionResult<IList<DTO.EmployeeOfTheMonth>>> GetALL()
        //{
        //    var EmployeeOfTheMonth = await _RepoEmployeeOfTheMonth.All.Include(a => a.AddedByNavigation).Include(a => a.ToEmployee).ToListAsync();
        //    var mapper = MapperConfig.EmployeeOfTheMonth();
        //    var EmployeeOfTheMonthDTO = mapper.Map<IList<DTO.EmployeeOfTheMonth>>(EmployeeOfTheMonth);
        //    return Ok(EmployeeOfTheMonthDTO);
        //}
        //[HttpDelete("{id}")]
        //public async Task<ActionResult<IList<DTO.EmployeeOfTheMonth>>> Delete(int id)
        //{
        //    var EmployeeOfTheMonth = await _RepoEmployeeOfTheMonth.All.Where(a => a.Id == id).FirstOrDefaultAsync();
        //    if (EmployeeOfTheMonth == null)
        //    {

        //        return NotFound();
        //    }
        //    _RepoEmployeeOfTheMonth.Remove(EmployeeOfTheMonth);
        //    await _UnitOfWork.SaveAsync();
        //    return Ok(GetALL());
        //}
        [HttpPost]
        public async Task<ActionResult<DTO.EmployeeOfTheMonth>> Insert(DTO.EmployeeOfTheMonth EmployeeOfTheMonthDTO)
        {
            _RepoEmployeeOfTheMonth.RemoveRange(_RepoEmployeeOfTheMonth.All.Include(a => a.AddedByNavigation).Include(a => a.ToEmployee).Where(a =>
                        a.CreationDate.Year == DateTime.Now.Year && a.CreationDate.Month == DateTime.Now.Month).ToList());

            _UnitOfWork.Save();

            var EmployeeOfTheMonth = new DAL.EmployeeOfTheMonth
            {
                ToEmployeeId = EmployeeOfTheMonthDTO.ToEmployeeId,
                CreationDate = DateTime.Now,
                AddedBy = EmployeeOfTheMonthDTO.AddedBy,
            };

            _RepoEmployeeOfTheMonth.Add(EmployeeOfTheMonth);
            var result = await _UnitOfWork.SaveAsync();
            if (result > 0)
            {
                var mapper = MapperConfig.EmployeeOfTheMonth();
                var EmplyeeToReturn = mapper.Map<DTO.EmployeeOfTheMonth>(EmployeeOfTheMonth);
                return Ok(EmplyeeToReturn);
            }
            return BadRequest("can not add EmployeeOfTheMonth");
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<DTO.EmployeeOfTheMonth>> Update(int id, DTO.EmployeeOfTheMonth EmployeeOfTheMonthDTO)
        {
            var EmployeeOfTheMonth = await _RepoEmployeeOfTheMonth.All.Include(a => a.AddedByNavigation).Include(a => a.ToEmployee).Where(a => a.Id == id).FirstOrDefaultAsync();
            if (EmployeeOfTheMonth == null)
            {
                return NotFound();
            }
            EmployeeOfTheMonth.ToEmployeeId = EmployeeOfTheMonthDTO.ToEmployeeId;

            _RepoEmployeeOfTheMonth.Update(EmployeeOfTheMonth);
            var result = await _UnitOfWork.SaveAsync();
            if (result <= 0)
            {
                return BadRequest("couldn't update EmployeeOfTheMonth");
            }
            return Ok(EmployeeOfTheMonthDTO);
        }
    }
}
