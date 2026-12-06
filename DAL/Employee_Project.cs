using System;
using System.Collections.Generic;

namespace DAL;

public partial class Employee_Project
{
    public int Id { get; set; }

    public int ProjectsId { get; set; }

    public int EmployeeId { get; set; }

    public virtual Employee Employee { get; set; } = null!;

    public virtual Project Projects { get; set; } = null!;
}
