using System;
using System.Collections.Generic;

namespace DTO;

public class Recruitment_Job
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

}
