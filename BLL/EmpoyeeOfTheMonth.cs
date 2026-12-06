using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BLL
{
    public class EmployeeOfTheMonth
    {
        public static void Insert(int EmployeeId)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.EmployeeOfTheMonth _NewEmployeeOfTheMonth = new DAL.EmployeeOfTheMonth();

            _NewEmployeeOfTheMonth.ToEmployeeId = EmployeeId;
            _NewEmployeeOfTheMonth.CreationDate = DateTime.Now;
            _NewEmployeeOfTheMonth.AddedBy = Shared.LoggedInEmployee.Id;

            _Context.EmployeeOfTheMonths.Add(_NewEmployeeOfTheMonth);
            _Context.SaveChanges();

            DAL.Employee _Obj = BLL.Employee.LoadAllNotIncludingInEmployeeExit().Where(a => a.Id == EmployeeId).FirstOrDefault();
            BLL.Notifications.InsertToAllEmployee("Employee Of the Month is :" + _Obj.FirstName + " " + _Obj.MiddleName + " " + _Obj.LastName);
        }

        public static void Update(int Id, int EmployeeId)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.EmployeeOfTheMonth _NewEmployeeOfTheMonth = _Context.EmployeeOfTheMonths.Where(a => a.Id == Id).FirstOrDefault();

            _NewEmployeeOfTheMonth.ToEmployeeId = EmployeeId;
            _Context.SaveChanges();
        }

        public static void Delete(int Id)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            _Context.EmployeeOfTheMonths.Remove(_Context.EmployeeOfTheMonths.Where(a => a.Id == Id).FirstOrDefault());
            _Context.SaveChanges();
        }

        public static IEnumerable<DAL.EmployeeOfTheMonth> GetAll()
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return _Context.EmployeeOfTheMonths;
        }
        public static bool IsExist(int EmpId)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DateTime Start = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            DateTime End = (new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(1).AddDays(-1));


            return (_Context.EmployeeExits.Where(a => a.EmployeeId == EmpId && DateTime.Now >= Start && DateTime.Now <= End).Count() > 0) ? true : false;
        }
        public static bool IsExist(int Id, int EmpId)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return (_Context.EmployeeExits.Where(a => a.EmployeeId == EmpId && DateTime.Now >= new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1) && DateTime.Now <= (new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(1).AddDays(-1)) && a.Id != Id).Count() > 0) ? true : false;
        }
    }
}
