using System;
using System.Collections.Generic;

namespace DAL;

public partial class NewsCategory
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public DateTime CreationDate { get; set; }

    public int AddedBy { get; set; }

    public virtual Employee AddedByNavigation { get; set; } = null!;

    public virtual ICollection<NewsItem> NewsItems { get; set; } = new List<NewsItem>();
}
