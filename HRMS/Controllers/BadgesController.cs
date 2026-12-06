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
    public class BadgesController : BaseApiController
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly Repository.IGenericRepository<DAL.Employee> _RepoEmployee;
        private readonly Repository.IUnitOfWork<HRMSContext> _UnitOfWork;
        private readonly Repository.IGenericRepository<DAL.Badges_Employee> _RepoBadges;
        public BadgesController(
            IWebHostEnvironment webHostEnvironment, IHttpContextAccessor httpContextAccessor,
            Repository.IUnitOfWork<HRMSContext> unitofwork
            , Repository.IGenericRepository<DAL.Badges_Employee> RepoBadges, Repository.IGenericRepository<DAL.Employee> RepoEmployee

            )
        {
            _webHostEnvironment = webHostEnvironment;
            _httpContextAccessor = httpContextAccessor;
            _UnitOfWork = unitofwork;
            _RepoBadges = RepoBadges;
            _RepoEmployee = RepoEmployee;
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<DTO.Badges_Employee>> GetBadgesById(int Id)
        {
            var Badges = await _RepoBadges.All.Include(a => a.AddedByNavigation).Include(a => a.ToEmployee).Where(a => a.Id == Id).FirstOrDefaultAsync();
            var mapper = MapperConfig.Badges_Employee();

            var CountriesToReturn = mapper.Map<DTO.Badges_Employee>(Badges);
            return Ok(CountriesToReturn);
        }
        [HttpGet]
        public async Task<ActionResult<IList<DTO.Badges_Employee>>> GetALL()
        {
            var Badges = await _RepoBadges.All.Include(a => a.AddedByNavigation).Include(a => a.ToEmployee).ToListAsync();
            var mapper = MapperConfig.Badges_Employee();
            var BadgesDTO = mapper.Map<IList<DTO.Badges_Employee>>(Badges);
            return Ok(BadgesDTO);
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult<IList<DTO.Badges_Employee>>> Delete(int id)
        {
            var Badges = await _RepoBadges.All.Where(a => a.Id == id).FirstOrDefaultAsync();
            if (Badges == null)
            {

                return NotFound();
            }
            _RepoBadges.Remove(Badges);
            await _UnitOfWork.SaveAsync();
            return Ok(GetALL());
        }
        [HttpPost]
        public async Task<ActionResult<DTO.Badges_Employee>> Insert(DTO.Badges_Employee BadgesDTO)
        {
            var Badges_Employee = new DAL.Badges_Employee
            {
                ToEmployeeId = BadgesDTO.ToEmployeeId,
                CreationDate = DateTime.Now,
                AddedBy = BadgesDTO.AddedBy,
                Type = BadgesDTO.Type,

            };
            _RepoBadges.Add(Badges_Employee);
            var result = await _UnitOfWork.SaveAsync();
            if (result > 0)
            {
                var mapper = MapperConfig.Badges_Employee();
                var EmplyeeToReturn = mapper.Map<DTO.Badges_Employee>(Badges_Employee);
                return Ok(EmplyeeToReturn);
            }
            return BadRequest("can not add Badges");
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<DTO.Badges_Employee>> Update(int id, DTO.Badges_Employee BadgesDTO)
        {
            var Badges = await _RepoBadges.All.Include(a => a.AddedByNavigation).Include(a => a.ToEmployee).Where(a => a.Id == id).FirstOrDefaultAsync();
            if (Badges == null)
            {
                return NotFound();
            }
            Badges.ToEmployeeId = BadgesDTO.ToEmployeeId;
            Badges.Type = BadgesDTO.Type;

            _RepoBadges.Update(Badges);
            var result = await _UnitOfWork.SaveAsync();
            if (result <= 0)
            {
                return BadRequest("couldn't update Badges");
            }
            return Ok(BadgesDTO);
        }
    }
}
