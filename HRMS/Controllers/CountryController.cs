using AutoMapper;
using DAL;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Repository;

namespace HRMS.Controllers
{

    public class CountryController : BaseApiController
    {
        private readonly Repository.IGenericRepository<DAL.Country> _RepoCountry;
        private readonly Repository.IUnitOfWork<HRMSContext> _UnitOfWork;
        public CountryController(Repository.IUnitOfWork<HRMSContext> unitofwork,Repository.IGenericRepository<DAL.Country> RepoCountry)
        {
            _UnitOfWork = unitofwork;
            _RepoCountry = RepoCountry;
        }
        [HttpGet]
        public async Task<ActionResult<IList<DTO.Country>>> GetALL()
        {
            var employee = await _RepoCountry.All.ToListAsync();
            var mapper = MapperConfig.InitializeAutomapperCountry();
            var employeeDTO = mapper.Map < IList < DTO.Country>>(employee);
            return Ok(employeeDTO);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<DTO.Contract>> GetById(int Id)
        {
            var countrie = await _RepoCountry.All.Where(a => a.Id == Id).FirstOrDefaultAsync();
            var mapper = MapperConfig.InitializeAutomapperCountry();
            var CountriesToReturn = mapper.Map<DTO.Country>(countrie);
            return Ok(CountriesToReturn);
        }
    }
}
