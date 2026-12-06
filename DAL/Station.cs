using System;
using System.Collections.Generic;

namespace DAL;

public partial class Station
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Information { get; set; } = null!;

    public string Place { get; set; } = null!;

    public DateTime CreationDate { get; set; }

    public int? AddedBy { get; set; }

    public virtual Employee? AddedByNavigation { get; set; }

    public virtual ICollection<Contract> Contracts { get; set; } = new List<Contract>();

    public virtual ICollection<Department> Departments { get; set; } = new List<Department>();

    public virtual ICollection<RecruitmentJob> RecruitmentJobs { get; set; } = new List<RecruitmentJob>();

    public virtual ICollection<Transfeer> Transfeers { get; set; } = new List<Transfeer>();
}
