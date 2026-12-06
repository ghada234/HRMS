using System;
using System.Collections.Generic;

namespace DTO;

public class Deduction
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public DateTime Date { get; set; }

    public string Describtion { get; set; } = null!;

    public decimal Amount { get; set; }

    public int EmployeeId { get; set; }

    public int AddedBy { get; set; }

    public DateTime CreationDate { get; set; }




    public string? AddedByFirstName { get; set; }
    public string? AddedByMiddleName { get; set; }
    public string? AddedByLastName { get; set; }
    public string? EmployeeFirstName { get; set; }
    public string? EmployeeMiddleName { get; set; }
    public string? EmployeeLastName { get; set; }
}
