using System;
using System.Collections.Generic;

namespace DTO;

public class SalaryPayslip
{
    public int Id { get; set; }

    public int EmployeeId { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public int AddedBy { get; set; }

    public DateTime CreationDate { get; set; }

    public decimal TotalSalary { get; set; }
 
    public string? AddedByFirstName { get; set; }
    public string? AddedByMiddleName { get; set; }
    public string? AddedByLastName { get; set; }
    public string? EmployeeFirstName { get; set; }
    public string? EmployeeMiddleName { get; set; }
    public string? EmployeeLastName { get; set; }
    public string? EmployeeEmail { get; set; }
    public string? EmployeeAddress{ get; set; }
    public string? EmployeeMobile { get; set; }

    public virtual ICollection<DTO.SalaryItem> SalaryItems { get; set; } = new List<DTO.SalaryItem>();

}
