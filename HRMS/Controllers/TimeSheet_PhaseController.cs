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
    public class TimeSheet_PhaseController : BaseApiController
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly Repository.IUnitOfWork<HRMSContext> _UnitOfWork;
        private readonly Repository.IGenericRepository<DAL.TimeSheet_Phase> _RepoTimeSheet_Phase;
        public TimeSheet_PhaseController(
            IWebHostEnvironment webHostEnvironment, IHttpContextAccessor httpContextAccessor,
            Repository.IUnitOfWork<HRMSContext> unitofwork
            , Repository.IGenericRepository<DAL.TimeSheet_Phase> RepoTimeSheet_Phase
            )
        {
            _webHostEnvironment = webHostEnvironment;
            _httpContextAccessor = httpContextAccessor;
            _UnitOfWork = unitofwork;
            _RepoTimeSheet_Phase = RepoTimeSheet_Phase;
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<DTO.TimeSheet_Phase>> GetTimeSheet_PhaseById(int Id)
        {
            var TimeSheet_Phase = await _RepoTimeSheet_Phase.All.Include(a => a.AddedByNavigation).Where(a => a.Id == Id).FirstOrDefaultAsync();
            var mapper = MapperConfig.InitializeAutomapperTimeSheet_Phase();
            var CountriesToReturn = mapper.Map<DTO.TimeSheet_Phase>(TimeSheet_Phase);
            return Ok(CountriesToReturn);
        }
        [HttpGet]
        public async Task<ActionResult<IList<DTO.TimeSheet_Phase>>> GetALL()
        {
            var TimeSheet_Phase = await _RepoTimeSheet_Phase.All.Include(a => a.AddedByNavigation).ToListAsync();
            var mapper = MapperConfig.InitializeAutomapperTimeSheet_Phase();
            var TimeSheet_PhaseDTO = mapper.Map<IList<DTO.TimeSheet_Phase>>(TimeSheet_Phase);
            return Ok(TimeSheet_PhaseDTO);
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult<IList<DTO.TimeSheet_Phase>>> Delete(int id)
        {
            var TimeSheet_Phase = await _RepoTimeSheet_Phase.All.Where(a => a.Id == id).FirstOrDefaultAsync();
            if (TimeSheet_Phase == null)
            {

                return NotFound();
            }
            _RepoTimeSheet_Phase.Remove(TimeSheet_Phase);
            await _UnitOfWork.SaveAsync();
            return Ok(GetALL());
        }
        [HttpPost]
        public async Task<ActionResult<DTO.TimeSheet_Phase>> Insert(DTO.TimeSheet_Phase TimeSheet_PhaseDTO)
        {

            var TimeSheet_Phase = new DAL.TimeSheet_Phase
            {
                Name = TimeSheet_PhaseDTO.Name,
                CreationDate = DateTime.Now,




                AddedBy = TimeSheet_PhaseDTO.AddedBy,

            };
            _RepoTimeSheet_Phase.Add(TimeSheet_Phase);
            var result = await _UnitOfWork.SaveAsync();
            if (result > 0)
            {
                var mapper = MapperConfig.InitializeAutomapperTimeSheet_Phase();
                var EmplyeeToReturn = mapper.Map<DTO.TimeSheet_Phase>(TimeSheet_Phase);
                return Ok(EmplyeeToReturn);
            }
            return BadRequest("can not add TimeSheet_Phase");
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<DTO.TimeSheet_Phase>> Update(int id, DTO.TimeSheet_Phase TimeSheet_PhaseDTO)
        {
            var TimeSheet_Phase = await _RepoTimeSheet_Phase.All.Where(a => a.Id == id).FirstOrDefaultAsync();
            if (TimeSheet_Phase == null)
            {
                return NotFound();
            }
            TimeSheet_Phase.Name = TimeSheet_PhaseDTO.Name;


            _RepoTimeSheet_Phase.Update(TimeSheet_Phase);
            var result = await _UnitOfWork.SaveAsync();
            if (result <= 0)
            {
                return BadRequest("couldn't update TimeSheet_Phase");
            }
            return Ok(TimeSheet_PhaseDTO);
        }
    }
}
