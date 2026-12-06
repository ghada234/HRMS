using System;
using System.Collections.Generic;

namespace DTO;

public class Notifications_Employee
{
    public int Id { get; set; }

    public int NotificationsId { get; set; }

    public int EmployeeId { get; set; }

    public bool IsRead { get; set; }

}
