using System;
using System.Collections.Generic;

namespace DAL;

public partial class BlogsCategory
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public DateTime CreationDate { get; set; }

    public int AddedBy { get; set; }

    public virtual Employee AddedByNavigation { get; set; } = null!;

    public virtual ICollection<Blog> Blogs { get; set; } = new List<Blog>();
}
