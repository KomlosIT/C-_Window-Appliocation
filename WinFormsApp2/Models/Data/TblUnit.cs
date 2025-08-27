using System;
using System.Collections.Generic;

namespace WinFormsApp2.Models.Data;

public partial class TblUnit
{
    public int Id { get; set; }

    public string? UnitName { get; set; }

    public DateTime? CreateDate { get; set; }

    public DateTime? LastUpdateDate { get; set; }
}
