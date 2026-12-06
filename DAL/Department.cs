using System;
using System.Collections.Generic;

namespace DAL;

public partial class Department
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Information { get; set; } = null!;

    public int ParentId { get; set; }

    public string Place { get; set; } = null!;

    public int StationsId { get; set; }

    public DateTime CreationDate { get; set; }

    public int? AddedBy { get; set; }

    public virtual Employee? AddedByNavigation { get; set; }

    public virtual ICollection<Contract> Contracts { get; set; } = new List<Contract>();

    public virtual ICollection<RecruitmentJob> RecruitmentJobs { get; set; } = new List<RecruitmentJob>();

    public virtual Station Stations { get; set; } = null!;

    public virtual ICollection<Transfeer> Transfeers { get; set; } = new List<Transfeer>();
}
