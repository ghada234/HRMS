using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BLL
{
    public class Badges_Employee
    {
        public static void Insert(int EmployeeId, int Type)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.Badges_Employee _NewBadges_Employee = new DAL.Badges_Employee();

            _NewBadges_Employee.ToEmployeeId = EmployeeId;
            _NewBadges_Employee.Type = Type;
            _NewBadges_Employee.CreationDate = DateTime.Now;
            _NewBadges_Employee.AddedBy = Shared.LoggedInEmployee.Id;

            _Context.Badges_Employees.Add(_NewBadges_Employee);
            _Context.SaveChanges();


            DAL.Employee _Obj = BLL.Employee.LoadAllNotIncludingInEmployeeExit().Where(a => a.Id == EmployeeId).FirstOrDefault();
            BLL.Notifications.InsertToAllEmployeeInSameDepartment(EmployeeId, _Obj.FirstName + " " + _Obj.MiddleName + " " + _Obj.LastName + " has a new " + BLL.Shared.Enums.Load<BLL.Shared.Enums.BadgeType>().Where(a => a.Key == Type).FirstOrDefault().Value + " badge.");
        }

        public static void Update(int Id, int EmployeeId, int Type)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.Badges_Employee _NewBadges_Employee = _Context.Badges_Employees.Where(a => a.Id == Id).FirstOrDefault();

            _NewBadges_Employee.ToEmployeeId = EmployeeId;
            _NewBadges_Employee.Type = Type;
            _Context.SaveChanges();
        }

        public static void Delete(int Id)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            _Context.Badges_Employees.Remove(_Context.Badges_Employees.Where(a => a.Id == Id).FirstOrDefault());
            _Context.SaveChanges();
        }

        public static IEnumerable<DAL.Badges_Employee> GetAll()
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return _Context.Badges_Employees;
        }

        public static bool IsExist(int ToEmployeeId, int Type, DateTime _Date)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return (_Context.Badges_Employees.Where(a => a.ToEmployeeId == ToEmployeeId && a.CreationDate.Year == _Date.Year && a.CreationDate.Month == _Date.Month && a.CreationDate.Day == _Date.Day && a.Type == Type).Count() > 0) ? true : false; ;
        }
        public static bool IsExist(int Id, int ToEmployeeId, int Type, DateTime _Date)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return (_Context.Badges_Employees.Where(a => a.ToEmployeeId == ToEmployeeId && a.CreationDate.Year == _Date.Year && a.CreationDate.Month == _Date.Month && a.CreationDate.Day == _Date.Day && a.Type == Type && a.Id != Id).Count() > 0) ? true : false; ;
        }
    }
}
