using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BLL
{
    public class Commissions
    {
        public static void Insert(int EmployeeId, string Title, DateTime Date, string Describtion, decimal Amount)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.Commission _NewCommission = new DAL.Commission();

            _NewCommission.EmployeeId = EmployeeId;
            _NewCommission.Title = Title;
            _NewCommission.Date = Date;
            _NewCommission.Describtion = Describtion;
            _NewCommission.Amount = Amount;

            _NewCommission.CreationDate = DateTime.Now;
            _NewCommission.AddedBy = Shared.LoggedInEmployee.Id;

            _Context.Commissions.Add(_NewCommission);
            _Context.SaveChanges();

            BLL.Notifications.InsertToSpecifiedEmployees(BLL.Shared.LoggedInEmployee.Id, "Congratulations, You have a new commission this month ", new List<string>() { EmployeeId.ToString() });

        }

        public static void Update(int Id, int EmployeeId, string Title, DateTime Date, string Describtion, decimal Amount)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.Commission _NewCommission = _Context.Commissions.Where(a => a.Id == Id).FirstOrDefault();

            _NewCommission.EmployeeId = EmployeeId;
            _NewCommission.Title = Title;
            _NewCommission.Date = Date;
            _NewCommission.Describtion = Describtion;
            _NewCommission.Amount = Amount;
            _Context.SaveChanges();
        }

        public static void Delete(int Id)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            _Context.Commissions.Remove(_Context.Commissions.Where(a => a.Id == Id).FirstOrDefault());
            _Context.SaveChanges();
        }

        public static IEnumerable<DAL.Commission> GetAll()
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return _Context.Commissions;
        }
        public static bool IsExist(int EmployeeId, decimal Amount, DateTime Date)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return (_Context.Commissions.Where(a => a.EmployeeId == EmployeeId && a.CreationDate.Year == Date.Year && a.CreationDate.Month == Date.Month && a.CreationDate.Day == Date.Day && a.Amount == Amount).Count() > 0) ? true : false;
        }
        public static bool IsExist(int Id, int EmployeeId, decimal Amount, DateTime Date)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return (_Context.Commissions.Where(a => a.EmployeeId == EmployeeId && a.CreationDate.Year == Date.Year && a.CreationDate.Month == Date.Month && a.CreationDate.Day == Date.Day && a.Amount == Amount && a.Id != Id).Count() > 0) ? true : false;
        }
    }
}
