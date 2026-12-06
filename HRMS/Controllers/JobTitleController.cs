using AutoMapper;
using DAL;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Repository;

namespace HRMS.Controllers
{

    public class JobTitleController : BaseApiController
    {
        private readonly Repository.IUnitOfWork<HRMSContext> _UnitOfWork;
        private readonly Repository.IGenericRepository<DAL.JobTitle> _RepoJobTitle;
        private readonly IGenericRepository<DAL.Employee> _repoEmployee;

        public JobTitleController(Repository.IUnitOfWork<HRMSContext> unitofwork, Repository.IGenericRepository<DAL.JobTitle> RepoJobTitle, Repository.IGenericRepository<DAL.Employee>RepoEmployee)
        {
            _UnitOfWork = unitofwork;
            _RepoJobTitle = RepoJobTitle;
            _repoEmployee = RepoEmployee;
        }
        [HttpGet]
        public async Task<ActionResult<IList<DTO.JobTitle>>> GetALL()
        {
            var countrie = await _RepoJobTitle.All.Include(a => a.AddedByNavigation).ToListAsync();
            var mapper = MapperConfig.InitializeAutomapperJobTitle();

            

            var CountriesToReturn = mapper.Map< IList<DTO.JobTitle>>(countrie);

            return Ok(CountriesToReturn);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<DTO.JobTitle>> GetById(int Id)
        {
            var countrie = await _RepoJobTitle.All.Include(a => a.AddedByNavigation).Where(a => a.Id == Id).FirstOrDefaultAsync();
            var mapper = MapperConfig.InitializeAutomapperJobTitle();
            var CountriesToReturn = mapper.Map<DTO.JobTitle>(countrie);
            return Ok(CountriesToReturn);
        }
        [HttpPost]
        public async Task<ActionResult<DTO.JobTitle>> Insert(DTO.JobTitle JobTitledto)
        {
            var JobTitle = new DAL.JobTitle
            {
                Name = JobTitledto.Name,
                Describtion = JobTitledto.Describtion,
                ParentId = 0,

                CreationDate = DateTime.Now,
                AddedBy = JobTitledto.AddedBy
            };

            var employee = await _repoEmployee.All.Where(a => a.Id == JobTitledto.AddedBy).FirstOrDefaultAsync();
          
            JobTitle.AddedByNavigation = employee;
           


            _RepoJobTitle.Add(JobTitle);
            

            var result = await _UnitOfWork.SaveAsync();
            if (result > 0)
            {
                var mapper = MapperConfig.InitializeAutomapperJobTitle();
                var CountriesToReturn = mapper.Map<DTO.JobTitle>(JobTitle);
                return Ok(CountriesToReturn);
            }
            return BadRequest("can not add JobTitle");
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<DTO.JobTitle>> Update(int id, DTO.JobTitle JobTitledto)
        {
            var JobTitle = await _RepoJobTitle.All.Where(a => a.Id == id).FirstOrDefaultAsync();
            if (JobTitle == null)
            {

                return NotFound();
            }
            JobTitle.Name = JobTitledto.Name;
            JobTitle.Describtion = JobTitledto.Describtion;
            JobTitle.ParentId = JobTitledto.ParentId;
            _RepoJobTitle.Update(JobTitle);
            _UnitOfWork.Save();
            var mapper = MapperConfig.InitializeAutomapperJobTitle();
            var CountriesToReturn = mapper.Map<DTO.JobTitle>(JobTitle);
            return Ok(CountriesToReturn);
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult<IList<DTO.JobTitle>>> Delete(int id)
        {
            var JobTitle = await _RepoJobTitle.All.Where(a => a.Id == id).FirstOrDefaultAsync();
            if (JobTitle == null)
            {

                return NotFound();
            }
            _RepoJobTitle.Remove(JobTitle);
            await _UnitOfWork.SaveAsync();
            return Ok(GetALL());
        }
    }
}
