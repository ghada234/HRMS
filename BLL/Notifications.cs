using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BLL
{
    public class Notifications
    {
        public static void InsertToAllEmployee(string Message)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.Notification _NewNotification = new DAL.Notification();

            _NewNotification.FromEmpoyeeId = BLL.Shared.LoggedInEmployee.Id;
            _NewNotification.Message = Message;
            _NewNotification.CreationDate = DateTime.Now;

            List<int> EmployeesIds = BLL.Employee.LoadAllNotIncludingInEmployeeExit().ToList().Select(a => a.Id).ToList();

            foreach (int item in EmployeesIds)
                _NewNotification.Notifications_Employees.Add(new DAL.Notifications_Employee() { EmployeeId = item, NotificationsId = _NewNotification.Id });


            _Context.Notifications.Add(_NewNotification);
            _Context.SaveChanges();
        }

        public static void InsertToAllEmployeeInSameDepartment(int FormEmployeeId, string Message)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.Notification _NewNotification = new DAL.Notification();

            _NewNotification.FromEmpoyeeId = BLL.Shared.LoggedInEmployee.Id;
            _NewNotification.Message = Message;
            _NewNotification.CreationDate = DateTime.Now;

            int DepartmentId = BLL.Contract.GetAll().Where(a => a.EmployeeId == FormEmployeeId).FirstOrDefault().DepartmentId;
            List<int> EmployeesIds = BLL.Contract.GetAll().Where(a => a.DepartmentId == DepartmentId).Select(a => a.Employee.Id).ToList();
            foreach (int item in EmployeesIds)
                _NewNotification.Notifications_Employees.Add(new DAL.Notifications_Employee() { EmployeeId = item, NotificationsId = _NewNotification.Id });


            _Context.Notifications.Add(_NewNotification);
            _Context.SaveChanges();
        }

        public static void InsertToAllEmployeeInSameStations(int _StationId, string Message)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.Notification _NewNotification = new DAL.Notification();

            _NewNotification.FromEmpoyeeId = BLL.Shared.LoggedInEmployee.Id;
            _NewNotification.Message = Message;
            _NewNotification.CreationDate = DateTime.Now;


            List<int> EmployeesIds = BLL.Contract.GetAll().Where(a => a.StationsId == _StationId).Select(a => a.Employee.Id).ToList();
            foreach (int item in EmployeesIds)
                _NewNotification.Notifications_Employees.Add(new DAL.Notifications_Employee() { EmployeeId = item, NotificationsId = _NewNotification.Id });

            _Context.Notifications.Add(_NewNotification);
            _Context.SaveChanges();
        }

        public static void InsertToSpecifiedEmployees(int FormEmployeeId, string Message, List<string> EmpIDs)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.Notification _NewNotification = new DAL.Notification();

            _NewNotification.FromEmpoyeeId = FormEmployeeId;
            _NewNotification.Message = Message;
            _NewNotification.CreationDate = DateTime.Now;

            foreach (string item in EmpIDs)
                _NewNotification.Notifications_Employees.Add(new DAL.Notifications_Employee() { EmployeeId = int.Parse(item), NotificationsId = _NewNotification.Id });

            _Context.Notifications.Add(_NewNotification);
            _Context.SaveChanges();
        }

        public static void Read()
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            List<DAL.Notifications_Employee> _List = _Context.Notifications_Employees.Where(a => a.EmployeeId == BLL.Shared.LoggedInEmployee.Id).ToList();
            foreach (var _Obj in _List)
                _Obj.IsRead = true;
            _Context.SaveChanges();
        }

        public static IEnumerable<DAL.Notification> GetAll()
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return _Context.Notifications;
        } 
        
        public static IEnumerable<DAL.Notifications_Employee> LoadNotification_Employee()
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return _Context.Notifications_Employees;
        }
    }
}
