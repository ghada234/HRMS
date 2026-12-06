using System;
using System.Collections.Generic;

namespace DTO;

public class MenuItem
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string NavigateURL { get; set; } = null!;

}
