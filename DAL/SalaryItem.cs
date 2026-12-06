using System;
using System.Collections.Generic;

namespace DAL;

public partial class SalaryItem
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public decimal Amount { get; set; }

    public int SalaryPayslipsId { get; set; }

    public int Hrmodule { get; set; }

    public virtual SalaryPayslip SalaryPayslips { get; set; } = null!;
}
