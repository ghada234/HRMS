using System;
using System.Collections.Generic;

namespace DAL;

public partial class Complaint
{
    public int Id { get; set; }

    public int FromEmployeeId { get; set; }

    public string Title { get; set; } = null!;

    public DateTime Date { get; set; }

    public string Describtion { get; set; } = null!;

    public DateTime CreationDate { get; set; }

    public int AddedBy { get; set; }

    public virtual Employee AddedByNavigation { get; set; } = null!;

    public virtual ICollection<Employee_Compilaint> EmployeeCompilaints { get; set; } = new List<Employee_Compilaint>();

    public virtual Employee FromEmployee { get; set; } = null!;
}
