using System;
using System.Collections.Generic;

namespace DTO;

public class Message
{
    public int Id { get; set; }

    public DateTime CreationDate { get; set; }

    public string Message1 { get; set; } = null!;

    public int FromEMployeeId { get; set; }

    public bool IsRead { get; set; }

    public int ParentId { get; set; }

    public int ToEmployeeId { get; set; }

}
