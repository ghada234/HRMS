using System;
using System.Collections.Generic;

namespace DAL;

public partial class Assignment
{
    public int Id { get; set; }

    public int ProjectsId { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public int Priorty { get; set; }

    public string Describtion { get; set; } = null!;

    public DateTime CreationDate { get; set; }

    public int AddedBy { get; set; }

    public int FromEmployee { get; set; }

    public virtual Employee AddedByNavigation { get; set; } = null!;

    public virtual ICollection<AssigmentEmployee> AssigmentEmployees { get; set; } = new List<AssigmentEmployee>();

    public virtual Employee FromEmployeeNavigation { get; set; } = null!;

    public virtual Project Projects { get; set; } = null!;
}
