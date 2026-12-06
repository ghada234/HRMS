using System;
using System.Collections.Generic;

namespace DTO;

public class Recruitment_Interview
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Mobile { get; set; } = null!;

    public DateTime InterviewDate { get; set; }

    public int AddedBy { get; set; }

    public DateTime CreationDate { get; set; }

    public int Recruitment_JobsId { get; set; }

}
