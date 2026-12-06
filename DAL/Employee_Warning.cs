using System;
using System.Collections.Generic;

namespace DAL;

public partial class Employee_Warning
{
    public int Id { get; set; }

    public int EmployeeId { get; set; }

    public int WarningId { get; set; }

    public virtual Employee Employee { get; set; } = null!;

    public virtual Warning Warning { get; set; } = null!;
}
