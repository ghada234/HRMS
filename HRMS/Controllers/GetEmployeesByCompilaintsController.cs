using DAL;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HRMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GetEmployeesByCompilaintsController : ControllerBase
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly Repository.IUnitOfWork<HRMSContext> _UnitOfWork;
        private readonly Repository.IGenericRepository<DAL.Complaint> _RepoCompilaints;
        public GetEmployeesByCompilaintsController(
            IWebHostEnvironment webHostEnvironment, IHttpContextAccessor httpContextAccessor,
            Repository.IUnitOfWork<HRMSContext> unitofwork
            , Repository.IGenericRepository<DAL.Complaint> RepoCompilaints
            )
        {
            _webHostEnvironment = webHostEnvironment;
            _httpContextAccessor = httpContextAccessor;
            _UnitOfWork = unitofwork;
            _RepoCompilaints = RepoCompilaints;
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<IList<DTO.Employee>>> GetEmployeesByCompilaintId(int Id)
        {
            var Compilaint = await _RepoCompilaints.All.Include(a => a.AddedByNavigation).Include(a=>a.EmployeeCompilaints).ThenInclude(a=>a.Employee).Where(a => a.Id == Id).FirstOrDefaultAsync();
            List<DAL.Employee> _Emps = Compilaint.EmployeeCompilaints.Select(a=>a.Employee).ToList();
            var mapper = MapperConfig.InitializeAutomapperEmployee();
            var employeeDTO = mapper.Map<IList<DTO.Employee>>(_Emps);
            return Ok(employeeDTO);
        }
    }
}
