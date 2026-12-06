using System;
using System.Collections.Generic;

namespace DAL;

public partial class BlogsPhoto
{
    public int Id { get; set; }

    public int BlogsId { get; set; }

    public string FileName { get; set; } = null!;

    public string? Title { get; set; }

    public string? Description { get; set; }

    public DateTime? Date { get; set; }

    public DateTime CreationDate { get; set; }

    public int AddedBy { get; set; }

    public virtual Employee AddedByNavigation { get; set; } = null!;

    public virtual Blog Blogs { get; set; } = null!;
}
