using System;
using System.Collections.Generic;

namespace DAL;

public partial class Attendance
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

    public virtual Calender Calender { get; set; } = null!;

    public virtual Employee Employee { get; set; } = null!;
}
