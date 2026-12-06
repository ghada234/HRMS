using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BLL
{
    public class Warning
    {
        public static void Insert(string Title, string Describtion, DateTime Date, List<string> _EmpList)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.Warning _NewWarning = new DAL.Warning();

            _NewWarning.Date = Date;
            _NewWarning.Describtion = Describtion;
            _NewWarning.Title = Title;

            _NewWarning.AddedBy = Shared.LoggedInEmployee.Id;
            _NewWarning.CreationDate = DateTime.Now;


            if (_EmpList.Where(a => a.ToString() != "").Count() != 0)

                foreach (string item in _EmpList)
                    _NewWarning.Employee_Warnings.Add(new DAL.Employee_Warning() { EmployeeId = int.Parse(item), WarningId = _NewWarning.Id });


            _Context.Warnings.Add(_NewWarning);
            _Context.SaveChanges();

            BLL.Notifications.InsertToSpecifiedEmployees(BLL.Shared.LoggedInEmployee.Id, "You recive a warning about " + Title, _EmpList);
        }

        public static void Update(int Id, string Title, string Describtion, DateTime Date, List<string> _EmpList)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.Warning _NewWarning = _Context.Warnings.Where(a => a.Id == Id).FirstOrDefault();

            _NewWarning.Date = Date;
            _NewWarning.Describtion = Describtion;
            _NewWarning.Title = Title;


            foreach (var item in _Context.Employee_Warnings.Where(a => a.WarningId == Id))
                _Context.Employee_Warnings.Remove(item);
            if (_EmpList.Where(a => a.ToString() != "").Count() != 0)
                foreach (string item in _EmpList)
                    _NewWarning.Employee_Warnings.Add(new DAL.Employee_Warning() { EmployeeId = int.Parse(item), WarningId = _NewWarning.Id });


            _Context.SaveChanges();
        }

        public static void Delete(int Id)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            _Context.Warnings.Remove(_Context.Warnings.Where(a => a.Id == Id).FirstOrDefault());
            _Context.SaveChanges();
        }

        public static IEnumerable<DAL.Warning> GetAll()
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return _Context.Warnings;
        }
    }
}
