using System;
using System.Collections.Generic;

namespace DAL;

public partial class RecruitmentJob
{
    public int Id { get; set; }

    public int StationsId { get; set; }

    public int DepartmentId { get; set; }

    public int JobTitleId { get; set; }

    public int NoOfPositions { get; set; }

    public decimal? SalaryFrom { get; set; }

    public decimal? SalaryTo { get; set; }

    public int AddedBy { get; set; }

    public DateTime CreationDate { get; set; }

    public string Describtion { get; set; } = null!;

    public virtual Employee AddedByNavigation { get; set; } = null!;

    public virtual Department Department { get; set; } = null!;

    public virtual JobTitle JobTitle { get; set; } = null!;

    public virtual ICollection<RecruitmentCandidate> RecruitmentCandidates { get; set; } = new List<RecruitmentCandidate>();

    public virtual ICollection<RecruitmentInterview> RecruitmentInterviews { get; set; } = new List<RecruitmentInterview>();

    public virtual Station Stations { get; set; } = null!;
}
