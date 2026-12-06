using System;
using System.Collections.Generic;

namespace DTO;

public class Notification
{
    public int Id { get; set; }

    public DateTime CreationDate { get; set; }

    public string Message { get; set; } = null!;

    public int FromEmpoyeeId { get; set; }

}
