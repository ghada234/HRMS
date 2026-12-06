using System;
using System.Collections.Generic;

namespace DAL;

public partial class NotificationsEmployee
{
    public int Id { get; set; }

    public int NotificationsId { get; set; }

    public int EmployeeId { get; set; }

    public bool IsRead { get; set; }

    public virtual Employee Employee { get; set; } = null!;

    public virtual Notification Notifications { get; set; } = null!;
}
