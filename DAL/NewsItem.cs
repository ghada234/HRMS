using System;
using System.Collections.Generic;

namespace DAL;

public partial class NewsItem
{
    public int Id { get; set; }

    public bool Active { get; set; }

    public DateTime Date { get; set; }

    public string? Reference { get; set; }

    public string? Header { get; set; }

    public string? Breif { get; set; }

    public string? Content { get; set; }

    public DateTime CreationDate { get; set; }

    public int NewsCategoryId { get; set; }

    public int AddedBy { get; set; }

    public virtual Employee AddedByNavigation { get; set; } = null!;

    public virtual NewsCategory NewsCategory { get; set; } = null!;
}
