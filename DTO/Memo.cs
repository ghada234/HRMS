using System;
using System.Collections.Generic;

namespace DTO;

public class Memo
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public DateTime Date { get; set; }

    public string Describtion { get; set; } = null!;

    public int FromEmployeeId { get; set; }

    public DateTime CreationDate { get; set; }
    public List<int> EmpIds { get; set; } = new List<int>();
    public int AddedBy { get; set; }
    public string? AddedByFirstName { get; set; }
    public string? AddedByMiddleName { get; set; }
    public string? AddedByLastName { get; set; }
    public string? FromEmployeeFirstName { get; set; }
    public string? FromEmployeeMiddleName { get; set; }
    public string? FromEmployeeLastName { get; set; }

}
