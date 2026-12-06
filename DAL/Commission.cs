using System;
using System.Collections.Generic;

namespace DAL;

public partial class Commission
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public DateTime Date { get; set; }

    public string Describtion { get; set; } = null!;

    public decimal Amount { get; set; }

    public int EmployeeId { get; set; }

    public int AddedBy { get; set; }

    public DateTime CreationDate { get; set; }

    public virtual Employee AddedByNavigation { get; set; } = null!;

    public virtual Employee Employee { get; set; } = null!;
}
