using System;
using System.Collections.Generic;

namespace DAL;

public partial class RecruitmentCandidate
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Resume { get; set; } = null!;

    public string Mobile { get; set; } = null!;

    public string Email { get; set; } = null!;

    public DateTime CreationDate { get; set; }

    public int RecruitmentJobsId { get; set; }

    public int AddedBy { get; set; }

    public virtual Employee AddedByNavigation { get; set; } = null!;

    public virtual RecruitmentJob RecruitmentJobs { get; set; } = null!;
}
