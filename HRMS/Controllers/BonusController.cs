using DAL;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Repository;

namespace HRMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BonusController : BaseApiController
    {

        private readonly IUnitOfWork<HRMSContext> _unitofwork;
        private readonly IGenericRepository<DAL.Bonu> _repoBonus;
        private readonly IGenericRepository<DAL.Employee> _repoEmployee;

        public BonusController(Repository.IUnitOfWork<HRMSContext> unitofwork, Repository.IGenericRepository<DAL.Bonu> RepoBonus, Repository.IGenericRepository<DAL.Employee> RepoEmployee)
        {
            _unitofwork = unitofwork;
            _repoBonus = RepoBonus;
            _repoEmployee = RepoEmployee;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DTO.Bonus>> GetBonusById(int Id)
        {
            var Bonus = await _repoBonus.All.Include(a => a.AddedByNavigation).Include(a => a.Employee).Where(a => a.Id == Id).FirstOrDefaultAsync();
            var mapper = MapperConfig.Bonus();
            var BonusToReturn = mapper.Map<DTO.Bonus>(Bonus);
            return Ok(BonusToReturn);
        }

        [HttpGet]
        public async Task<ActionResult<IList<DTO.Bonus>>> GetALL()
        {
            var Bonus = await _repoBonus.All.Include(a => a.AddedByNavigation).Include(a => a.Employee).ToListAsync();
            var mapper = MapperConfig.Bonus();
            var BonusDTO = mapper.Map<IList<DTO.Bonus>>(Bonus);
            return Ok(BonusDTO);
        }



        [HttpPost]
        public async Task<ActionResult<DTO.Bonus>> Insert(DTO.Bonus BonusDTO)
        {
            var Bonus = new DAL.Bonu
            {
                Describtion = BonusDTO.Describtion,
                CreationDate = DateTime.Now,
                Date = BonusDTO.Date,
                EmployeeId = BonusDTO.EmployeeId,
                Amount = BonusDTO.Amount,

                AddedBy = BonusDTO.AddedBy,
                Title = BonusDTO.Title
            };

            _repoBonus.Add(Bonus);
            var result = await _unitofwork.SaveAsync();
            if (result > 0)
            {
                var mapper = MapperConfig.Bonus();
                var dedToReturn = mapper.Map<DTO.Bonus>(Bonus);
                return Ok(dedToReturn);
            }
            return BadRequest("can not add Bonus");
        }


        [HttpPut("{id}")]
        public async Task<ActionResult<DTO.Bonus>> Update(int id, DTO.Bonus BonusDTO)
        {
            var Bonus = await _repoBonus.All.Where(a => a.Id == id).FirstOrDefaultAsync();
            if (Bonus == null)
            {
                return NotFound();
            }
            Bonus.Describtion = BonusDTO.Describtion;
            Bonus.Date = BonusDTO.Date;

            Bonus.EmployeeId = BonusDTO.EmployeeId;

            Bonus.Title = BonusDTO.Title;
            Bonus.Amount = BonusDTO.Amount;


            //_repoLoan.Add(loan);
            _repoBonus.Update(Bonus);
            var result = await _unitofwork.SaveAsync();
            if (result <= 0)
            {
                return BadRequest("couldn't update Bonus");
            }
            return Ok(BonusDTO);
        }


    }



}

