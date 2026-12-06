using System;
using System.Collections.Generic;

namespace DAL;

public partial class Notification
{
    public int Id { get; set; }

    public DateTime CreationDate { get; set; }

    public string Message { get; set; } = null!;

    public int FromEmpoyeeId { get; set; }

    public virtual Employee FromEmpoyee { get; set; } = null!;

    public virtual ICollection<NotificationsEmployee> NotificationsEmployees { get; set; } = new List<NotificationsEmployee>();
}
