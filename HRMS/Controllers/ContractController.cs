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


namespace HRMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContractController : BaseApiController
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly Repository.IUnitOfWork<HRMSContext> _UnitOfWork;
        private readonly Repository.IGenericRepository<DAL.Employee> _RepoEmployee;
        private readonly Repository.IGenericRepository<DAL.Contract> _RepoContract;
        public ContractController(
            IWebHostEnvironment webHostEnvironment, IHttpContextAccessor httpContextAccessor,
            Repository.IUnitOfWork<HRMSContext> unitofwork
            , Repository.IGenericRepository<DAL.Employee> RepoEmployee
            , Repository.IGenericRepository<DAL.Contract> RepoContract
            )
        {
            _webHostEnvironment = webHostEnvironment;
            _httpContextAccessor = httpContextAccessor;
            _UnitOfWork = unitofwork;
            _RepoEmployee = RepoEmployee;
            _RepoContract = RepoContract;
        }
        //========================================//========================================//========================================
        //========================================//========================================//========================================
        //========================================//=============Contracts==================//========================================
        //========================================//========================================//========================================
        //========================================//========================================//========================================

        //chanee end point 
        [HttpGet("employee/{EmpId}")]
        public async Task<ActionResult<IList<DTO.Contract>>> GetAllContract(int EmpId)
        {
            var countrie = await _RepoContract.AllIncluding(a => a.AddedByNavigation, x => x.Employee, a => a.Stations, a => a.JobTitle, a => a.Department).Where(a => a.EmployeeId == EmpId).ToListAsync();
            var mapper = MapperConfig.InitializeAutomapperContract();
            var employeeDTO = mapper.Map<IList<DTO.Contract>>(countrie);
            return Ok(employeeDTO);
        }
        [HttpPost("employee/{EmpId}")]
        public async Task<ActionResult<DTO.Contract>> AddContract(int EmpId, DTO.Contract Contractdto)
        {
            var Contract = new DAL.Contract
            {
                ContractDescription = Contractdto.ContractDescription,
                ContractTitle = Contractdto.ContractTitle,
                DepartmentId = Contractdto.DepartmentId,
                EmployeeId = EmpId,
                HireDate = Contractdto.HireDate,
                JobTitleId = Contractdto.JobTitleId,
                IsLastContract = Contractdto.IsLastContract,
                EmployeeTitle = Contractdto.EmployeeTitle,
                StationsId = Contractdto.StationsId,
                Type = Contractdto.Type,
                CreationDate = DateTime.Now,
                




                SalaryId = 1,


                AddedBy = Contractdto.AddedBy,

            };

            _RepoContract.Add(Contract);
            var result = await _UnitOfWork.SaveAsync();
            if (result > 0)
            {
                var mapper = MapperConfig.InitializeAutomapperContract();
                var CountriesToReturn = mapper.Map<DTO.Contract>(Contract);
                return Ok(CountriesToReturn);
            }
            return BadRequest("can not add Contract");
        }
        [HttpPut("{ContractId}")]
        public async Task<ActionResult<DTO.Contract>> UpdateContract(int ContractId, DTO.Contract Contractdto)
        {
            var Contract = await _RepoContract.AllIncluding(a => a.AddedByNavigation, x => x.Employee, a => a.Stations, a => a.JobTitle, a => a.Department).Where(a => a.Id==ContractId).FirstOrDefaultAsync();
            if (Contract == null)
            {

                return NotFound();
            }
            Contract.ContractDescription = Contractdto.ContractDescription;
            Contract.ContractTitle = Contractdto.ContractTitle;
            Contract.DepartmentId = Contractdto.DepartmentId;
            Contract.EmployeeId = Contractdto.EmployeeId;
            Contract.HireDate = Contractdto.HireDate;
            Contract.JobTitleId = Contractdto.JobTitleId;
            Contract.IsLastContract = Contractdto.IsLastContract;
            Contract.EmployeeTitle = Contractdto.EmployeeTitle;
            Contract.StationsId = Contractdto.StationsId;
            Contract.Type = Contractdto.Type;
              
            _RepoContract.Update(Contract);
            Contractdto.Id = Contract.Id;
            _UnitOfWork.Save();
            return Ok(Contractdto);
        }
        [HttpDelete]
        public async Task<ActionResult<IList<DTO.Contract>>> DeleteContract(int ContractId)
        {
            var Contract = await _RepoContract.All.Where(a => a.Id == ContractId).FirstOrDefaultAsync();
            if (Contract == null)
            {
                return NotFound();
            }
            _RepoContract.Remove(Contract);
            await _UnitOfWork.SaveAsync();
            return Ok(GetAllContract(Contract.EmployeeId));
        }

        //change end point
        [HttpGet("{ContractId}")]
        public async Task<ActionResult<DTO.Contract>> GetContractById(int ContractId)
        {
            var Contract = await _RepoContract.AllIncluding(a => a.AddedByNavigation, x => x.Employee, a => a.Stations, a => a.JobTitle, a => a.Department).Where(a => a.Id == ContractId).FirstOrDefaultAsync();
            var mapper = MapperConfig.InitializeAutomapperContract();
            var Contractdto = mapper.Map<DTO.Contract>(Contract);
            return Ok(Contractdto);
        }

        
    }
}
