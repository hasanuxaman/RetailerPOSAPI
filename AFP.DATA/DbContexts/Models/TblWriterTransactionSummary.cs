using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblWriterTransactionSummary
{
    public long IntWriterId { get; set; }

    public DateOnly DteMonthYear { get; set; }

    public decimal NumTotalBalance { get; set; }

    public decimal NumTotalGeneratedBalance { get; set; }

    public decimal NumTotalPaymentAmount { get; set; }

    public DateTime DteCreatedDate { get; set; }

    public bool IsActive { get; set; }

    public decimal? NumLastPaymentAmount { get; set; }

    public DateTime? DteLastPaymentDate { get; set; }

    public long? IntBusinessUnitId { get; set; }
}
