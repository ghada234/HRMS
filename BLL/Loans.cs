using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BLL
{
    public class Loans
    {
        public static void Insert(int EmployeeId, string Title, DateTime Date, string Describtion, decimal Amount)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.Loan _NewLoans = new DAL.Loan();

            _NewLoans.EmployeeId = EmployeeId;
            _NewLoans.Title = Title;
            _NewLoans.Date = Date;
            _NewLoans.Describtion = Describtion;
            _NewLoans.Amount = Amount;

            _NewLoans.CreationDate = DateTime.Now;
            _NewLoans.AddedBy = Shared.LoggedInEmployee.Id;

            _Context.Loans.Add(_NewLoans);
            _Context.SaveChanges();

            //BLL.Notifications.InsertToSpecifiedEmployees(EmployeeId, "Employee Of the Month is :" + _Obj.FirstName + " " + _Obj.MiddleName + " " + _Obj.LastName);
     
        }

        public static void Update(int Id, int EmployeeId, string Title, DateTime Date, string Describtion, decimal Amount)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.Loan _NewLoans = _Context.Loans.Where(a => a.Id == Id).FirstOrDefault();

            _NewLoans.EmployeeId = EmployeeId;
            _NewLoans.Title = Title;
            _NewLoans.Date = Date;
            _NewLoans.Describtion = Describtion;
            _NewLoans.Amount = Amount;
            _Context.SaveChanges();
        }

        public static void Delete(int Id)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            _Context.Loans.Remove(_Context.Loans.Where(a => a.Id == Id).FirstOrDefault());
            _Context.SaveChanges();
        }

        public static IEnumerable<DAL.Loan> GetAll()
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return _Context.Loans;
        }
        public static bool IsExist(int EmployeeId, decimal Amount, DateTime Date)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return (_Context.Loans.Where(a => a.EmployeeId == EmployeeId && a.CreationDate.Year == Date.Year && a.CreationDate.Month == Date.Month && a.CreationDate.Day == Date.Day && a.Amount == Amount).Count() > 0) ? true : false;
        }
           public static bool IsExist(int Id,int EmployeeId, decimal Amount, DateTime Date)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return (_Context.Loans.Where(a => a.EmployeeId == EmployeeId && a.CreationDate.Year == Date.Year && a.CreationDate.Month == Date.Month && a.CreationDate.Day == Date.Day && a.Amount == Amount&&a.Id!=Id).Count() > 0) ? true : false;
        } }
}
