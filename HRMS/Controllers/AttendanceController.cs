using System.Diagnostics.Metrics;
using System.Net;
using AutoMapper;
using System;
using System.Globalization;

//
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
    public class AttendanceController : BaseApiController
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly Repository.IGenericRepository<DAL.Employee> _RepoEmployee;
        private readonly Repository.IUnitOfWork<HRMSContext> _UnitOfWork;
        private readonly Repository.IGenericRepository<DAL.Attendance> _RepoAttendance;
        public AttendanceController(
            IWebHostEnvironment webHostEnvironment, IHttpContextAccessor httpContextAccessor,
            Repository.IUnitOfWork<HRMSContext> unitofwork
            , Repository.IGenericRepository<DAL.Attendance> RepoAttendance, Repository.IGenericRepository<DAL.Employee> RepoEmployee

            )
        {
            _webHostEnvironment = webHostEnvironment;
            _httpContextAccessor = httpContextAccessor;
            _UnitOfWork = unitofwork;
            _RepoAttendance = RepoAttendance;
            _RepoEmployee = RepoEmployee;
        }

        //get all attendance by employee id
        [HttpGet("{id}")]
        public async Task<ActionResult<DTO.Attendance>> GetAttendanceById(int Id)
        {
            var Attendance = await _RepoAttendance.All.Include(a => a.Employee).Include(a => a.Calender).Where(a => a.EmployeeId == Id).ToListAsync();
            var mapper = MapperConfig.Attendance();


            var AttendenceToReturn = mapper.Map<List<DTO.Attendance>>(Attendance);
            return Ok(AttendenceToReturn);
        }

        //get all attendance by month and employeeid


        [HttpGet("date")]

        public async Task<ActionResult<DTO.Attendance>> getattendancebydatebyempid([FromQuery] AttendanceParams attenparams)
        {
            int selectedMonth = attenparams.Month;
            int selectedYear = attenparams.Year;

            var startOfMonth = new DateTime(selectedYear, selectedMonth, 1);
            var endOfMonth = startOfMonth.AddMonths(1).AddDays(-1);
            var attendance = await _RepoAttendance.All
  .Include(a => a.Employee)
           .Include(a => a.Calender)
          .Where(a => a.EmployeeId == attenparams.EmployeeId && a.SignIn.HasValue && a.SignIn >= startOfMonth && a.SignIn <= endOfMonth)
          .ToListAsync();

            var mapper = MapperConfig.Attendance();
            var attendanceToReturn = mapper.Map<List<DTO.Attendance>>(attendance);

            return Ok(attendanceToReturn);


        }
       


        //get attendence  by datetime of today and by employee id that i used it to get attendance and edit it to signout leave for employee
        [HttpGet("date/{id}")]
        public async Task<ActionResult<DTO.Attendance>> GetAttendanceByDatetIme(int Id)
        {
            var today = DateTime.Now;
            var Attendance = await _RepoAttendance.All
                .Include(a => a.Employee)
                .Include(a => a.Calender)
                .Where(a => a.EmployeeId == Id && a.SignIn.HasValue && a.SignIn.Value.DayOfYear == today.DayOfYear)
                .FirstOrDefaultAsync();
            var mapper = MapperConfig.Attendance();


            var AttendenceToReturn = mapper.Map<DTO.Attendance>(Attendance);
            return Ok(AttendenceToReturn);
        }





        [HttpGet("emp/{EmpId}")]
        public async Task<ActionResult<DTO.Attendance>> GetAttendanceForCurrentMonthByEmployee(int EmpId)
        {
            var Attendance = await _RepoAttendance.All.Include(a => a.Employee).Include(a => a.Calender).Where(a => a.EmployeeId == EmpId).Where(a =>
            a.Calender.Date.Year == DateTime.Now.Year
            &&
            a.Calender.Date.Month == DateTime.Now.Month
            ).FirstOrDefaultAsync();
            var mapper = MapperConfig.Attendance();

            var CountriesToReturn = mapper.Map<DTO.Attendance>(Attendance);
            return Ok(CountriesToReturn);
        }
        [HttpGet]
        public async Task<ActionResult<DTO.Attendance>> GetAttendanceForCurrentMonthAllEmployees()
        {
            var Attendance = await _RepoAttendance.All.Include(a => a.Employee).Include(a => a.Calender).Where(a =>
            a.Calender.Date.Year == DateTime.Now.Year
            &&
            a.Calender.Date.Month == DateTime.Now.Month
            ).FirstOrDefaultAsync();
            var mapper = MapperConfig.Attendance();

            var CountriesToReturn = mapper.Map<DTO.Attendance>(Attendance);
            return Ok(CountriesToReturn);
        }
        //[HttpDelete("{id}")]
        //public async Task<ActionResult<IList<DTO.Attendance>>> Delete(int id)
        //{
        //    var Attendance = await _RepoAttendance.All.Where(a => a.Id == id).FirstOrDefaultAsync();
        //    if (Attendance == null)
        //    {

        //        return NotFound();
        //    }
        //    _RepoAttendance.Remove(Attendance);
        //    await _UnitOfWork.SaveAsync();
        //    return Ok(GetALL());
        //}
        [HttpPost]
        public async Task<ActionResult<DTO.Attendance>> Attendme(DTO.Attendance AttendanceDTO)
        {
            var Attendance = new DAL.Attendance
            {
                EmployeeId = AttendanceDTO.EmployeeId,
                CreationDate = DateTime.Now,
                CalenderId = 1,
                SignIn = DateTime.Now,
                SignInStatus = AttendanceDTO.SignInStatus,
                SignInDescribtion = AttendanceDTO.SignInDescribtion,
            };
            _RepoAttendance.Add(Attendance);
            var result = await _UnitOfWork.SaveAsync();
            if (result > 0)
            {
                var mapper = MapperConfig.Attendance();
                var EmplyeeToReturn = mapper.Map<DTO.Attendance>(Attendance);
                return Ok(EmplyeeToReturn);
            }
            return BadRequest("can not add Attendance");
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<DTO.Attendance>> Leave(int id, DTO.Attendance AttendanceDTO)
        {
            var Attendance = await _RepoAttendance.All.Include(a => a.Employee).Where(a => a.Id == id).FirstOrDefaultAsync();
            if (Attendance == null)
            {
                Attendance = new DAL.Attendance
                {
                    EmployeeId = AttendanceDTO.EmployeeId,
                    CreationDate = DateTime.Now,
                    CalenderId = AttendanceDTO.CalenderId,
                };
            }
            Attendance.CalenderId = 1;
            Attendance.SignOut = DateTime.Now;
            Attendance.SignOutStatus = AttendanceDTO.SignOutStatus;
            Attendance.SignOutDescribtion = AttendanceDTO.SignOutDescribtion;
            Attendance.SignOutDuration = AttendanceDTO.SignOutDuration;
            _RepoAttendance.Update(Attendance);

            var result = await _UnitOfWork.SaveAsync();
            if (result > 0)
            {
                var mapper = MapperConfig.Attendance();
                var EmplyeeToReturn = mapper.Map<DTO.Attendance>(Attendance);
                return Ok(EmplyeeToReturn);
            }
            return BadRequest("can not add Attendance");
        }
    }
}
