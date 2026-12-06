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
    public class DepartmentController : BaseApiController
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly Repository.IUnitOfWork<HRMSContext> _UnitOfWork;
        private readonly Repository.IGenericRepository<DAL.Department> _RepoDepartment;
        public DepartmentController(
            IWebHostEnvironment webHostEnvironment, IHttpContextAccessor httpContextAccessor,
            Repository.IUnitOfWork<HRMSContext> unitofwork
            , Repository.IGenericRepository<DAL.Department> RepoDepartment
            )
        {
            _webHostEnvironment = webHostEnvironment;
            _httpContextAccessor = httpContextAccessor;
            _UnitOfWork = unitofwork;
            _RepoDepartment = RepoDepartment;
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<DTO.Department>> GetDepartmentById(int Id)
        {
            var Department = await _RepoDepartment.All.Include(a => a.AddedByNavigation).Include(a => a.Stations).Where(a => a.Id == Id).FirstOrDefaultAsync();
            var mapper = MapperConfig.InitializeAutomapperDepartment();
            var CountriesToReturn = mapper.Map<DTO.Department>(Department);
            return Ok(CountriesToReturn);
        }
       
        [HttpGet]
        public async Task<ActionResult<List<DTO.Department>>> GetALL()
        {
            var Department = await _RepoDepartment.All.Include(a => a.AddedByNavigation).Include(a => a.Stations).ToListAsync();
            var mapper = MapperConfig.InitializeAutomapperDepartment();
            var DepartmentDTO = mapper.Map<List<DTO.Department>>(Department);
            return Ok(DepartmentDTO);
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult<IList<DTO.Department>>> Delete(int id)
        {
            var Department = await _RepoDepartment.All.Where(a => a.Id == id).FirstOrDefaultAsync();
            if (Department == null)
            {

                return NotFound();
            }
            _RepoDepartment.Remove(Department);
            await _UnitOfWork.SaveAsync();
            return Ok(GetALL());
        }
        [HttpPost]
        public async Task<ActionResult<DTO.Department>> Insert(DTO.Department DepartmentDTO)
        {

            var Department = new DAL.Department
            {
                Name = DepartmentDTO.Name,
                ParentId = 0,
                Information = DepartmentDTO.Information,
                Place = DepartmentDTO.Place,
                StationsId = DepartmentDTO.StationsId,
                CreationDate = DateTime.Now,


                AddedBy = DepartmentDTO.AddedBy,


            };
            _RepoDepartment.Add(Department);
            var result = await _UnitOfWork.SaveAsync();
            if (result > 0)
            {
                var mapper = MapperConfig.InitializeAutomapperDepartment();
                var EmplyeeToReturn = mapper.Map<DTO.Department>(Department);
                return Ok(EmplyeeToReturn);
            }
            return BadRequest("can not add Department");
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<DTO.Department>> Update(int id, DTO.Department DepartmentDTO)
        {
            var Department = await _RepoDepartment.All.Where(a => a.Id == id).FirstOrDefaultAsync();
            if (Department == null)
            {
                return NotFound();
            }
            Department.Name = DepartmentDTO.Name;
            Department.Information = DepartmentDTO.Information;
            Department.Place = DepartmentDTO.Place;
            Department.StationsId = DepartmentDTO.StationsId;

            _RepoDepartment.Update(Department);
            DepartmentDTO.Id = Department.Id;
            var result = await _UnitOfWork.SaveAsync();
            if (result <= 0)
            {
                return BadRequest("couldn't update Department");
            }
            return Ok(DepartmentDTO);
        }
    }
}
