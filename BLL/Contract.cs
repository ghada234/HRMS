using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BLL
{
    public class Contract
    {
        public static void InsertContractAndSalary(
            int StationId, int DepId, string ContractDescription, string ContractTitle,
            int EmployeeId, string EmployeeTitle, DateTime HireDate, int JobTitleId,
            int ContractType, decimal AnnualGrossSalary, decimal TaxDeductions, int CurrencyType, List<DAL.SalaryDetail> SalaryDetailsList)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.Contract _NewContract = new DAL.Contract();

            //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
            ////////////////////////////////////////////////////// Insert Contract//////////////////////////////////////////////////////////////////////////
            //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

            foreach (var item in _Context.Contracts.Where(a => a.EmployeeId == EmployeeId))
            {
                item.IsLastContract = false;
            }

            _NewContract.ContractDescription = ContractDescription;
            _NewContract.ContractTitle = ContractTitle;
            _NewContract.EmployeeId = EmployeeId;
            _NewContract.EmployeeTitle = EmployeeTitle;
            _NewContract.HireDate = HireDate;
            _NewContract.JobTitleId = JobTitleId;
            _NewContract.Type = ContractType;
            _NewContract.StationsId = StationId;
            _NewContract.DepartmentId = DepId;
            _NewContract.IsLastContract = true;
            _NewContract.CreationDate = DateTime.Now;
            _NewContract.AddedBy = Shared.LoggedInEmployee.Id;
            _Context.Contracts.Add(_NewContract);


            //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
            ////////////////////////////////////////////////////// Insert Salary//////////////////////////////////////////////////////////////////////////
            //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
            _NewContract.Salary = new DAL.Salary();
            _NewContract.Salary.AnnualGrossSalary = AnnualGrossSalary;
            _NewContract.Salary.TaxDeductions = TaxDeductions;
            _NewContract.Salary.CurrencyType = CurrencyType;
            decimal _value = 0;
            if (SalaryDetailsList != null)
            {
                foreach (var item in SalaryDetailsList)
                {
                    _NewContract.Salary.SalaryDetails.Add(item);
                    _value += item.Amount;
                }
            }

            _NewContract.Salary.EstimatedMonthlySalary = _value - TaxDeductions;
            // Save
            _Context.SaveChanges();
        }

        public static void UpdateContractAndSalary(int Id, int StationId, int DepId, string ContractDescription, string ContractTitle,
            int EmployeeId, string EmployeeTitle, DateTime HireDate, int JobTitleId,
            int ContractType, decimal AnnualGrossSalary, decimal TaxDeductions, int CurrencyType, List<DAL.SalaryDetail> SalaryDetailsList)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.Contract _NewContract = _Context.Contracts.Where(a => a.Id == Id).FirstOrDefault();

            _NewContract.ContractDescription = ContractDescription;
            _NewContract.ContractTitle = ContractTitle;
            _NewContract.EmployeeId = EmployeeId;
            _NewContract.EmployeeTitle = EmployeeTitle;
            _NewContract.HireDate = HireDate;
            _NewContract.JobTitleId = JobTitleId;
            _NewContract.Type = ContractType;
            _NewContract.StationsId = StationId;
            _NewContract.DepartmentId = DepId;

            _NewContract.Salary.AnnualGrossSalary = AnnualGrossSalary;
            _NewContract.Salary.CurrencyType = CurrencyType;
            _NewContract.Salary.TaxDeductions = TaxDeductions;

            // Calculate Monthly Salary
            decimal _value = 0;
            foreach (DAL.SalaryDetail item in _Context.Contracts.Where(a => a.Id == Id).FirstOrDefault().Salary.SalaryDetails.ToList())
                _Context.SalaryDetails.Remove(item);

            _Context.SaveChanges();
            foreach (DAL.SalaryDetail item in SalaryDetailsList)
            {
                _NewContract.Salary.SalaryDetails.Add(item);
                _value += item.Amount;
            }
            _NewContract.Salary.EstimatedMonthlySalary = _value - TaxDeductions;
            _Context.SaveChanges();
        }

        public static void Delete(int Id)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            _Context.Contracts.Remove(_Context.Contracts.Where(a => a.Id == Id).FirstOrDefault());
            _Context.SaveChanges();
        }

        public static IEnumerable<DAL.Contract> GetAll()
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return _Context.Contracts.Where(a => a.IsLastContract);
        }

        public static bool IsExist(int EmployeeId, int JobTitleId, int StationId, int DepId)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return (_Context.Contracts.Where(a => a.EmployeeId == EmployeeId && a.JobTitleId == JobTitleId && a.StationsId == StationId && a.DepartmentId == DepId).Count() > 0) ? true : false;
        }
        public static bool IsExist(int Id, int EmployeeId, int JobTitleId, int StationId, int DepId)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return (_Context.Contracts.Where(a => a.EmployeeId == EmployeeId && a.JobTitleId == JobTitleId && a.StationsId == StationId && a.DepartmentId == DepId && a.Id != Id).Count() > 0) ? true : false;
        }
    }
}
