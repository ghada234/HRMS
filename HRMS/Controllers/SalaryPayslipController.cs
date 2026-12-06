using DAL;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Repository;

namespace HRMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalaryPayslipController : BaseApiController {
        private readonly IUnitOfWork<HRMSContext> _unitofwork;
        private readonly Repository.IGenericRepository<DAL.SalaryPayslip> _repoSalaryPaylips;
        private readonly IGenericRepository<DAL.SalaryItem> _repoSalaryItem;

        public SalaryPayslipController(Repository.IUnitOfWork<HRMSContext> unitofwork
            ,Repository.IGenericRepository<DAL.SalaryPayslip> RepoSalaryPayslip
             ,Repository.IGenericRepository<DAL.SalaryItem> RepoSalaryitem)
        {
            _unitofwork = unitofwork;
            _repoSalaryItem = RepoSalaryitem;
            _repoSalaryPaylips = RepoSalaryPayslip;
            
        }



        [HttpGet("{id}")]
        public async Task<ActionResult<DTO.SalaryPayslip>> GetSalaryPayslipById(int Id)
        {
            var salarypayslip = await _repoSalaryPaylips.All.Where(a => a.Id == Id).Include(a => a.SalaryItems).Include(a=>a.AddedByNavigation).Include(a=>a.Employee).FirstOrDefaultAsync();
            if (salarypayslip == null)
            {
                return NotFound();
            }


            var mapper = MapperConfig.SalaryPaySlip();
            var SalaryToReturn = mapper.Map<DTO.SalaryPayslip>(salarypayslip);



            return Ok(SalaryToReturn);
        }


        [HttpGet]
        public async Task<ActionResult<IList<DTO.SalaryPayslip>>> GetALL()
        {
            var salary = await _repoSalaryPaylips.All.Include(a=>a.AddedByNavigation).Include(a=>a.Employee).ToListAsync();
            var mapper = MapperConfig.SalaryPaySlip();
            var salaryDTO = mapper.Map<IList<DTO.SalaryPayslip>>(salary);
            return Ok(salaryDTO);
        }
        ///post
        ///




        public async Task<ActionResult<DTO.SalaryPayslip>> Insert(DTO.SalaryPayslip salarypayslipdto)
        {
            var salarypayslip = new DAL.SalaryPayslip()
            {
              CreationDate=DateTime.Now,
              StartDate=salarypayslipdto.StartDate,
              EndDate=salarypayslipdto.EndDate,
              EmployeeId=salarypayslipdto.EmployeeId,
              AddedBy=salarypayslipdto.AddedBy,


            };
            decimal _value = 0;
            foreach (var itemdto in salarypayslipdto.SalaryItems)
            {
                var mapperitem = MapperConfig.SalaryItemRev();
                var item = mapperitem.Map<DAL.SalaryItem>(itemdto);
              salarypayslip.SalaryItems.Add(item);
                _value += item.Amount;
            }

            salarypayslip.TotalSalary = _value;




            _repoSalaryPaylips.Add(salarypayslip);


            var result = await _unitofwork.SaveAsync();
            if (result > 0)
            {
                var mapper = MapperConfig.SalaryPaySlip();
                var CountriesToReturn = mapper.Map<DTO.SalaryPayslip>(salarypayslip);
                return Ok(CountriesToReturn);
            }
            return BadRequest("can not add salarypayslip");
        }




        [HttpPut("{id}")]
        public async Task<ActionResult<DTO.SalaryPayslip>> Update(int id, DTO.SalaryPayslip salarypayslipdto)
        {

            var salary = await _repoSalaryPaylips.All.Where(a => a.Id == id).Include(a => a.SalaryItems).FirstOrDefaultAsync();
            if (salary == null)
            {
                return NotFound();
            }
            salary.StartDate = salarypayslipdto.StartDate;
            salary.EndDate = salarypayslipdto.EndDate;
            salary.EmployeeId = salarypayslipdto.EmployeeId;
         


            decimal _value = 0;
            _repoSalaryItem.RemoveRange(salary.SalaryItems);


            foreach (var itemdto in salarypayslipdto.SalaryItems)
            {
                var mapperitem = MapperConfig.SalaryItemRev();
                var item = mapperitem.Map<DAL.SalaryItem>(itemdto);
                salary.SalaryItems.Add(item);
                _value += item.Amount;
            }
            salary.TotalSalary = _value;
            _repoSalaryPaylips.Update(salary);
            var result = await _unitofwork.SaveAsync();
            if (result <= 0)
            {
                return BadRequest("couldn't update slalry");
            }
            return Ok(salarypayslipdto);
        }






    }
}
