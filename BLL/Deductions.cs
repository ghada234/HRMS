using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BLL
{
    public class Deductions
    {
        public static void Insert(int EmployeeId, string Title, DateTime Date, string Describtion, decimal Amount)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.Deduction  _NewDeductions = new DAL.Deduction();

            _NewDeductions.EmployeeId = EmployeeId;
            _NewDeductions.Title = Title;
            _NewDeductions.Date = Date;
            _NewDeductions.Describtion = Describtion;
            _NewDeductions.Amount = Amount;

            _NewDeductions.CreationDate = DateTime.Now;
            _NewDeductions.AddedBy = Shared.LoggedInEmployee.Id;

            _Context.Deductions.Add(_NewDeductions);
            _Context.SaveChanges();

            BLL.Notifications.InsertToSpecifiedEmployees(BLL.Shared.LoggedInEmployee.Id, "You have a Deduction", new List<string>() { EmployeeId.ToString() });

        }

        public static void Update(int Id, int EmployeeId, string Title, DateTime Date, string Describtion, decimal Amount)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.Deduction _NewDeductions = _Context.Deductions.Where(a => a.Id == Id).FirstOrDefault();

            _NewDeductions.EmployeeId = EmployeeId;
            _NewDeductions.Title = Title;
            _NewDeductions.Date = Date;
            _NewDeductions.Describtion = Describtion;
            _NewDeductions.Amount = Amount;
            _Context.SaveChanges();
        }

        public static void Delete(int Id)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            _Context.Deductions.Remove(_Context.Deductions.Where(a => a.Id == Id).FirstOrDefault());
            _Context.SaveChanges();
        }

        public static IEnumerable<DAL.Deduction> GetAll()
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return _Context.Deductions;
        }

        public static bool IsExist(int EmployeeId, decimal Amount, DateTime Date)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return (_Context.Deductions.Where(a => a.EmployeeId == EmployeeId && a.CreationDate.Year == Date.Year && a.CreationDate.Month == Date.Month && a.CreationDate.Day == Date.Day && a.Amount == Amount).Count() > 0) ? true : false;
        }
        public static bool IsExist(int Id, int EmployeeId, decimal Amount, DateTime Date)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return (_Context.Deductions.Where(a => a.EmployeeId == EmployeeId && a.CreationDate.Year == Date.Year && a.CreationDate.Month == Date.Month && a.CreationDate.Day == Date.Day && a.Amount == Amount && a.Id != Id).Count() > 0) ? true : false;
        }

    }
}
