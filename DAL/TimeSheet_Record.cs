using System;
using System.Collections.Generic;

namespace DAL;

public partial class TimeSheet_Record
{
    public int Id { get; set; }

    public DateTime Date { get; set; }

    public string Note { get; set; } = null!;

    public int RequiredTimeInMinuts { get; set; }

    public int TimeSheetPhaseId { get; set; }

    public int EmployeeId { get; set; }

    public DateTime CreationDate { get; set; }

    public int ProjectsId { get; set; }

    public virtual Employee Employee { get; set; } = null!;

    public virtual Project Projects { get; set; } = null!;

    public virtual TimeSheet_Phase TimeSheetPhase { get; set; } = null!;
}
