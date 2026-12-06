using System;
using System.Collections.Generic;

namespace DTO;

public class Transfeer
{
    public int Id { get; set; }

    public int StationsId { get; set; }

    public int DepartmentId { get; set; }

    public int EmployeeId { get; set; }

    public DateTime TransfeerDate { get; set; }

    public string Describtion { get; set; } = null!;

    public DateTime CreationDate { get; set; }

    public int AddedBy { get; set; }

}
