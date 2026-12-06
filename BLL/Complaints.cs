using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BLL
{
    public class Complaints
    {
        public static void Insert(string Title, string Describtion, DateTime Date, int EmpId, List<string> _EmpList)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.Complaint _NewComplaint = new DAL.Complaint();

            _NewComplaint.Date = Date;
            _NewComplaint.Describtion = Describtion;
            _NewComplaint.Title = Title;
            _NewComplaint.FromEmployeeId = EmpId;
            _NewComplaint.CreationDate = DateTime.Now;
            _NewComplaint.AddedBy = Shared.LoggedInEmployee.Id;
            if (_EmpList.Where(a => a.ToString() != "").Count() != 0)

                foreach (string item in _EmpList)
                    _NewComplaint.Employee_Compilaints.Add(new DAL.Employee_Compilaint() { EmployeeId = int.Parse(item), ComplaintsId = _NewComplaint.Id });


            _Context.Complaints.Add(_NewComplaint);
            _Context.SaveChanges();

            BLL.Notifications.InsertToSpecifiedEmployees(BLL.Shared.LoggedInEmployee.Id, "You have a compilain", _EmpList);

        }

        public static void Update(int Id, string Title, string Describtion, int EmpId, DateTime Date, List<string> _EmpList)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.Complaint _NewComplaint = _Context.Complaints.Where(a => a.Id == Id).FirstOrDefault();

            _NewComplaint.Date = Date;
            _NewComplaint.Describtion = Describtion;
            _NewComplaint.FromEmployeeId = EmpId;
            _NewComplaint.Title = Title;


            foreach (var item in _Context.Employee_Compilaints.Where(a => a.ComplaintsId == Id))
                _Context.Employee_Compilaints.Remove(item);
            if (_EmpList.Where(a => a.ToString() != "").Count() != 0)
                foreach (string item in _EmpList)
                    _NewComplaint.Employee_Compilaints.Add(new DAL.Employee_Compilaint() { EmployeeId = int.Parse(item), ComplaintsId = _NewComplaint.Id });

            _Context.SaveChanges();
        }

        public static void Delete(int Id)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            _Context.Complaints.Remove(_Context.Complaints.Where(a => a.Id == Id).FirstOrDefault());
            _Context.SaveChanges();
        }
        public static IEnumerable<DAL.Complaint> GetAll()
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return _Context.Complaints;
        }

        public static bool IsExist(int FromEmployeeId, DateTime Date, List<string> _EmpList)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return (_Context.Complaints.Where(a => a.FromEmployeeId == FromEmployeeId && a.CreationDate.Year == Date.Year && a.CreationDate.Month == Date.Month && a.CreationDate.Day == Date.Day && a.Employee_Compilaints.ToList().Select(b => b.EmployeeId.ToString()).ToList() == _EmpList).Count() > 0) ? true : false;
        }
        public static bool IsExist(int Id, int FromEmployeeId, DateTime Date, List<string> _EmpList)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return (_Context.Complaints.Where(a => a.FromEmployeeId == FromEmployeeId && a.CreationDate.Year == Date.Year && a.CreationDate.Month == Date.Month && a.CreationDate.Day == Date.Day && a.Employee_Compilaints.ToList().Select(b => b.EmployeeId.ToString()).ToList() == _EmpList && a.Id != Id).Count() > 0) ? true : false;
        }

    }
}
