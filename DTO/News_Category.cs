using System;
using System.Collections.Generic;

namespace DTO;

public class News_Category
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public DateTime CreationDate { get; set; }

    public int AddedBy { get; set; }

}
