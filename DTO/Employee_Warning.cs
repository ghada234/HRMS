using System;
using System.Collections.Generic;

namespace DTO;

public class Employee_Warning
{
    public int Id { get; set; }

    public int EmployeeId { get; set; }

    public int WarningId { get; set; }
    public string? EmployeeFirstName { get; set; }
    public string? EmployeeMiddleName { get; set; }
    public string? EmployeeLastName { get; set; }
    public string? WarningTitle { get; set; }
}
