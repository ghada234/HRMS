using System;
using System.Collections.Generic;

namespace DAL;

public partial class Badges_Employee
{
    public int Id { get; set; }

    public int ToEmployeeId { get; set; }

    public int AddedBy { get; set; }

    public DateTime CreationDate { get; set; }

    public int Type { get; set; }

    public virtual Employee AddedByNavigation { get; set; } = null!;

    public virtual Employee ToEmployee { get; set; } = null!;
}
