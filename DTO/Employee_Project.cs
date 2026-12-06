using System;
using System.Collections.Generic;

namespace DTO;

public class Employee_Project
{
    public int Id { get; set; }

    public int ProjectsId { get; set; }

    public int EmployeeId { get; set; }
    public string? EmployeeFirstName { get; set; }
    public string? EmployeeMiddleName { get; set; }
    public string? EmployeeLastName { get; set; }
    public string? ProjectName{ get; set; }
}
