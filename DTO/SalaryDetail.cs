using System;
using System.Collections.Generic;

namespace DTO;

public class SalaryDetail
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public decimal Amount { get; set; }

    public int SalaryId { get; set; }
  

}
