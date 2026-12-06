using System;
using System.Collections.Generic;

namespace DTO;

public class SalaryItem
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public decimal Amount { get; set; }

    public int SalaryPayslipsId { get; set; }

    public int HRModule { get; set; }

}
