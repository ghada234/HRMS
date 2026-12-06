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
    public class ProjectController : BaseApiController
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly Repository.IUnitOfWork<HRMSContext> _UnitOfWork;
        private readonly Repository.IGenericRepository<DAL.Project> _RepoProject;
        private readonly Repository.IGenericRepository<DAL.Employee_Project> _Repo_Employee_Project;

        public ProjectController(
            IWebHostEnvironment webHostEnvironment, IHttpContextAccessor httpContextAccessor,
            Repository.IUnitOfWork<HRMSContext> unitofwork
            , Repository.IGenericRepository<DAL.Project> RepoProject,Repository.IGenericRepository<DAL.Employee_Project> employeeprojectrepo
            )
        {
            _webHostEnvironment = webHostEnvironment;
            _httpContextAccessor = httpContextAccessor;
            _UnitOfWork = unitofwork;
            _RepoProject = RepoProject;
            _Repo_Employee_Project = employeeprojectrepo;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DTO.Project>> GetProjectById(int Id)
        {
            var Project = await _RepoProject.All.Include(a => a.AddedByNavigation).Include(a=>a.EmployeeProjects).ThenInclude(a=>a.Employee).Where(a => a.Id == Id).FirstOrDefaultAsync();
            if (Project == null)
            {
                return NotFound();
            }

            List<int> Emplist = new List<int>();

            foreach (var item in Project.EmployeeProjects)
            {
                Emplist.Add(item.EmployeeId);
            }

         

            var mapper = MapperConfig.InitializeAutomapperProject();
            var ProjectToReturn = mapper.Map<DTO.Project>(Project);
            ProjectToReturn.EmpIds = Emplist;


            return Ok(ProjectToReturn);
        }
        [HttpGet]
        public async Task<ActionResult<IList<DTO.Project>>> GetALL()
        {
            var Project = await _RepoProject.All.Include(a => a.AddedByNavigation).ToListAsync();
            var mapper = MapperConfig.InitializeAutomapperProject();
            var ProjectDTO = mapper.Map<IList<DTO.Project>>(Project);
            return Ok(ProjectDTO);
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult<IList<DTO.Project>>> Delete(int id)
        {
            var Project = await _RepoProject.All.Where(a => a.Id == id).FirstOrDefaultAsync();
            if (Project == null)
            {

                return NotFound();
            }
            _RepoProject.Remove(Project);
            await _UnitOfWork.SaveAsync();
            return Ok(GetALL());
        }
        [HttpPost]
        public async Task<ActionResult<DTO.Project>> Insert(DTO.Project ProjectDTO)
        {

            var Project = new DAL.Project
            {
                Name = ProjectDTO.Name,
                ContactPerson = ProjectDTO.ContactPerson,
                ContactTele = ProjectDTO.ContactTele,
                EndDate = ProjectDTO.EndDate,
                StartDate = ProjectDTO.StartDate,
                ProjectDescription = ProjectDTO.ProjectDescription,
                CreationDate = DateTime.Now,

                AddedBy = ProjectDTO.AddedBy,

            };


            //foreach (var item in ProjectDTO.EmpIds)
            //{
            //    DAL.Employee_Project _Object = new DAL.Employee_Project();
            //    _Object.EmployeeId = item;
            //    _Object.ProjectsId = Project.Id;

            //    _Repo_Employee_Project.Add(_Object);
            //}
            foreach (var item in ProjectDTO.EmpIds)
            {
                Project.EmployeeProjects.Add(new DAL.Employee_Project()
                {
                    EmployeeId = item,
                    ProjectsId = Project.Id,
                });
            }

            _RepoProject.Add(Project);
            var result = await _UnitOfWork.SaveAsync();
            if (result > 0)
            {
                var mapper = MapperConfig.InitializeAutomapperProject();
                var EmplyeeToReturn = mapper.Map<DTO.Project>(Project);
                return Ok(EmplyeeToReturn);
            }
            return BadRequest("can not add Project");
        }


        //get employees fo for every project

        [HttpGet("employees/{id}")]

        public async Task<ActionResult<IList<DTO.Employee>>> GetEmployeesByProjectId(int Id)
        {
            var Project = await _RepoProject.All.Include(a => a.AddedByNavigation).Include(a => a.EmployeeProjects).ThenInclude(a => a.Employee).Where(a => a.Id == Id).FirstOrDefaultAsync();
            List<DAL.Employee> _Emps = Project.EmployeeProjects.Select(a => a.Employee).ToList();
            var mapper = MapperConfig.InitializeAutomapperEmployee();
            var employeeDTO = mapper.Map<IList<DTO.Employee>>(_Emps);
            return Ok(employeeDTO);
        }

        ///
        [HttpPut("{id}")]
        public async Task<ActionResult<DTO.Project>> Update(int id, DTO.Project ProjectDTO)
        {
            var Project = await _RepoProject.All.Where(a => a.Id == id).Include(a=>a.EmployeeProjects).ThenInclude(a=>a.Employee).FirstOrDefaultAsync();
            if (Project == null)
            {
                return NotFound();
            }
            Project.Name = ProjectDTO.Name;
            Project.ContactPerson = ProjectDTO.ContactPerson;
            Project.ContactTele = ProjectDTO.ContactTele;
            Project.EndDate = ProjectDTO.EndDate;
            Project.StartDate = ProjectDTO.StartDate;
            Project.ProjectDescription = ProjectDTO.ProjectDescription;

            //List<DAL.Employee_Project> _emps = _Repo_Employee_Project.All.Where(a => ProjectDTO.EmpIds.Contains(a.EmployeeId)).ToList();
            _Repo_Employee_Project.RemoveRange(Project.EmployeeProjects);
            _UnitOfWork.Save();

            foreach (var item in ProjectDTO.EmpIds)
            {
                DAL.Employee_Project _Object = new DAL.Employee_Project();
                _Object.EmployeeId = item;
                _Object.ProjectsId = Project.Id;
                _Repo_Employee_Project.Add(_Object);
            }

            _RepoProject.Update(Project);
            ProjectDTO.Id = Project.Id;
            var result = await _UnitOfWork.SaveAsync();
            if (result <= 0)
            {
                return BadRequest("couldn't update Project");
            }
            return Ok(ProjectDTO);
        }
    }
}
