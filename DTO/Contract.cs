using System;
using System.Collections.Generic;

namespace DTO;

public class Contract
{
    public int Id { get; set; }

    public int Type { get; set; }

    public DateTime HireDate { get; set; }

    public string ContractTitle { get; set; } = null!;

    public string EmployeeTitle { get; set; } = null!;

    public string ContractDescription { get; set; } = null!;

    public int EmployeeId { get; set; }

    public int JobTitleId { get; set; }

    public DateTime CreationDate { get; set; }

    public int AddedBy { get; set; }

    public int StationsId { get; set; }

    public int DepartmentId { get; set; }

    public bool IsLastContract { get; set; }

    public int Salary_Id { get; set; }

    public string? JobTitleName { get; set; }
    public string? EmployeeFirstName { get; set; }
    public string? EmployeeMiddleName { get; set; }
    public string? EmployeeLastName { get; set; }
    public string? StationsName{ get; set; }
    public string? DepartmentName{ get; set; }
    public string? AddedByFirstName { get; set; }
    public string? AddedByMiddleName { get; set; }
    public string? AddedByLastName { get; set; }
}
