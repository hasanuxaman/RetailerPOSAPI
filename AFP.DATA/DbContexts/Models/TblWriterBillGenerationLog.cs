using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblWriterBillGenerationLog
{
    public long IntWriterBillGenerationLogId { get; set; }

    public long IntWriterBillGenerationId { get; set; }

    public string StrWriterBillGenerationNo { get; set; } = null!;

    public string StrBookCode { get; set; } = null!;

    public string StrWorkOrderNo { get; set; } = null!;

    public decimal? NumAcceptedWork { get; set; }

    public decimal? NumBillAmountMin { get; set; }

    public decimal? NumBillAmountMax { get; set; }

    public decimal NumAdvisedAmount { get; set; }

    public string? StrComment { get; set; }

    public long? IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }

    public long? IntWriterUserId { get; set; }
}
