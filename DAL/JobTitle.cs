using System;
using System.Collections.Generic;

namespace DAL;

public partial class JobTitle
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Describtion { get; set; } = null!;

    public int ParentId { get; set; }

    public DateTime CreationDate { get; set; }

    public int AddedBy { get; set; }

    public virtual Employee AddedByNavigation { get; set; } = null!;

    public virtual ICollection<Contract> Contracts { get; set; } = new List<Contract>();

    public virtual ICollection<Employee_JobTitle> EmployeeJobTitles { get; set; } = new List<Employee_JobTitle>();

    public virtual ICollection<RecruitmentJob> RecruitmentJobs { get; set; } = new List<RecruitmentJob>();
}
