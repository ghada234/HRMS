using System;
using System.Collections.Generic;

namespace DTO;

public class TimeSheet_Record
{
    public int Id { get; set; }

    public DateTime Date { get; set; }

    public string Note { get; set; } = null!;

    public int RequiredTimeInMinuts { get; set; }

    public int TimeSheet_PhaseId { get; set; }

    public int EmployeeId { get; set; }

    public DateTime CreationDate { get; set; }

    public int ProjectsId { get; set; }
    public string? EmployeeFirstName { get; set; }
    public string? EmployeeMiddleName { get; set; }
    public string? EmployeeLastName { get; set; }
    public string? TimeSheet_PhaseName { get; set; }
    public string? TimeSheet_ProjectName{ get; set; }


}
