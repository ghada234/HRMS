using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BLL
{
    public class SalaryPayslip
    {
        public static void Insert(DateTime StartDate, DateTime EndDate, int EmployeeId, List<DAL.SalaryItem> _SalaryItems)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.SalaryPayslip _NewSalaryPayslip = new DAL.SalaryPayslip();


            _NewSalaryPayslip.EmployeeId = EmployeeId;
            _NewSalaryPayslip.StartDate = StartDate;
            _NewSalaryPayslip.EndDate = EndDate;

            _NewSalaryPayslip.CreationDate = DateTime.Now;
            _NewSalaryPayslip.AddedBy = Shared.LoggedInEmployee.Id;

            decimal _value = 0;
            foreach (DAL.SalaryItem item in _SalaryItems)
            {
                _NewSalaryPayslip.SalaryItems.Add(item);
                _value += item.Amount;
            }
            _NewSalaryPayslip.TotalSalary = _value;

            _Context.SalaryPayslips.Add(_NewSalaryPayslip);
            _Context.SaveChanges();
        }

        public static void Update(int Id, DateTime StartDate, DateTime EndDate, int EmployeeId, List<DAL.SalaryItem> _SalaryItems)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.SalaryPayslip _NewSalaryPayslip = _Context.SalaryPayslips.Where(a => a.Id == Id).FirstOrDefault();


            _NewSalaryPayslip.EmployeeId = EmployeeId;
            _NewSalaryPayslip.StartDate = StartDate;
            _NewSalaryPayslip.EndDate = EndDate;

            decimal _value = 0;
            foreach (var item in _Context.SalaryItems.Where(a => a.SalaryPayslipsId == Id))
            {
                _Context.SalaryItems.Remove(item);
            }
            foreach (var item in _SalaryItems)
            {
                _NewSalaryPayslip.SalaryItems.Add(item);
                _value += item.Amount;
            }
            _NewSalaryPayslip.TotalSalary = _value;
            _Context.SaveChanges();
        }

        public static void Delete(int Id)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            _Context.SalaryPayslips.Remove(_Context.SalaryPayslips.Where(a => a.Id == Id).FirstOrDefault());
            _Context.SaveChanges();
        }

        public static IEnumerable<DAL.SalaryPayslip> GetAll()
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return _Context.SalaryPayslips;
        }

        public static bool IsExist(int EmployeeId, int Month)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return (_Context.SalaryPayslips.Where(a => a.EmployeeId == EmployeeId && a.StartDate.Month == Month && a.EndDate.Month - 1 == Month).Count() > 0) ? true : false;
        }
        public static bool IsExist(int Id,int EmployeeId, int Month)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return (_Context.SalaryPayslips.Where(a => a.EmployeeId == EmployeeId && a.StartDate.Month == Month && a.EndDate.Month - 1 == Month && a.Id != Id).Count() > 0) ? true : false;
        }
    }
}
