using System;
using System.Collections.Generic;

namespace DTO;

public class Blog
{
    public int Id { get; set; }

    public DateTime CreationDate { get; set; }

    public string Title { get; set; } = null!;

    public DateTime Date { get; set; }

    public string Description { get; set; } = null!;

    public int Blogs_CategoryId { get; set; }

    public int AddedBy { get; set; }

    public int DisLikeCount { get; set; }

    public int LikeCount { get; set; }

}
