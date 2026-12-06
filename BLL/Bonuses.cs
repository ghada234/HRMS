using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BLL
{
    public class Bonuses
    {
        public static void Insert(int EmployeeId, string Title, DateTime Date, string Describtion, decimal Amount)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.Bonus   _NewBonus = new DAL.Bonus();

            _NewBonus.EmployeeId = EmployeeId;
            _NewBonus.Title = Title;
            _NewBonus.Date = Date;
            _NewBonus.Describtion = Describtion;
            _NewBonus.Amount = Amount;

            _NewBonus.CreationDate = DateTime.Now;
            _NewBonus.AddedBy = Shared.LoggedInEmployee.Id;

            _Context.Bonus.Add(_NewBonus);
            _Context.SaveChanges();

            BLL.Notifications .InsertToAllEmployee("Bouns!!!! :D");

        }

        public static void Update(int Id, int EmployeeId, string Title, DateTime Date, string Describtion, decimal Amount)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.Bonus _NewBonus = _Context.Bonus.Where(a => a.Id == Id).FirstOrDefault();

            _NewBonus.EmployeeId = EmployeeId;
            _NewBonus.Title = Title;
            _NewBonus.Date = Date;
            _NewBonus.Describtion = Describtion;
            _NewBonus.Amount = Amount;
            _Context.SaveChanges();
        }

        public static void Delete(int Id)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            _Context.Bonus.Remove(_Context.Bonus.Where(a => a.Id == Id).FirstOrDefault());
            _Context.SaveChanges();
        }

        public static IEnumerable<DAL.Bonus> GetAll()
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return _Context.Bonus;
        }
        public static bool IsExist(int EmployeeId, decimal Amount, DateTime Date)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return (_Context.Bonus.Where(a => a.EmployeeId == EmployeeId && a.CreationDate.Year == Date.Year && a.CreationDate.Month == Date.Month && a.CreationDate.Day == Date.Day && a.Amount == Amount).Count() > 0) ? true : false;
        }
        public static bool IsExist(int Id,int EmployeeId, decimal Amount, DateTime Date)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return (_Context.Bonus.Where(a => a.EmployeeId == EmployeeId && a.CreationDate.Year == Date.Year && a.CreationDate.Month == Date.Month && a.CreationDate.Day == Date.Day && a.Amount == Amount&&a.Id!=Id).Count() > 0) ? true : false;
        }
    }
}
