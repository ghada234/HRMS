using System;
using System.Collections.Generic;

namespace DAL;

public partial class Contract
{
    public int Id { get; set; }

    public int Type { get; set; }

    public DateTime HireDate { get; set; }

    public string ContractTitle { get; set; } = null!;

    public string EmployeeTitle { get; set; } = null!;

    public string ContractDescription { get; set; } = null!;

    public int EmployeeId { get; set; }

    public int JobTitleId { get; set; }

    public DateTime CreationDate { get; set; }

    public int AddedBy { get; set; }

    public int StationsId { get; set; }

    public int DepartmentId { get; set; }

    public bool IsLastContract { get; set; }

    public int SalaryId { get; set; }

    public virtual Employee AddedByNavigation { get; set; } = null!;

    public virtual Department Department { get; set; } = null!;

    public virtual Employee Employee { get; set; } = null!;

    public virtual JobTitle JobTitle { get; set; } = null!;

    public virtual Salary Salary { get; set; } = null!;

    public virtual Station Stations { get; set; } = null!;
}
