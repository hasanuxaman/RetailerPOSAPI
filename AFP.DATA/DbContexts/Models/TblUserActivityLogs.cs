using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblUserActivityLogs
{
    public long IntUserActivityLogsId { get; set; }

    public string? StrUserId { get; set; }

    public string? StrUserEmail { get; set; }

    public string? StrPath { get; set; }

    public string? StrMethod { get; set; }

    public string? StrRequestBody { get; set; }

    public string? StrResponseBody { get; set; }

    public long IntStatusCode { get; set; }

    public DateTime DteTimestamp { get; set; }

    public string? StrIpAddress { get; set; }
}
