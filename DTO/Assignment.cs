using System;
using System.Collections.Generic;

namespace DTO;

public class Assignment
{
    public int Id { get; set; }

    public int ProjectsId { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public int Priorty { get; set; }

    public string Describtion { get; set; } = null!;

    public DateTime CreationDate { get; set; }

    public int AddedBy { get; set; }

    public int FromEmployee { get; set; }

}
