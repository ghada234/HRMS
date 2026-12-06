using System;
using System.Collections.Generic;

namespace DTO;

public class Blogs_Photo
{
    public int Id { get; set; }

    public int BlogsId { get; set; }

    public string FileName { get; set; } = null!;

    public string? Title { get; set; }

    public string? Description { get; set; }

    public DateTime? Date { get; set; }

    public DateTime CreationDate { get; set; }

    public int AddedBy { get; set; }
}
