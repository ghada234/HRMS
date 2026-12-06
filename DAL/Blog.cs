using System;
using System.Collections.Generic;

namespace DAL;

public partial class Blog
{
    public int Id { get; set; }

    public DateTime CreationDate { get; set; }

    public string Title { get; set; } = null!;

    public DateTime Date { get; set; }

    public string Description { get; set; } = null!;

    public int BlogsCategoryId { get; set; }

    public int AddedBy { get; set; }

    public int DisLikeCount { get; set; }

    public int LikeCount { get; set; }

    public virtual Employee AddedByNavigation { get; set; } = null!;

    public virtual BlogsCategory BlogsCategory { get; set; } = null!;

    public virtual ICollection<BlogsComment> BlogsComments { get; set; } = new List<BlogsComment>();

    public virtual ICollection<BlogsPhoto> BlogsPhotos { get; set; } = new List<BlogsPhoto>();

    public virtual ICollection<BlogsVideo> BlogsVideos { get; set; } = new List<BlogsVideo>();
}
