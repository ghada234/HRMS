using System;
using System.Collections.Generic;

namespace DTO;

public class Resignation
{
    public int Id { get; set; }

    public int EmployeeId { get; set; }

    public string Reason { get; set; } = null!;

    public DateTime NoticeDate { get; set; }

    public DateTime ResignationsDate { get; set; }

    public DateTime CreationDate { get; set; }

    public int AddedBy { get; set; }

}
