using System;
using System.Collections.Generic;

namespace DAL;

public partial class BlogsComment
{
    public int Id { get; set; }

    public DateTime Date { get; set; }

    public string Comment { get; set; } = null!;

    public int LikeCount { get; set; }

    public int BlogsId { get; set; }

    public int EmployeeId { get; set; }

    public DateTime CreationDate { get; set; }

    public int DisLikeCount { get; set; }

    public virtual Blog Blogs { get; set; } = null!;

    public virtual Employee Employee { get; set; } = null!;
}
