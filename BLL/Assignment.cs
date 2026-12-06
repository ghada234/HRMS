using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BLL
{
    public class Assignment
    {
        public static void Insert(int ProjectsId, int Priorty, string Describtion, DateTime StartDate, DateTime EndDate, int EmpId, List<string> _EmpList)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.Assignment _NewAssignment = new DAL.Assignment();

            _NewAssignment.Describtion = Describtion;
            _NewAssignment.EndDate = EndDate;
            _NewAssignment.Priorty = Priorty;
            _NewAssignment.ProjectsId = ProjectsId;
            _NewAssignment.StartDate = StartDate;
            _NewAssignment.CreationDate = DateTime.Now;
            _NewAssignment.FromEmployee = EmpId;
            _NewAssignment.AddedBy = BLL.Shared.LoggedInEmployee.Id;

            if (_EmpList.Where(a => a.ToString() != "").Count() != 0)

                foreach (string item in _EmpList)
                    _NewAssignment.Assigment_Employees.Add(new DAL.Assigment_Employee() { EmployeeId = int.Parse(item), AssignmentId = _NewAssignment.Id });


            _Context.Assignments.Add(_NewAssignment);
            _Context.SaveChanges();



            DAL.Employee _Obj = BLL.Employee.LoadAllNotIncludingInEmployeeExit().Where(a => a.Id == EmpId).FirstOrDefault();
            BLL.Notifications.InsertToSpecifiedEmployees(EmpId, _Obj.FirstName + " " + _Obj.MiddleName + " " + _Obj.LastName + " perform a new Assignment.", _EmpList);

        }

        public static void Update(int Id, int ProjectsId, int Priorty, string Describtion, DateTime StartDate, DateTime EndDate, int EmpId, List<string> _EmpList)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.Assignment _NewAssignment = _Context.Assignments.Where(a => a.Id == Id).FirstOrDefault();

            _NewAssignment.Describtion = Describtion;
            _NewAssignment.EndDate = EndDate;
            _NewAssignment.Priorty = Priorty;
            _NewAssignment.ProjectsId = ProjectsId;
            _NewAssignment.FromEmployee = EmpId;
            _NewAssignment.StartDate = StartDate;


            foreach (var item in _Context.Assigment_Employees.Where(a => a.AssignmentId == Id))
                _Context.Assigment_Employees.Remove(item);
            if (_EmpList.Where(a => a.ToString() != "").Count() != 0)

                foreach (string item in _EmpList)
                    _NewAssignment.Assigment_Employees.Add(new DAL.Assigment_Employee() { EmployeeId = int.Parse(item), AssignmentId = _NewAssignment.Id });

            _Context.SaveChanges();
        }

        public static void Delete(int Id)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            _Context.Assignments.Remove(_Context.Assignments.Where(a => a.Id == Id).FirstOrDefault());
            _Context.SaveChanges();
        }

        public static IEnumerable<DAL.Assignment> GetAll()
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return _Context.Assignments;
        }

        public static bool IsExist(int FromEmployeeId, int _ProjectId, DateTime _StartDate)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return (_Context.Assignments.Where(a => a.FromEmployee == FromEmployeeId && a.StartDate.Year == _StartDate.Year && a.StartDate.Month == _StartDate.Month && a.StartDate.Day == _StartDate.Day && a.ProjectsId == _ProjectId).Count() > 0) ? true : false;
        }

        public static bool IsExist(int Id, int FromEmployeeId, int _ProjectId, DateTime _StartDate)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return (_Context.Assignments.Where(a => a.FromEmployee == FromEmployeeId && a.StartDate.Year == _StartDate.Year && a.StartDate.Month == _StartDate.Month && a.StartDate.Day == _StartDate.Day && a.ProjectsId == _ProjectId && a.Id != Id).Count() > 0) ? true : false; ;
        }
    }
}
