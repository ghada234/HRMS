using System;
using System.Collections.Generic;

namespace DTO;

public class Project
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public string ProjectDescription { get; set; } = null!;

    public string ContactPerson { get; set; } = null!;

    public string ContactTele { get; set; } = null!;
    public List<int> EmpIds { get; set; } = new List<int>();

    public DateTime CreationDate { get; set; }

    public int AddedBy { get; set; }

    public string? AddedByFirstName { get; set; }
    public string? AddedByMiddleName { get; set; }
    public string? AddedByLastName { get; set; }
}
