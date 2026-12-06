using System;
using System.Collections.Generic;

namespace DAL;

public partial class AssigmentEmployee
{
    public int Id { get; set; }

    public int EmployeeId { get; set; }

    public int AssignmentId { get; set; }

    public virtual Assignment Assignment { get; set; } = null!;

    public virtual Employee Employee { get; set; } = null!;
}
