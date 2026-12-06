using System;
using System.Collections.Generic;

namespace DAL;

public partial class Transfeer
{
    public int Id { get; set; }

    public int StationsId { get; set; }

    public int DepartmentId { get; set; }

    public int EmployeeId { get; set; }

    public DateTime TransfeerDate { get; set; }

    public string Describtion { get; set; } = null!;

    public DateTime CreationDate { get; set; }

    public int AddedBy { get; set; }

    public virtual Employee AddedByNavigation { get; set; } = null!;

    public virtual Department Department { get; set; } = null!;

    public virtual Employee Employee { get; set; } = null!;

    public virtual Station Stations { get; set; } = null!;
}
