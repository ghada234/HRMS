using System.Diagnostics.Metrics;
using System.Net;
using AutoMapper;

using DAL;
using DTO;
using Helper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using static System.Runtime.InteropServices.JavaScript.JSType;



namespace HRMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TimeSheet_RecordController : BaseApiController
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly Repository.IUnitOfWork<HRMSContext> _UnitOfWork;
        private readonly Repository.IGenericRepository<DAL.TimeSheet_Record> _RepoTimeSheet_Record;
        public TimeSheet_RecordController(
            IWebHostEnvironment webHostEnvironment, IHttpContextAccessor httpContextAccessor,
            Repository.IUnitOfWork<HRMSContext> unitofwork
            , Repository.IGenericRepository<DAL.TimeSheet_Record> RepoTimeSheet_Record
            )
        {
            _webHostEnvironment = webHostEnvironment;
            _httpContextAccessor = httpContextAccessor;
            _UnitOfWork = unitofwork;
            _RepoTimeSheet_Record = RepoTimeSheet_Record;
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<DTO.TimeSheet_Record>> GetTimeSheet_RecordById(int Id)
        {
            var TimeSheet_Record = await _RepoTimeSheet_Record.All.Include(a => a.Employee).Include(a => a.TimeSheetPhase).Include(a => a.Projects).Where(a => a.Id == Id).FirstOrDefaultAsync();
            var mapper = MapperConfig.InitializeAutomapperTimeSheet_Record();
            var CountriesToReturn = mapper.Map<DTO.TimeSheet_Record>(TimeSheet_Record);
            return Ok(CountriesToReturn);
        }
        [HttpGet]
        public async Task<ActionResult<IList<DTO.TimeSheet_Record>>> GetALL()
        {
            var TimeSheet_Record = await _RepoTimeSheet_Record.All.Include(a => a.Employee).Include(a => a.TimeSheetPhase).Include(a => a.Projects).ToListAsync();
            var mapper = MapperConfig.InitializeAutomapperTimeSheet_Record();
            var TimeSheet_RecordDTO = mapper.Map<IList<DTO.TimeSheet_Record>>(TimeSheet_Record);
            return Ok(TimeSheet_RecordDTO);
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult<IList<DTO.TimeSheet_Record>>> Delete(int id)
        {
            var TimeSheet_Record = await _RepoTimeSheet_Record.All.Where(a => a.Id == id).FirstOrDefaultAsync();
            if (TimeSheet_Record == null)
            {

                return NotFound();
            }
            _RepoTimeSheet_Record.Remove(TimeSheet_Record);
            await _UnitOfWork.SaveAsync();
            return Ok(GetALL());
        }
        [HttpPost]
        public async Task<ActionResult<DTO.TimeSheet_Record>> Insert(DTO.TimeSheet_Record TimeSheet_RecordDTO)
        {

            var TimeSheet_Record = new DAL.TimeSheet_Record
            {
                EmployeeId = TimeSheet_RecordDTO.EmployeeId,
                Date = TimeSheet_RecordDTO.Date,
                ProjectsId = TimeSheet_RecordDTO.ProjectsId,
                TimeSheetPhaseId = TimeSheet_RecordDTO.TimeSheet_PhaseId,
                RequiredTimeInMinuts = TimeSheet_RecordDTO.RequiredTimeInMinuts,
                Note = TimeSheet_RecordDTO.Note,
                CreationDate = DateTime.Now,

            };
            _RepoTimeSheet_Record.Add(TimeSheet_Record);
            var result = await _UnitOfWork.SaveAsync();
            if (result > 0)
            {
                var mapper = MapperConfig.InitializeAutomapperTimeSheet_Record();
                var EmplyeeToReturn = mapper.Map<DTO.TimeSheet_Record>(TimeSheet_Record);
                return Ok(EmplyeeToReturn);
            }
            return BadRequest("can not add TimeSheet_Record");
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<DTO.TimeSheet_Record>> Update(int id, DTO.TimeSheet_Record TimeSheet_RecordDTO)
        {
            var TimeSheet_Record = await _RepoTimeSheet_Record.All.Where(a => a.Id == id).FirstOrDefaultAsync();
            if (TimeSheet_Record == null)
            {
                return NotFound();
            }
            TimeSheet_Record.EmployeeId = TimeSheet_RecordDTO.EmployeeId;
            TimeSheet_Record.Date = TimeSheet_RecordDTO.Date;
            TimeSheet_Record.ProjectsId = TimeSheet_RecordDTO.ProjectsId;
            TimeSheet_Record.TimeSheetPhaseId = TimeSheet_RecordDTO.TimeSheet_PhaseId;
            TimeSheet_Record.RequiredTimeInMinuts = TimeSheet_RecordDTO.RequiredTimeInMinuts;
            TimeSheet_Record.Note = TimeSheet_RecordDTO.Note;

            _RepoTimeSheet_Record.Update(TimeSheet_Record);
            var result = await _UnitOfWork.SaveAsync();
            if (result <= 0)
            {
                return BadRequest("couldn't update TimeSheet_Record");
            }
            return Ok(TimeSheet_RecordDTO);
        }
    }
}
