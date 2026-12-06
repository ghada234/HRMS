using System;
using System.Collections.Generic;

namespace DTO;

public class Achievement
{
    public int Id { get; set; }

    public int EmployeeId { get; set; }

    public string Title { get; set; } = null!;

    public DateTime Date { get; set; }

    public string Describtion { get; set; } = null!;

    public DateTime CreationDate { get; set; }

    public int AddedBy { get; set; }

}
