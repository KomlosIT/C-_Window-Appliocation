using System;
using System.Collections.Generic;

namespace WinFormsApp2.Models.Data;

public partial class TblEmployee
{
    public int EmployeeId { get; set; }

    public int? PositionId { get; set; }

    public string? PositionName { get; set; }
}
