using System;
using System.Collections.Generic;

namespace DAL;

public partial class SalaryPayslip
{
    public int Id { get; set; }

    public int EmployeeId { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public int AddedBy { get; set; }

    public DateTime CreationDate { get; set; }

    public decimal TotalSalary { get; set; }

    public virtual Employee AddedByNavigation { get; set; } = null!;

    public virtual Employee Employee { get; set; } = null!;

    public virtual ICollection<SalaryItem> SalaryItems { get; set; } = new List<SalaryItem>();
}
