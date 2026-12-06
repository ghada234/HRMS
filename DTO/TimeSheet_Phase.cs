using System;
using System.Collections.Generic;

namespace DTO;

public class TimeSheet_Phase
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public DateTime CreationDate { get; set; }

    public int AddedBy { get; set; }
    public string? AddedByFirstName { get; set; }
    public string? AddedByMiddleName { get; set; }
    public string? AddedByLastName { get; set; }
}
