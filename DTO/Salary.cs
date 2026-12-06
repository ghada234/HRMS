using System;
using System.Collections.Generic;

namespace DTO;

public class Salary
{
    public int Id { get; set; }

    public int CurrencyType { get; set; }

    public decimal TaxDeductions { get; set; }

    public decimal AnnualGrossSalary { get; set; }

    public decimal? EstimatedMonthlySalary { get; set; }

    public List<DTO.SalaryDetail> SalaryDetails { get; set; } = new List<DTO.SalaryDetail>();


}
