using System;
using System.Collections.Generic;

namespace DAL;

public partial class SalaryDetail
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public decimal Amount { get; set; }

    public int SalaryId { get; set; }

    public virtual Salary Salary { get; set; } = null!;
}
