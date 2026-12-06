using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BLL
{
    public class Transfeer
    {
        public static void Insert(int StationsId, int DepartmentId, int EmployeeId, DateTime TransfeerDate, string Describtion)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.Transfeer _NewTransfeer = new DAL.Transfeer();

            _NewTransfeer.StationsId = StationsId;
            _NewTransfeer.DepartmentId = DepartmentId;
            _NewTransfeer.EmployeeId = EmployeeId;
            _NewTransfeer.TransfeerDate = TransfeerDate;
            _NewTransfeer.Describtion = Describtion;

            _NewTransfeer.AddedBy = Shared.LoggedInEmployee.Id;
            _NewTransfeer.CreationDate = DateTime.Now;



            DAL.Contract _Contract = _Context.Contracts.Where(a => a.Id == EmployeeId && a.IsLastContract).FirstOrDefault();
            _Contract.StationsId = StationsId;
            _Contract.DepartmentId = DepartmentId;

            _Context.Transfeers.Add(_NewTransfeer);
            _Context.SaveChanges();
        }

        public static void Update(int Id, int StationsId, int DepartmentId, int EmployeeId, DateTime TransfeerDate, string Describtion)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.Transfeer _NewTransfeer = _Context.Transfeers.Where(a => a.Id == Id).FirstOrDefault();

            _NewTransfeer.StationsId = StationsId;
            _NewTransfeer.DepartmentId = DepartmentId;
            _NewTransfeer.EmployeeId = EmployeeId;
            _NewTransfeer.TransfeerDate = TransfeerDate;
            _NewTransfeer.Describtion = Describtion;


            DAL.Contract _Contract = _Context.Contracts.Where(a => a.Id == EmployeeId && a.IsLastContract).FirstOrDefault();
            _Contract.StationsId = StationsId;
            _Contract.DepartmentId = DepartmentId;


            _Context.SaveChanges();
        }

        public static void Delete(int Id)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            _Context.Transfeers.Remove(_Context.Transfeers.Where(a => a.Id == Id).FirstOrDefault());
            _Context.SaveChanges();
        }

        public static IEnumerable<DAL.Transfeer> GetAll()
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return _Context.Transfeers;
        }

        public static bool IsExist(int StationsId, int DepartmentId, int EmployeeId)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return (_Context.Transfeers.Where(a => a.StationsId == StationsId && a.DepartmentId == DepartmentId && a.EmployeeId == EmployeeId).Count() > 0) ? true : false;
        }
        public static bool IsExist(int Id, int StationsId, int DepartmentId, int EmployeeId)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return (_Context.Transfeers.Where(a => a.StationsId == StationsId && a.DepartmentId == DepartmentId && a.EmployeeId == EmployeeId && a.Id != Id).Count() > 0) ? true : false;
        }
    }
}
