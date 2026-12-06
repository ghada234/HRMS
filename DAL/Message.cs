using System;
using System.Collections.Generic;

namespace DAL;

public partial class Message
{
    public int Id { get; set; }

    public DateTime CreationDate { get; set; }

    public string Message1 { get; set; } = null!;

    public int FromEmployeeId { get; set; }

    public bool IsRead { get; set; }

    public int ParentId { get; set; }

    public int ToEmployeeId { get; set; }

    public virtual Employee FromEmployee { get; set; } = null!;

    public virtual Employee ToEmployee { get; set; } = null!;
}
