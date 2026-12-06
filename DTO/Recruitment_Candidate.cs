using System;
using System.Collections.Generic;

namespace DTO;

public class Recruitment_Candidate
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Resume { get; set; } = null!;

    public string Mobile { get; set; } = null!;

    public string Email { get; set; } = null!;

    public DateTime CreationDate { get; set; }

    public int Recruitment_JobsId { get; set; }

    public int AddedBy { get; set; }

}
