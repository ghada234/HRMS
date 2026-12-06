using System;
using System.Collections.Generic;

namespace DAL;

public partial class Employee_Memo
{
    public int Id { get; set; }

    public int EmployeeId { get; set; }

    public int MemoId { get; set; }

    public virtual Employee Employee { get; set; } = null!;

    public virtual Memo Memo { get; set; } = null!;
}
