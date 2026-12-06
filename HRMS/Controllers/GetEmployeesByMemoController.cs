using DAL;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HRMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GetEmployeesByMemoController : ControllerBase
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly Repository.IUnitOfWork<HRMSContext> _UnitOfWork;
        private readonly Repository.IGenericRepository<DAL.Memo> _RepoMemo;
        public GetEmployeesByMemoController(
            IWebHostEnvironment webHostEnvironment, IHttpContextAccessor httpContextAccessor,
            Repository.IUnitOfWork<HRMSContext> unitofwork
            , Repository.IGenericRepository<DAL.Memo> RepoMemo
            )
        {
            _webHostEnvironment = webHostEnvironment;
            _httpContextAccessor = httpContextAccessor;
            _UnitOfWork = unitofwork;
            _RepoMemo = RepoMemo;
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<IList<DTO.Employee>>> GetEmployeesByMemoId(int Id)
        {
            var Memo = await _RepoMemo.All.Include(a => a.AddedByNavigation).Include(a=>a.EmployeeMemos).ThenInclude(a=>a.Employee).Where(a => a.Id == Id).FirstOrDefaultAsync();
            List<DAL.Employee> _Emps = Memo.EmployeeMemos.Select(a => a.Employee).ToList();
            var mapper = MapperConfig.InitializeAutomapperEmployee();
            var employeeDTO = mapper.Map<IList<DTO.Employee>>(_Emps);
            return Ok(employeeDTO);
        }
    }
}
