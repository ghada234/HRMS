using DAL;
using DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Repository;
using static Helper.Enums;

namespace HRMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalaryController : BaseApiController
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUnitOfWork<HRMSContext> _unitofwork;
        private readonly Repository.IGenericRepository<DAL.Salary> _repoSalary;
        private readonly IGenericRepository<DAL.SalaryDetail> _repoSalaryDetail;

        public SalaryController(

             IWebHostEnvironment webHostEnvironment,
             IHttpContextAccessor httpContextAccessor,
            Repository.IUnitOfWork<HRMSContext> unitofwork
            , Repository.IGenericRepository<DAL.Salary> RepoSalary
             , Repository.IGenericRepository<DAL.SalaryDetail> RepoSalaryDetail
            )
        {
            _webHostEnvironment = webHostEnvironment;
            _httpContextAccessor = httpContextAccessor;
            _unitofwork = unitofwork;
            _repoSalary = RepoSalary;
            _repoSalaryDetail = RepoSalaryDetail;
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<DTO.Salary>> GetSalaryById(int Id)
        {
            var salary = await _repoSalary.All.Where(a => a.Id == Id).Include(a => a.SalaryDetails).FirstOrDefaultAsync();
            if (salary == null)
            {
                return NotFound();
            }


            var mapper = MapperConfig.Salary();
            var SalaryToReturn = mapper.Map<DTO.Salary>(salary);



            return Ok(SalaryToReturn);
        }


        [HttpGet]
        public async Task<ActionResult<IList<DTO.Salary>>> GetALL()
        {
            var salary = await _repoSalary.All.ToListAsync();
            var mapper = MapperConfig.Salary();
            var salaryDTO = mapper.Map<IList<DTO.Salary>>(salary);
            return Ok(salaryDTO);
        }
        ///post
        ///


        public async Task<ActionResult<DTO.Salary>> Insert(DTO.Salary salarydto)
        {
            var salary = new DAL.Salary
            {
                AnnualGrossSalary = salarydto.AnnualGrossSalary,
                TaxDeductions = salarydto.TaxDeductions,
                CurrencyType = salarydto.CurrencyType,

            };
            decimal _value = 0;
            foreach (var itemdto in salarydto.SalaryDetails)
            {
                var mapperitem = MapperConfig.SalaryDetailrev();
                var item = mapperitem.Map<DAL.SalaryDetail>(itemdto);
                salary.SalaryDetails.Add(item);
                _value += item.Amount;
            }

            salary.EstimatedMonthlySalary = _value - salarydto.TaxDeductions;



            _repoSalary.Add(salary);


            var result = await _unitofwork.SaveAsync();
            if (result > 0)
            {
                var mapper = MapperConfig.Salary();
                var CountriesToReturn = mapper.Map<DTO.Salary>(salary);
                return Ok(CountriesToReturn);
            }
            return BadRequest("can not add salary");
        }



        [HttpPut("{id}")]
        public async Task<ActionResult<DTO.Salary>> Update(int id, DTO.Salary salarydto)
        {

            var salary = await _repoSalary.All.Where(a => a.Id == id).Include(a => a.SalaryDetails).FirstOrDefaultAsync();
            if (salary == null)
            {
                return NotFound();
            }
            salary.AnnualGrossSalary = salarydto.AnnualGrossSalary;
            salary.CurrencyType = salarydto.CurrencyType;
            salary.TaxDeductions = salarydto.TaxDeductions;

            decimal _value = 0;
            _repoSalaryDetail.RemoveRange(salary.SalaryDetails);


            foreach (var itemdto in salarydto.SalaryDetails)
            {
                var mapperitem = MapperConfig.SalaryDetailrev();
                var item = mapperitem.Map<DAL.SalaryDetail>(itemdto);
                salary.SalaryDetails.Add(item);
                _value += item.Amount;
            }
            salary.EstimatedMonthlySalary = _value - salarydto.TaxDeductions;
            _repoSalary.Update(salary);
            var result = await _unitofwork.SaveAsync();
            if (result <= 0)
            {
                return BadRequest("couldn't update slalry");
            }
            return Ok(salarydto);
        }




    }
    }

