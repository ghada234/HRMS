using System;
using System.Collections.Generic;

namespace DTO;

public class News_Item
{
    public int Id { get; set; }

    public bool Active { get; set; }

    public DateTime Date { get; set; }

    public string? Reference { get; set; }

    public string? Header { get; set; }

    public string? Breif { get; set; }

    public string? Content { get; set; }

    public DateTime CreationDate { get; set; }

    public int News_CategoryId { get; set; }

    public int AddedBy { get; set; }
}
