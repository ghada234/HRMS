using System;
using System.Collections.Generic;

namespace DAL;

public partial class MenuItem
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string NavigateUrl { get; set; } = null!;

    public virtual ICollection<Permission> Permissions { get; set; } = new List<Permission>();
}
