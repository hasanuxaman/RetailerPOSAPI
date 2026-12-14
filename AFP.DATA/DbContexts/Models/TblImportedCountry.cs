using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblImportedCountry
{
    public long IntImportedCountryId { get; set; }

    public string StrImportedCountryName { get; set; } = null!;

    public string StrImportedCountryCode { get; set; } = null!;

    public long? IntSbuid { get; set; }

    public long IntActionBy { get; set; }

    public long? IntCreateBy { get; set; }

    public DateTime DteLastActionDate { get; set; }

    public DateTime? DteCreateDate { get; set; }

    public bool IsActive { get; set; }
}
