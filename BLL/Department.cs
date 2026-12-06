using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BLL
{
    public class Department
    {
        public static void Insert(string Name, string Information, string Place, int ParentId, int StationId)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.Department _NewDepartment = new DAL.Department();

            _NewDepartment.Name = Name;
            _NewDepartment.Information = Information;
            _NewDepartment.Place = Place;
            _NewDepartment.ParentId = ParentId;
            _NewDepartment.StationsId = StationId;
            _NewDepartment.CreationDate = DateTime.Now;
            _NewDepartment.AddedBy = Shared.LoggedInEmployee.Id;

            _Context.Departments.Add(_NewDepartment);
            _Context.SaveChanges();

            BLL.Notifications.InsertToAllEmployee("new department has been added");

        }

        public static void Update(int Id, string Name, string Information, string Place, int ParentId, int StationId)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.Department _Department = _Context.Departments.Where(a => a.Id == Id).FirstOrDefault();

            _Department.Name = Name;
            _Department.Information = Information;
            _Department.Place = Place;
            _Department.ParentId = ParentId;
            _Department.StationsId = StationId;

            _Context.SaveChanges();
        }

        public static IEnumerable<DAL.Department> Load()
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return _Context.Departments;
        }
        public static bool IsExist(string Name, int StationId)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return (_Context.Departments.Where(a => a.Name.ToLower().Trim() == Name.ToLower().Trim() && a.StationsId == StationId).Count() > 0) ? true : false;
        }
        public static bool IsExist(int Id, string Name, int StationId)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return (_Context.Departments.Where(a => a.Name.ToLower().Trim() == Name.ToLower().Trim() && a.StationsId == StationId && a.Id != Id).Count() > 0) ? true : false;
        }
    }
}
