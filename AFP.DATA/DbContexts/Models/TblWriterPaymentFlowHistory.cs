using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblWriterPaymentFlowHistory
{
    public long IntWriterPaymentFlowHistoryId { get; set; }

    public long IntWriterPaymentFlowId { get; set; }

    public long IntFlowStepId { get; set; }

    public string StrAction { get; set; } = null!;

    public string? StrNextAction { get; set; }

    public string? StrActionType { get; set; }

    public string? StrComment { get; set; }

    public long IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool IsCancel { get; set; }

    public bool IsActive { get; set; }
}
