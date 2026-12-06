using System;
using System.Collections.Generic;

namespace DAL;

public partial class TimeSheet_Phase
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public DateTime CreationDate { get; set; }

    public int AddedBy { get; set; }

    public virtual Employee AddedByNavigation { get; set; } = null!;

    public virtual ICollection<TimeSheet_Record> TimeSheetRecords { get; set; } = new List<TimeSheet_Record>();
}
