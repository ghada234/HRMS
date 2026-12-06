using System;
using System.Collections.Generic;

namespace DTO;

public class Attendance
{
    public int Id { get; set; }

    public int EmployeeId { get; set; }

    public int CalenderId { get; set; }

    public DateTime? SignIn { get; set; }

    public string? SignInDescribtion { get; set; }

    public int? SignInStatus { get; set; }

    public DateTime? SignOut { get; set; }

    public string? SignOutDescribtion { get; set; }

    public int? SignOutStatus { get; set; }

    public DateTime CreationDate { get; set; }

    public int? SignOutDuration { get; set; }
    public string? EmployeeFirstName { get; set; }
    public string? EmployeeMiddleName { get; set; }
    public string? EmployeeLastName { get; set; }
    public DateTime? CalenderDate { get; set; } 
}
