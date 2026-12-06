using DAL;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Repository;

namespace HRMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoanController : BaseApiController
    {
        private readonly IUnitOfWork<HRMSContext> _unitofwork;
        private readonly IGenericRepository<DAL.Loan> _repoLoan;
        private readonly IGenericRepository<DAL.Employee> _repoEmployee;

        public LoanController(Repository.IUnitOfWork<HRMSContext> unitofwork, Repository.IGenericRepository<DAL.Loan> RepoLoan, Repository.IGenericRepository<DAL.Employee> RepoEmployee) {
            _unitofwork = unitofwork;
            _repoLoan = RepoLoan;
            _repoEmployee = RepoEmployee;
        }




        [HttpGet("{id}")]
        public async Task<ActionResult<DTO.Loan>> GetLoanById(int Id)
        {
            var loan = await _repoLoan.All.Include(a => a.AddedByNavigation).Include(a => a.Employee).Where(a => a.Id == Id).FirstOrDefaultAsync();
            var mapper = MapperConfig.Loan();
            var loanToReturn = mapper.Map<DTO.Loan>(loan);
            return Ok(loanToReturn);
        }

        [HttpGet]
        public async Task<ActionResult<IList<DTO.Loan>>> GetALL()
        {
            var loan = await _repoLoan.All.Include(a=>a.AddedByNavigation).Include(a=>a.Employee).ToListAsync();
            var mapper = MapperConfig.Loan();
            var LoanDTO = mapper.Map<IList<DTO.Loan>>(loan);
            return Ok(LoanDTO);
        }




        [HttpPost]
        public async Task<ActionResult<DTO.Loan>> Insert(DTO.Loan LaonDTO)
        {
            var loan = new DAL.Loan
            {
                Describtion = LaonDTO.Describtion,
                CreationDate = DateTime.Now,
                Date = LaonDTO.Date,
                EmployeeId = LaonDTO.EmployeeId,
                Amount=LaonDTO.Amount,
            
                AddedBy = LaonDTO.AddedBy,
                Title=LaonDTO.Title
            };

            _repoLoan.Add(loan);
            var result = await _unitofwork.SaveAsync();
            if (result > 0)
            {
                var mapper = MapperConfig.Loan();
                var LoanToReturn = mapper.Map<DTO.Loan>(loan);
                return Ok(LoanToReturn);
            }
            return BadRequest("can not add Exit");
        }


        [HttpPut("{id}")]
        public async Task<ActionResult<DTO.Loan>> Update(int id, DTO.Loan loanDTO)
        {
            var loan = await _repoLoan.All.Where(a => a.Id == id).FirstOrDefaultAsync();
            if (loan == null)
            {
                return NotFound();
            }
            loan.Describtion = loanDTO.Describtion;
            loan.Date = loanDTO.Date;
           
            loan.EmployeeId = loanDTO.EmployeeId;
          
            loan.Title = loanDTO.Title;
            loan.Amount = loanDTO.Amount;


            //_repoLoan.Add(loan);
            _repoLoan.Update(loan);
            var result = await _unitofwork.SaveAsync();
            if (result <= 0)
            {
                return BadRequest("couldn't update Exit");
            }
            return Ok(loanDTO);
        }




    }
}
