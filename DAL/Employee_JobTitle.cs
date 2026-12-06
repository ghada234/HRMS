using System;
using System.Collections.Generic;

namespace DAL;

public partial class Employee_JobTitle
{
    public int Id { get; set; }

    public int JobTitleId { get; set; }

    public int EmployeeId { get; set; }

    public virtual Employee Employee { get; set; } = null!;

    public virtual JobTitle JobTitle { get; set; } = null!;
}
