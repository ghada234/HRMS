using DAL;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HRMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GetDepartmentsController : ControllerBase
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly Repository.IUnitOfWork<HRMSContext> _UnitOfWork;
        private readonly Repository.IGenericRepository<DAL.Station> _RepoStation;
        public GetDepartmentsController(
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
        public async Task<ActionResult<DTO.Department>> GetByStationId(int Id)
        {
            var Station = await _RepoStation.All.Include(a => a.AddedByNavigation).Where(a => a.Id == Id).FirstOrDefaultAsync();
            List<DAL.Department> _Deps = Station.Departments.ToList();
            var mapper = MapperConfig.InitializeAutomapperDepartment();
            var CountriesToReturn = mapper.Map<DTO.Department>(_Deps);
            return Ok(CountriesToReturn);
        }
    }
}
