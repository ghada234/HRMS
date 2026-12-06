using System;
using System.Collections.Generic;

namespace DTO;

public class Calender
{
    public int Id { get; set; }

    public DateTime Date { get; set; }

    public int Year { get; set; }

    public int Month { get; set; }

    public int Day { get; set; }

    public string MonthName { get; set; } = null!;

    public string DayName { get; set; } = null!;

    public bool IsWeekEnd { get; set; }
}
