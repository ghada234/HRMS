using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BLL
{
    public class Promotion
    {
        public static void Insert(string Describtion, DateTime Date, int EmpId)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.Promotion _NewPromotion = new DAL.Promotion();

            _NewPromotion.Date = Date;
            _NewPromotion.Describtion = Describtion;
            _NewPromotion.EmployeeId = EmpId;
            _NewPromotion.CreationDate = DateTime.Now;
            _NewPromotion.AddedBy = Shared.LoggedInEmployee.Id;

            _Context.Promotions.Add(_NewPromotion);
            _Context.SaveChanges();

            BLL.Notifications.InsertToSpecifiedEmployees(BLL.Shared.LoggedInEmployee.Id, "Congratulations,you have been Promoted", new List<string>() { EmpId.ToString() });
        }

        public static void Update(int Id, string Describtion, DateTime Date, int EmpId)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.Promotion _NewPromotion = _Context.Promotions.Where(a => a.Id == Id).FirstOrDefault();

            _NewPromotion.Date = Date;
            _NewPromotion.Describtion = Describtion;
            _NewPromotion.EmployeeId = EmpId;

            _Context.SaveChanges();
        }

        public static void Delete(int Id)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            _Context.Promotions.Remove(_Context.Promotions.Where(a => a.Id == Id).FirstOrDefault());
            _Context.SaveChanges();
        }

        public static IEnumerable<DAL.Promotion> GetAll()
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return _Context.Promotions;
        }

        public static bool IsExist(int EmployeeId, DateTime Date)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return (_Context.Promotions.Where(a => a.EmployeeId == EmployeeId && a.Date.Year == Date.Year && a.Date.Month == Date.Month && a.Date.Day == Date.Day).Count() > 0) ? true : false;
        }
           public static bool IsExist(int Id,int EmployeeId, DateTime Date)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return (_Context.Promotions.Where(a => a.EmployeeId == EmployeeId && a.Date.Year == Date.Year && a.Date.Month == Date.Month && a.Date.Day == Date.Day&&a.Id!=Id).Count() > 0) ? true : false;
        } }
}
