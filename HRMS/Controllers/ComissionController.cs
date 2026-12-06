using DAL;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Repository;

namespace HRMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ComissionController : BaseApiController
    {
        private readonly IUnitOfWork<HRMSContext> _unitofwork;
        private readonly IGenericRepository<DAL.Commission> _repoCommission;
        private readonly IGenericRepository<DAL.Employee> _repoEmployee;

        public ComissionController(Repository.IUnitOfWork<HRMSContext> unitofwork, Repository.IGenericRepository<DAL.Commission> RepoCommission, Repository.IGenericRepository<DAL.Employee> RepoEmployee)
        {
            _unitofwork = unitofwork;
            _repoCommission = RepoCommission;
            _repoEmployee = RepoEmployee;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DTO.Commission>> GetcomissionById(int Id)
        {
            var comission = await _repoCommission.All.Include(a => a.AddedByNavigation).Include(a => a.Employee).Where(a => a.Id == Id).FirstOrDefaultAsync();
            var mapper = MapperConfig.Comission();
            var comissionToReturn = mapper.Map<DTO.Commission>(comission);
            return Ok(comissionToReturn);
        }

        [HttpGet]
        public async Task<ActionResult<IList<DTO.Commission>>> GetALL()
        {
            var comission = await _repoCommission.All.Include(a => a.AddedByNavigation).Include(a => a.Employee).ToListAsync();
            var mapper = MapperConfig.Comission();
            var comissionDTO = mapper.Map<IList<DTO.Commission>>(comission);
            return Ok(comissionDTO);
        }


        [HttpPost]
        public async Task<ActionResult<DTO.Commission>> Insert(DTO.Commission comissionDTO)
        {
            var comission = new DAL.Commission
            {
                Describtion = comissionDTO.Describtion,
                CreationDate = DateTime.Now,
                Date = comissionDTO.Date,
                EmployeeId = comissionDTO.EmployeeId,
                Amount = comissionDTO.Amount,

                AddedBy = comissionDTO.AddedBy,
                Title = comissionDTO.Title
            };

            _repoCommission.Add(comission);
            var result = await _unitofwork.SaveAsync();
            if (result > 0)
            {
                var mapper = MapperConfig.Comission();
                var comToReturn = mapper.Map<DTO.Commission>(comission);
                return Ok(comToReturn);
            }
            return BadRequest("can not add comission");
        }


        [HttpPut("{id}")]
        public async Task<ActionResult<DTO.Commission>> Update(int id, DTO.Commission comissionDTO)
        {
            var comission = await _repoCommission.All.Where(a => a.Id == id).FirstOrDefaultAsync();
            if (comission == null)
            {
                return NotFound();
            }
            comission.Describtion = comissionDTO.Describtion;
            comission.Date = comissionDTO.Date;

            comission.EmployeeId = comissionDTO.EmployeeId;

            comission.Title = comissionDTO.Title;
            comission.Amount = comissionDTO.Amount;


            //_repoLoan.Add(loan);
            _repoCommission.Update(comission);
            var result = await _unitofwork.SaveAsync();
            if (result <= 0)
            {
                return BadRequest("couldn't update Exit");
            }
            return Ok(comissionDTO);
        }





    }
}
