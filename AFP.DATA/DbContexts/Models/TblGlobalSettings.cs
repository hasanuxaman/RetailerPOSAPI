using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblGlobalSettings
{
    public int IntId { get; set; }

    public string StrSettingkey { get; set; } = null!;

    public string? StrSettingValue { get; set; }

    public string StrDataType { get; set; } = null!;

    public string? StrDescription { get; set; }

    public long? IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }
}
