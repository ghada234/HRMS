using System;
using System.Collections.Generic;

namespace DTO;

public class Permission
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
    public string? menuItemName{ get; set; }
    public string? EmployeeFirstName { get; set; }
    public string? EmployeeMiddleName { get; set; }
    public string? EmployeeLastName { get; set; }

    public string? AddedByFirstName { get; set; }
    public string? AddedByMiddleName { get; set; }
    public string? AddedByLastName { get; set; }
}
