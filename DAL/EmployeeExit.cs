using System;
using System.Collections.Generic;

namespace DAL;

public partial class EmployeeExit
{
    public int Id { get; set; }

    public int EmployeeId { get; set; }

    public DateTime Date { get; set; }

    public bool IsConductedInterview { get; set; }

    public int Type { get; set; }

    public string Describtion { get; set; } = null!;

    public DateTime CreationDate { get; set; }

    public int AddedBy { get; set; }

    public virtual Employee AddedByNavigation { get; set; } = null!;

    public virtual Employee Employee { get; set; } = null!;
}
