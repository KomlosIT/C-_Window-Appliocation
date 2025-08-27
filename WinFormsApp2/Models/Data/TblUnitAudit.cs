using System;
using System.Collections.Generic;

namespace WinFormsApp2.Models.Data;

public partial class TblUnitAudit
{
    public int AuditId { get; set; }

    public int? Id { get; set; }

    public string? UnitName { get; set; }

    public DateTime? CreateDate { get; set; }

    public DateTime? LastUpdateDate { get; set; }

    public DateTime? AuditDate { get; set; }

    public string? EventName { get; set; }
}
