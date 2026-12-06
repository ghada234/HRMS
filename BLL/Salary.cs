using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BLL
{
    public class Salary
    {
        public static void Insert(decimal AnnualGrossSalary, decimal TaxDeductions, int CurrencyType, List<DAL.SalaryDetail> SalaryDetailsList)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.Salary _NewSalary = new DAL.Salary();

            _NewSalary.AnnualGrossSalary = AnnualGrossSalary;
            _NewSalary.TaxDeductions = TaxDeductions;
            _NewSalary.CurrencyType = CurrencyType;
            decimal _value = 0;
            foreach (var item in SalaryDetailsList)
            {
                _NewSalary.SalaryDetails.Add(item);
                _value += item.Amount;
            }

            _NewSalary.EstimatedMonthlySalary = _value - TaxDeductions;
            _Context.Salaries.Add(_NewSalary);
            _Context.SaveChanges();
        }

        public static void Update(int Id, decimal AnnualGrossSalary, decimal TaxDeductions, int CurrencyType, List<DAL.SalaryDetail> SalaryDetailsList)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.Salary _Salary = _Context.Salaries.Where(a => a.Id == Id).FirstOrDefault();

            _Salary.AnnualGrossSalary = AnnualGrossSalary;
            _Salary.CurrencyType = CurrencyType;
            _Salary.TaxDeductions = TaxDeductions;

            decimal _value = 0;

            foreach (var item in _Context.SalaryDetails.Where(a => a.SalaryId == Id))
            {
                _Context.SalaryDetails.Remove(item);
            }
            foreach (var item in SalaryDetailsList)
            {
                _Salary.SalaryDetails.Add(item);
                _value += item.Amount;
            }

            // Calculate Monthly Salary
            _Salary.EstimatedMonthlySalary = _value - TaxDeductions;
            _Context.SaveChanges();
        }

        public static void Delete(int Id)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            _Context.Salaries.Remove(_Context.Salaries.Where(a => a.Id == Id).FirstOrDefault());
            _Context.SaveChanges();
        }

        public static IEnumerable<DAL.Salary> GetAll()
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return _Context.Salaries;
        }
        public static bool IsExist(decimal AnnualGrossSalary, decimal TaxDeductions, int CurrencyType)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return (_Context.Salaries.Where(a => a.CurrencyType == CurrencyType && a.TaxDeductions == TaxDeductions && a.AnnualGrossSalary == AnnualGrossSalary).Count() > 0) ? true : false;
        }
        public static bool IsExist(int Id, decimal AnnualGrossSalary, decimal TaxDeductions, int CurrencyType)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return (_Context.Salaries.Where(a => a.CurrencyType == CurrencyType && a.TaxDeductions == TaxDeductions && a.AnnualGrossSalary == AnnualGrossSalary && a.Id != Id).Count() > 0) ? true : false;
        }
    }
}
