using System;
using System.Collections.Generic;

namespace DAL;

public partial class Employee_Compilaint
{
    public int Id { get; set; }

    public int EmployeeId { get; set; }

    public int ComplaintsId { get; set; }

    public virtual Complaint Complaints { get; set; } = null!;

    public virtual Employee Employee { get; set; } = null!;
}
