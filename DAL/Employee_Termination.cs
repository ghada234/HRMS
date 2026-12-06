using System;
using System.Collections.Generic;

namespace DAL;

public partial class Employee_Termination
{
    public int Id { get; set; }

    public int EmployeeId { get; set; }

    public int TerminationId { get; set; }

    public virtual Employee Employee { get; set; } = null!;

    public virtual Termination Termination { get; set; } = null!;
}
