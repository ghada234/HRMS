using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BLL
{
    public class Achievements
    {
        public static void Insert(int EmployeeId, DateTime Date, string Describtion, string Title)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.Achievement _NewAchievements = new DAL.Achievement();

            _NewAchievements.EmployeeId = EmployeeId;
            _NewAchievements.Date = Date;
            _NewAchievements.Describtion = Describtion;
            _NewAchievements.Title = Title;
            _NewAchievements.CreationDate = DateTime.Now;
            _NewAchievements.AddedBy = Shared.LoggedInEmployee.Id;

            _Context.Achievements.Add(_NewAchievements);
            _Context.SaveChanges();

            DAL.Employee _Obj = BLL.Employee.LoadAllNotIncludingInEmployeeExit().Where(a => a.Id == EmployeeId).FirstOrDefault();
            BLL.Notifications.InsertToAllEmployee(_Obj.FirstName + " " + _Obj.MiddleName + " " + _Obj.LastName + " has new achievement.");
        }

        public static void Update(int Id, int EmployeeId, DateTime Date, string Describtion, string Title)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.Achievement _NewAchievements = _Context.Achievements.Where(a => a.Id == Id).FirstOrDefault();

            _NewAchievements.EmployeeId = EmployeeId;
            _NewAchievements.Date = Date;
            _NewAchievements.Describtion = Describtion;
            _NewAchievements.Title = Title;

            _Context.SaveChanges();
        }

        public static void Delete(int Id)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            _Context.Achievements.Remove(_Context.Achievements.Where(a => a.Id == Id).FirstOrDefault());
            _Context.SaveChanges();
        }

        public static IEnumerable<DAL.Achievement> GetAll()
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return _Context.Achievements;
        }

        public static bool IsExist(int EmployeeId, string Title, DateTime _Date)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return (_Context.Achievements.Where(a => a.EmployeeId == EmployeeId && a.Title == Title && a.Date.Year == _Date.Year  && a.Date.Month == _Date.Month && a.Date.Day == _Date.Day).Count() > 0) ? true : false; ;
        }
        public static bool IsExist(int Id, int EmployeeId, string Title, DateTime _Date)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return (_Context.Achievements.Where(a => a.EmployeeId == EmployeeId && a.Title == Title && a.Date.Year == _Date.Year && a.Date.Month == _Date.Month && a.Date.Day == _Date.Day && a.Id != Id).Count() > 0) ? true : false; ;
        }
    }
}
