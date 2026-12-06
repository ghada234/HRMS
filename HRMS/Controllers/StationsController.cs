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
    public class StationController : BaseApiController
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly Repository.IUnitOfWork<HRMSContext> _UnitOfWork;
        private readonly Repository.IGenericRepository<DAL.Station> _RepoStation;
        public StationController(
            IWebHostEnvironment webHostEnvironment, IHttpContextAccessor httpContextAccessor,
            Repository.IUnitOfWork<HRMSContext> unitofwork
            , Repository.IGenericRepository<DAL.Station> RepoStation
            )
        {
            _webHostEnvironment = webHostEnvironment;
            _httpContextAccessor = httpContextAccessor;
            _UnitOfWork = unitofwork;
            _RepoStation = RepoStation;
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<DTO.Station>> GetStationById(int Id)
        {
            var Station = await _RepoStation.All.Include(a => a.AddedByNavigation).Where(a => a.Id == Id).FirstOrDefaultAsync();
            var mapper = MapperConfig.InitializeAutomapperStation();
            var CountriesToReturn = mapper.Map<DTO.Station>(Station);
            return Ok(CountriesToReturn);
        }
        [HttpGet]
        public async Task<ActionResult<IList<DTO.Station>>> GetALL()
        {
            var Station = await _RepoStation.All.Include(a => a.AddedByNavigation).ToListAsync();
            var mapper = MapperConfig.InitializeAutomapperStation();
            var StationDTO = mapper.Map<IList<DTO.Station>>(Station);
            return Ok(StationDTO);
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult<IList<DTO.Station>>> Delete(int id)
        {
            var Station = await _RepoStation.All.Where(a => a.Id == id).FirstOrDefaultAsync();
            if (Station == null)
            {

                return NotFound();
            }
            _RepoStation.Remove(Station);
            await _UnitOfWork.SaveAsync();
            return Ok(GetALL());
        }
        [HttpPost]
        public async Task<ActionResult<DTO.Station>> Insert(DTO.Station StationDTO)
        {

            var Station = new DAL.Station
            {
                Name = StationDTO.Name,
                Information = StationDTO.Information,
                Place = StationDTO.Place,
                CreationDate = DateTime.Now,


                AddedBy = StationDTO.AddedBy,

            };
            _RepoStation.Add(Station);
            var result = await _UnitOfWork.SaveAsync();
            if (result > 0)
            {
                var mapper = MapperConfig.InitializeAutomapperStation();
                var EmplyeeToReturn = mapper.Map<DTO.Station>(Station);
                return Ok(EmplyeeToReturn);
            }
            return BadRequest("can not add Station");
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<DTO.Station>> Update(int id, DTO.Station StationDTO)
        {
            var Station = await _RepoStation.All.Where(a => a.Id == id).FirstOrDefaultAsync();
            if (Station == null)
            {
                return NotFound();
            }
            Station.Name = StationDTO.Name;
            Station.Information = StationDTO.Information;
            Station.Place = StationDTO.Place;
            

            _RepoStation.Update(Station);
            StationDTO.Id = Station.Id;

            var result = await _UnitOfWork.SaveAsync();
            if (result <= 0)
            {
                return BadRequest("couldn't update Station");
            }
            return Ok(StationDTO);
        }
    }
}
