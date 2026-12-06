using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BLL
{
    public class Employee
    {
        public static void Insert(
            string FName, string MName, string LName, string Email,
            string Password, DateTime BDate, int Gender, int MartialStatus,
            string Address, string City, string Province, int CountryId, string HomePhoneNumber,
            string MobileNumber, string OfficePhoneNumber, string EmergancyContactPersonName,
            string EmergancyContactPersonMobile, string PhotoPath
            )
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.Employee _NewEmployee = new DAL.Employee();

            //============================================================//
            //Initiallize Employee
            //============================================================//
            _NewEmployee.PhotoPath = PhotoPath;

            _NewEmployee.FirstName = FName;
            _NewEmployee.MiddleName = MName;
            _NewEmployee.LastName = LName;
            _NewEmployee.Password = Password;
            _NewEmployee.Email = Email;
            _NewEmployee.BirthDate = BDate;
            //_NewEmployee.Gender = Gender;
            //_NewEmployee.MartialStatus = MartialStatus;
            _NewEmployee.Address = Address;
            _NewEmployee.City = City;
            _NewEmployee.Province = Province;
            _NewEmployee.CountryId = CountryId;
            _NewEmployee.HomePhoneNumber = HomePhoneNumber;
            _NewEmployee.MobileNumber = MobileNumber;
            _NewEmployee.OfficePhoneNumber = OfficePhoneNumber;
            _NewEmployee.EmergancyContactPersonName = EmergancyContactPersonName;
            _NewEmployee.EmergancyContactPersonMobile = EmergancyContactPersonMobile;
            _NewEmployee.CreationDate = DateTime.Now;
            _NewEmployee.AddedBy = Shared.LoggedInEmployee.Id;

            _Context.Employees.Add(_NewEmployee);
            _Context.SaveChanges();

            // Notifications
            BLL.Notifications.InsertToAllEmployee("New Employee has joind");

            // Permissions
            foreach (var item in BLL.MenuItems.Load())
            {
                BLL.Permission.Insert(_NewEmployee.Id, item.Id, false, false, false, false);
            }
        }

        public static void Update(int Id, string FName, string MName, string LName, string Email,
            string Password, DateTime BDate, int Gender, int MartialStatus,
            string Address, string City, string Province, int CountryId, string HomePhoneNumber,
            string MobileNumber, string OfficePhoneNumber, string EmergancyContactPersonName,
            string EmergancyContactPersonMobile, string PhotoPath)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.Employee _NewEmployee = _Context.Employees.Where(a => a.Id == Id).FirstOrDefault();


            _NewEmployee.PhotoPath = PhotoPath;
            _NewEmployee.FirstName = FName;
            _NewEmployee.MiddleName = MName;
            _NewEmployee.LastName = LName;
            _NewEmployee.Password = Password;
            _NewEmployee.Email = Email;
            _NewEmployee.BirthDate = BDate;
            //_NewEmployee.Gender = Gender;
            //_NewEmployee.MartialStatus = MartialStatus;
            _NewEmployee.Address = Address;
            _NewEmployee.City = City;
            _NewEmployee.Province = Province;
            _NewEmployee.CountryId = CountryId;
            _NewEmployee.HomePhoneNumber = HomePhoneNumber;
            _NewEmployee.MobileNumber = MobileNumber;
            _NewEmployee.OfficePhoneNumber = OfficePhoneNumber;
            _NewEmployee.EmergancyContactPersonName = EmergancyContactPersonName;
            _NewEmployee.EmergancyContactPersonMobile = EmergancyContactPersonMobile;

            _Context.SaveChanges();
        }

        public static void Delete(int Id)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            _Context.Employees.Remove(_Context.Employees.Where(a => a.Id == Id).FirstOrDefault());
            _Context.SaveChanges();
        }

        public static IEnumerable<DAL.Employee> Load()
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return _Context.Employees;
        }

        public static IEnumerable<DAL.Employee> LoadAllNotIncludingInEmployeeExit()
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            List<int> _ExitEmpList = _Context.EmployeeExits.Select(a => a.EmployeeId).ToList();
            return _Context.Employees.Include("Contracts").Include("Contracts.Salary").Where(a => !_ExitEmpList.Contains(a.Id));
        }
        public static IEnumerable<DAL.Employee> LoadTerminated()
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return _Context.Employee_Terminations.Select(a => a.Employee).AsQueryable();
        }
        public static IEnumerable<DAL.Employee> LoadResigned()
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return _Context.Resignations.Select(a => a.Employee).AsQueryable();
        }
        public static IEnumerable<DAL.Employee> LoadTransfeered()
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return _Context.Transfeers.Select(a => a.Employee).AsQueryable();
        }
        public static IEnumerable<DAL.Employee> LoadEmployeeExit()
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return _Context.EmployeeExits.Select(a => a.Employee).AsQueryable();
        }
        public static IEnumerable<DAL.Employee> LoadWarning()
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return _Context.Employee_Warnings.Select(a => a.Employee).AsQueryable();
        }
        public static IEnumerable<DAL.Employee> LoadCompilaints()
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return _Context.Complaints.Select(a => a.FromEmployee).AsQueryable();
        }
        public static bool Login(string Email, string Password)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.Employee _User = _Context.Employees.Where(a => a.Email == Email && a.Password == Password).FirstOrDefault();
            if (_User == null)
            {
                return false;
            }
            else
            {
                if (BLL.EmployeeExit.GetAll().Where(a => a.EmployeeId == _User.Id).Count() == 0)
                {
                    _User.LastSignedIn = DateTime.Now;
                    BLL.Shared.LoggedInEmployee = _User;
                    _Context.SaveChanges();
                    return true;
                }
                return false;
            }
        }

        public static bool IsExist(string Email)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return (_Context.Employees.Where(a => a.Email.ToLower().Trim() == Email.ToLower().Trim()).Count() > 0) ? true : false;
        }
        public static bool IsExist(int Id, string Email)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return (_Context.Employees.Where(a => a.Email.ToLower().Trim() == Email.ToLower().Trim() && a.Id != Id).Count() > 0) ? true : false;
        }
    }
}
