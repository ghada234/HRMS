using System;
using System.Collections.Generic;

namespace DAL;

public partial class Salary
{
    public int Id { get; set; }

    public int CurrencyType { get; set; }

    public decimal TaxDeductions { get; set; }

    public decimal AnnualGrossSalary { get; set; }

    public decimal EstimatedMonthlySalary { get; set; }

    public virtual ICollection<Contract> Contracts { get; set; } = new List<Contract>();

    public virtual ICollection<SalaryDetail> SalaryDetails { get; set; } = new List<SalaryDetail>();
}
