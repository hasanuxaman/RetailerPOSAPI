using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblCountry
{
    public long IntCountryId { get; set; }

    public string StrCountryName { get; set; } = null!;

    public string StrCountryCode { get; set; } = null!;

    public long? IntUpdatedBy { get; set; }

    public long IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }
}
