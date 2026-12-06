using System;
using System.Collections.Generic;

namespace DTO;

public class Department
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Information { get; set; } = null!;

    public int ParentId { get; set; }

    public string Place { get; set; } = null!;

    public int StationsId { get; set; }

    public DateTime CreationDate { get; set; }

    public int? AddedBy { get; set; }

    public string? StationsName { get; set; }
    public string? AddedByFirstName { get; set; }
    public string? AddedByMiddleName { get; set; }
    public string? AddedByLastName { get; set; }
}
