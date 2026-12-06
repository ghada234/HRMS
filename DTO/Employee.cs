using System;
using System.Collections.Generic;

namespace DTO;

public class Employee
{
    public int? Id { get; set; }

    public string FirstName { get; set; } = null!;

    public string MiddleName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string Email { get; set; } = null!;

    public DateTime BirthDate { get; set; }

    public int Gender { get; set; }

    public int MartialStatus { get; set; }

    public string Address { get; set; } = null!;

    public string City { get; set; } = null!;

    public string Province { get; set; } = null!;

    public int CountryId { get; set; }

    public string HomePhoneNumber { get; set; } = null!;

    public string MobileNumber { get; set; } = null!;

    public string OfficePhoneNumber { get; set; } = null!;

    public string EmergancyContactPersonName { get; set; } = null!;

    public string EmergancyContactPersonMobile { get; set; } = null!;

    public string? PhotoPath { get; set; } = null!;

    public DateTime CreationDate { get; set; }

    public int? AddedBy { get; set; }
    public List<int> JobTitleIds { get; set; } = new List<int>();
    public DateTime? LastSignedIn { get; set; }

    public string? AddedByFirstName { get; set; }
    public string? AddedByMiddleName { get; set; }
    public string? AddedByLastName { get; set; }
}
