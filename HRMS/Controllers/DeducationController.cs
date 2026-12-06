using DAL;
using DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Repository;

namespace HRMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DeducationController : BaseApiController
    {
        private readonly IUnitOfWork<HRMSContext> _unitofwork;
        private readonly IGenericRepository<DAL.Deduction> _repoDeducation;
        private readonly IGenericRepository<DAL.Employee> _repoEmployee;

        public DeducationController(Repository.IUnitOfWork<HRMSContext> unitofwork, Repository.IGenericRepository<DAL.Deduction> RepoDeducation, Repository.IGenericRepository<DAL.Employee> RepoEmployee)
        {
            _unitofwork = unitofwork;
            _repoDeducation = RepoDeducation;
            _repoEmployee = RepoEmployee;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DTO.Deduction>> GetDeducationById(int Id)
        {
            var deducation = await _repoDeducation.All.Include(a => a.AddedByNavigation).Include(a => a.Employee).Where(a => a.Id == Id).FirstOrDefaultAsync();
            var mapper = MapperConfig.Deducation();
            var deducationToReturn = mapper.Map<DTO.Deduction>(deducation);
            return Ok(deducationToReturn);
        }

        [HttpGet]
        public async Task<ActionResult<IList<DTO.Deduction>>> GetALL()
        {
            var deducation = await _repoDeducation.All.Include(a => a.AddedByNavigation).Include(a => a.Employee).ToListAsync();
            var mapper = MapperConfig.Deducation();
            var deducationDTO = mapper.Map<IList<DTO.Deduction>>(deducation);
            return Ok(deducationDTO);
        }



        [HttpPost]
        public async Task<ActionResult<DTO.Deduction>> Insert(DTO.Deduction deducationDTO)
        {
            var deducation = new DAL.Deduction
            {
                Describtion = deducationDTO.Describtion,
                CreationDate = DateTime.Now,
                Date = deducationDTO.Date,
                EmployeeId = deducationDTO.EmployeeId,
                Amount = deducationDTO.Amount,

                AddedBy = deducationDTO.AddedBy,
                Title = deducationDTO.Title
            };

            _repoDeducation.Add(deducation);
            var result = await _unitofwork.SaveAsync();
            if (result > 0)
            {
                var mapper = MapperConfig.Deducation();
                var dedToReturn = mapper.Map<DTO.Deduction>(deducation);
                return Ok(dedToReturn);
            }
            return BadRequest("can not add deducation");
        }


        [HttpPut("{id}")]
        public async Task<ActionResult<DTO.Deduction>> Update(int id, DTO.Deduction deducationDTO)
        {
            var deducation = await _repoDeducation.All.Where(a => a.Id == id).FirstOrDefaultAsync();
            if (deducation == null)
            {
                return NotFound();
            }
            deducation.Describtion = deducationDTO.Describtion;
            deducation.Date = deducationDTO.Date;

            deducation.EmployeeId = deducationDTO.EmployeeId;

            deducation.Title = deducationDTO.Title;
            deducation.Amount = deducationDTO.Amount;


            //_repoLoan.Add(loan);
            _repoDeducation.Update(deducation);
            var result = await _unitofwork.SaveAsync();
            if (result <= 0)
            {
                return BadRequest("couldn't update deducation");
            }
            return Ok(deducationDTO);
        }


    }
}
