using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BLL
{
    public class EmployeeExit
    {
        public static void Insert(string Describtion, DateTime Date, int EmpId, int ExitType, bool IsConductedInterview)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.EmployeeExit _NewEmployeeExit = new DAL.EmployeeExit();

            _NewEmployeeExit.Date = Date;
            _NewEmployeeExit.Describtion = Describtion;
            _NewEmployeeExit.EmployeeId = EmpId;
            _NewEmployeeExit.IsConductedInterview = IsConductedInterview;
            _NewEmployeeExit.Type = ExitType;
            _NewEmployeeExit.CreationDate = DateTime.Now;
            _NewEmployeeExit.AddedBy = Shared.LoggedInEmployee.Id;

            _Context.EmployeeExits.Add(_NewEmployeeExit);
            _Context.SaveChanges();
        }

        public static void Update(int Id, string Describtion, DateTime Date, int EmpId, int ExitType, bool IsConductedInterview)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.EmployeeExit _NewEmployeeExit = _Context.EmployeeExits.Where(a => a.Id == Id).FirstOrDefault();

            _NewEmployeeExit.Date = Date;
            _NewEmployeeExit.Describtion = Describtion;
            _NewEmployeeExit.EmployeeId = EmpId;
            _NewEmployeeExit.IsConductedInterview = IsConductedInterview;
            _NewEmployeeExit.Type = ExitType;

            _Context.SaveChanges();
        }

        public static void Delete(int Id)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            _Context.EmployeeExits.Remove(_Context.EmployeeExits.Where(a => a.Id == Id).FirstOrDefault());
            _Context.SaveChanges();
        }
        public static IEnumerable<DAL.EmployeeExit> GetAll()
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return _Context.EmployeeExits;
        }
        public static bool IsExist(int EmpId)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return (_Context.EmployeeExits.Where(a => a.EmployeeId == EmpId).Count() > 0) ? true : false;
        }
        public static bool IsExist(int Id, int EmpId)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return (_Context.EmployeeExits.Where(a => a.EmployeeId == EmpId && a.Id != Id).Count() > 0) ? true : false;
        }
    }
}
