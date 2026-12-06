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
using Repository;

namespace HRMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : BaseApiController
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly Repository.IUnitOfWork<HRMSContext> _UnitOfWork;
        private readonly Repository.IGenericRepository<DAL.Employee> _RepoEmployee;
        private readonly Repository.IGenericRepository<DAL.JobTitle> _RepoJobTitle;
   
        private readonly Repository.IGenericRepository<DAL.Contract> _RepoContract;
        private readonly IGenericRepository<Employee_JobTitle> _employeeJobTitleRebo;

        public EmployeeController(
            IWebHostEnvironment webHostEnvironment, IHttpContextAccessor httpContextAccessor,
            Repository.IUnitOfWork<HRMSContext> unitofwork
            , Repository.IGenericRepository<DAL.Employee> RepoEmployee
            , Repository.IGenericRepository<DAL.JobTitle> RepoJobTitle
            , Repository.IGenericRepository<DAL.Contract> RepoContract,
            Repository.IGenericRepository<DAL.Employee_JobTitle> EmployeeJobTitleRebo
             
            )
        {
            _webHostEnvironment = webHostEnvironment;
            _httpContextAccessor = httpContextAccessor;
            _UnitOfWork = unitofwork;
            _RepoEmployee = RepoEmployee;
            _RepoContract = RepoContract;
            _employeeJobTitleRebo = EmployeeJobTitleRebo;
            _RepoJobTitle = RepoJobTitle;
           
        }
        [HttpGet("{id}")]
        [Produces("application/json", "application/xml", Type = typeof(DTO.Employee))]
        public async Task<ActionResult<DTO.Employee>> GetEmployeeById(int Id)
        {
            var countrie = await _RepoEmployee.All.Include(a => a.AddedByNavigation).Include(a=>a.EmployeeJobTitles).ThenInclude(a=>a.JobTitle).Where(a => a.Id == Id).FirstOrDefaultAsync();

            List<int> joblist = new List<int>();

            foreach (var item in countrie.EmployeeJobTitles)
            {
                joblist.Add(item.JobTitleId);
            }
            var mapper = MapperConfig.InitializeAutomapperEmployee();
            var CountriesToReturn = mapper.Map<DTO.Employee>(countrie);
            CountriesToReturn.JobTitleIds = joblist;
            return Ok(CountriesToReturn);
        }
        [HttpGet]
        public async Task<ActionResult<IList<DTO.Employee>>> GetALL()
        {
            var employee = await _RepoEmployee.All.Include(a => a.AddedByNavigation).ToListAsync();
            var mapper = MapperConfig.InitializeAutomapperEmployee();
          
            var employeeDTO = mapper.Map<IList<DTO.Employee>>(employee);
            return Ok(employeeDTO);
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult<IList<DTO.Employee>>> Delete(int id)
        {
            var Employee = await _RepoEmployee.All.Where(a => a.Id == id).FirstOrDefaultAsync();
            if (Employee == null)
            {

                return NotFound();
            }
            _RepoEmployee.Remove(Employee);
            await _UnitOfWork.SaveAsync();
            return Ok(GetALL());
        }

        [HttpPost]
        public async Task<ActionResult<DTO.Employee>> Insert(DTO.Employee employeeDTO)
        {

            var employee = new DAL.Employee
            {
                FirstName = employeeDTO.FirstName,
                LastName = employeeDTO.LastName,
                MiddleName = employeeDTO.MiddleName,
                Password = employeeDTO.Password,
                Email = employeeDTO.Email,
                Province = employeeDTO.Province,
                BirthDate = employeeDTO.BirthDate,
                CountryId = employeeDTO.CountryId,
                Address = employeeDTO.Address,
                MobileNumber = employeeDTO.MobileNumber,
                City = employeeDTO.City,
                HomePhoneNumber = employeeDTO.HomePhoneNumber,
                OfficePhoneNumber = employeeDTO.OfficePhoneNumber,
                EmergancyContactPersonMobile = employeeDTO.EmergancyContactPersonMobile,
                CreationDate = DateTime.Now,
                EmergancyContactPersonName = employeeDTO.EmergancyContactPersonName,
                Gender = employeeDTO.Gender,
                MartialStatus = employeeDTO.MartialStatus,
                PhotoPath = "/Html/assets/images/others/placeholder.jpg",
                //  var userEmail = currentUser.FindFirst(ClaimTypes.Email)?.Value;
                AddedBy = employeeDTO.AddedBy,
            };



            //Add Job Title
            foreach (var item in employeeDTO.JobTitleIds)
            {

         
                employee.EmployeeJobTitles.Add(new DAL.Employee_JobTitle()
                {
                    EmployeeId = employee.Id,
                    JobTitleId = item,
                });
            }

            // Add Employee

            _RepoEmployee.Add(employee);
            var result = await _UnitOfWork.SaveAsync();
            if (result > 0)
            {
                var mapper = MapperConfig.InitializeAutomapperEmployee();
                var EmplyeeToReturn = mapper.Map<DTO.Employee>(employee);
                return Ok(EmplyeeToReturn);
            }
            return BadRequest("can not add employee");
        }

        //get jobtitlefor every employee
        [HttpGet("jobtitle/{id}")]

        public async Task<ActionResult<IList<DTO.JobTitle>>> GetJobtitleByEmployeeId(int Id)
        {
            var Employee = await _RepoEmployee.All.Include(a => a.AddedByNavigation).Include(a => a.EmployeeJobTitles).ThenInclude(a => a.JobTitle).Where(a => a.Id == Id).FirstOrDefaultAsync();
            List<DAL.JobTitle> _jobtitles = Employee.EmployeeJobTitles.Select(a => a.JobTitle).ToList();
            var mapper = MapperConfig.InitializeAutomapperJobTitle();
            var employeeDTO = mapper.Map<IList<DTO.JobTitle>>(_jobtitles);
            return Ok(employeeDTO);
        }
        //get projects list by employeeid

        [HttpGet("project/{id}")]

        public async Task<ActionResult<IList<DTO.JobTitle>>> GetprojectByEmployeeId(int Id)
        {
            var Employee = await _RepoEmployee.All.Include(a => a.AddedByNavigation).Include(a => a.EmployeeProjects).ThenInclude(a => a.Projects).Where(a => a.Id == Id).FirstOrDefaultAsync();
            List<DAL.Project> _projects = Employee.EmployeeProjects.Select(a => a.Projects).ToList();
            var mapper = MapperConfig.InitializeAutomapperProject();
            var employeeDTO = mapper.Map<IList<DTO.Project>>(_projects);
            return Ok(employeeDTO);
        }



        //


        [HttpPut("{id}")]
        public async Task<ActionResult<DTO.Employee>> Update(int id, DTO.Employee employeeDTO)
        {
            var employee = await _RepoEmployee.All.Where(a => a.Id == id).Include(a=>a.EmployeeJobTitles).ThenInclude(a=>a.JobTitle).FirstOrDefaultAsync();
            if (employee == null)
            {
                return NotFound();
            }
            employee.FirstName = employeeDTO.FirstName;
            employee.LastName = employeeDTO.LastName;
            employee.MiddleName = employeeDTO.MiddleName;
            employee.Password = employeeDTO.Password;
            employee.Email = employeeDTO.Email;
            employee.Province = employeeDTO.Province;
            employee.BirthDate = employeeDTO.BirthDate;
            employee.CountryId = employeeDTO.CountryId;
            employee.Address = employeeDTO.Address;
            employee.City = employeeDTO.City;
            employee.HomePhoneNumber = employeeDTO.HomePhoneNumber;
            employee.OfficePhoneNumber = employeeDTO.OfficePhoneNumber;
            employee.EmergancyContactPersonMobile = employeeDTO.EmergancyContactPersonMobile;
            employee.Gender = employeeDTO.Gender;
            employee.MartialStatus = employeeDTO.MartialStatus;
            employee.MobileNumber = employeeDTO.MobileNumber;



            //Add Job Title
            //_Repo_Employee_Warning.RemoveRange(Warning.EmployeeWarnings);
            _employeeJobTitleRebo.RemoveRange(employee.EmployeeJobTitles);
          
            foreach (var item in employeeDTO.JobTitleIds)
            {
                int JobtitleId = item;
                DAL.Employee_JobTitle _Object = new Employee_JobTitle();
               _Object.JobTitleId = JobtitleId;
                _Object.EmployeeId = employee.Id;
                _employeeJobTitleRebo.Add(_Object);
            }




            _RepoEmployee.Update(employee);
            var result = await _UnitOfWork.SaveAsync();
            if (result <= 0)
            {
                return BadRequest("couldn't update employee");
            }
            return Ok(employeeDTO);
        }
    }
}
