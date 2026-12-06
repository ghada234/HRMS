using System;
using System.Collections.Generic;

namespace DTO;

public class Employee_Termination
{
    public int Id { get; set; }

    public int EmployeeId { get; set; }

    public int TerminationId { get; set; }
    public string? EmployeeFirstName { get; set; }
    public string? EmployeeMiddleName { get; set; }
    public string? EmployeeLastName { get; set; }
    public string? TerminationTitle { get; set; }
}
