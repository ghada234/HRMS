using System.Diagnostics.Metrics;
using System.Net;
using System.Security.Claims;
using AutoMapper;

using DAL;
using DTO;
using Helper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;



namespace HRMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CalenderController : BaseApiController
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly Repository.IUnitOfWork<HRMSContext> _UnitOfWork;
        private readonly Repository.IGenericRepository<DAL.Calender> _RepoCalender;
        public CalenderController(
            IWebHostEnvironment webHostEnvironment, IHttpContextAccessor httpContextAccessor,
            Repository.IUnitOfWork<HRMSContext> unitofwork
            , Repository.IGenericRepository<DAL.Calender> RepoCalender
            )
        {
            _webHostEnvironment = webHostEnvironment;
            _httpContextAccessor = httpContextAccessor;
            _UnitOfWork = unitofwork;
            _RepoCalender = RepoCalender;
        }
        [HttpGet("{id}")]
        [Produces("application/json", "application/xml", Type = typeof(DTO.Calender))]
        public async Task<ActionResult<DTO.Calender>> GetCalenderById(int Id)
        {
            var countrie = await _RepoCalender.All.Where(a => a.Id == Id).FirstOrDefaultAsync();
            return Ok(countrie);
        }
        [HttpGet]
        public async Task<ActionResult<IList<DTO.Calender>>> GetALL()
        {
            var Calender = await _RepoCalender.All.ToListAsync();
            return Ok(Calender);
        }
        [HttpGet("{date}")]
        [Produces("application/json", "application/xml", Type = typeof(DTO.Calender))]
        public async Task<ActionResult<DTO.Calender>> GetCalenderByDate(DateTime date)
        {
            var countrie = await _RepoCalender.All.Where(a => a.Date.Year == date.Year && a.Date.Month == date.Month && a.Date.Day == date.Day).FirstOrDefaultAsync();
            return Ok(countrie);
        }
    }
}
