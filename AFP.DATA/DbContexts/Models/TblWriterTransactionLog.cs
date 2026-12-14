using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblWriterTransactionLog
{
    public long IntWriterTransactionLogId { get; set; }

    public long IntWriterTransactionId { get; set; }

    public string StrWriterTransactionNo { get; set; } = null!;

    public long IntWriterId { get; set; }

    public string? StrWriterBillNo { get; set; }

    public string StrTransactionType { get; set; } = null!;

    public decimal? NumBillAmount { get; set; }

    public decimal? NumPaymentAmount { get; set; }

    public DateTime DteTransactionDate { get; set; }

    public string? StrDescription { get; set; }

    public long IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }

    public long? IntBusinessUnitId { get; set; }
}
