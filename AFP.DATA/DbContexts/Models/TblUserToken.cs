using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblUserToken
{
    public long IntUserTokenId { get; set; }

    public string? StrJwtToken { get; set; }

    public long? IntUserId { get; set; }

    public DateTime? DteExpirationTime { get; set; }

    public DateTime? DteCurrentTime { get; set; }

    public string? StrDeviceId { get; set; }

    public string? StrIpAddress { get; set; }
}
