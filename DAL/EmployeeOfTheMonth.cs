using System;
using System.Collections.Generic;

namespace DAL;

public partial class EmployeeOfTheMonth
{
    public int Id { get; set; }

    public int ToEmployeeId { get; set; }

    public DateTime CreationDate { get; set; }

    public int AddedBy { get; set; }

    public virtual Employee AddedByNavigation { get; set; } = null!;

    public virtual Employee ToEmployee { get; set; } = null!;
}
