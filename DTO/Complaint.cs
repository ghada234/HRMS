using System;
using System.Collections.Generic;

namespace DTO;

public class Complaint
{
    public int Id { get; set; }

    public int FromEmployeeId { get; set; }

    public string Title { get; set; } = null!;

    public DateTime Date { get; set; }

    public string Describtion { get; set; } = null!;
    public List<int> EmpIds { get; set; } = new List<int>();

    public DateTime CreationDate { get; set; }

    public int AddedBy { get; set; }
    public string? AddedByFirstName { get; set; }
    public string? AddedByMiddleName { get; set; }
    public string? AddedByLastName { get; set; }
    public string? FromEmployeeFirstName { get; set; }
    public string? FromEmployeeMiddleName { get; set; }
    public string? FromEmployeeLastName { get; set; }
}
