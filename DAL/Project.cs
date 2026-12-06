using System;
using System.Collections.Generic;

namespace DAL;

public partial class Project
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public string ProjectDescription { get; set; } = null!;

    public string ContactPerson { get; set; } = null!;

    public string ContactTele { get; set; } = null!;

    public DateTime CreationDate { get; set; }

    public int AddedBy { get; set; }

    public virtual Employee AddedByNavigation { get; set; } = null!;

    public virtual ICollection<Assignment> Assignments { get; set; } = new List<Assignment>();

    public virtual ICollection<Employee_Project> EmployeeProjects { get; set; } = new List<Employee_Project>();

    public virtual ICollection<TimeSheet_Record> TimeSheetRecords { get; set; } = new List<TimeSheet_Record>();
}
