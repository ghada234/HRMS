using System;
using System.Collections.Generic;

namespace DTO;

public class Badges_Employee
{
    public int Id { get; set; }

    public int ToEmployeeId { get; set; }

    public int AddedBy { get; set; }

    public DateTime CreationDate { get; set; }
    public string? AddedByFirstName { get; set; }
    public string? AddedByMiddleName { get; set; }
    public string? AddedByLastName { get; set; }
    public int Type { get; set; }
    public string? EmployeeFirstName { get; set; }
    public string? EmployeeMiddleName { get; set; }
    public string? EmployeeLastName { get; set; }

    public string? PhotoPath { get; set; }
    public string? Email { get; set; }

}
