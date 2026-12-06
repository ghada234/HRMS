using DAL;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HRMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GetEmployeesByTerminationController : ControllerBase
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly Repository.IUnitOfWork<HRMSContext> _UnitOfWork;
        private readonly Repository.IGenericRepository<DAL.Termination> _RepoTermination;
        public GetEmployeesByTerminationController(
            IWebHostEnvironment webHostEnvironment, IHttpContextAccessor httpContextAccessor,
            Repository.IUnitOfWork<HRMSContext> unitofwork
            , Repository.IGenericRepository<DAL.Termination> RepoTermination
            )
        {
            _webHostEnvironment = webHostEnvironment;
            _httpContextAccessor = httpContextAccessor;
            _UnitOfWork = unitofwork;
            _RepoTermination = RepoTermination;
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<IList<DTO.Employee>>> GetEmployeesByMemoId(int Id)
        {
            var _Object = await _RepoTermination.All.Include(a => a.AddedByNavigation).Include(a=>a.EmployeeTerminations).ThenInclude(a=>a.Employee).Where(a => a.Id == Id).FirstOrDefaultAsync();
            List<DAL.Employee> _Emps = _Object.EmployeeTerminations.Select(a => a.Employee).ToList();
            var mapper = MapperConfig.InitializeAutomapperEmployee();
            var employeeDTO = mapper.Map<IList<DTO.Employee>>(_Emps);
            return Ok(employeeDTO);
        }
    }
}
