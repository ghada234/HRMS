using System;
using System.Collections.Generic;

namespace DAL;

public partial class Permission
{
    public int Id { get; set; }

    public bool CanView { get; set; }

    public bool CanInsert { get; set; }

    public bool CanEdit { get; set; }

    public bool CanDelete { get; set; }

    public int MenuItemsId { get; set; }

    public int ToEmployeeId { get; set; }

    public int AddedBy { get; set; }

    public DateTime CreationDate { get; set; }

    public virtual Employee AddedByNavigation { get; set; } = null!;

    public virtual MenuItem MenuItems { get; set; } = null!;

    public virtual Employee ToEmployee { get; set; } = null!;
}
