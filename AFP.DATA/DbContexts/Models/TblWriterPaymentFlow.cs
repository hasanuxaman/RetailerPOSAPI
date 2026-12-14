using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblWriterPaymentFlow
{
    public long IntWriterPaymentFlowId { get; set; }

    public string StrWriterPaymentRequestNo { get; set; } = null!;

    public long IntWriterUserId { get; set; }

    public string? StrBookCode { get; set; }

    public long IntFlowHeaderId { get; set; }

    public long IntCurrentStepId { get; set; }

    public string StrStatus { get; set; } = null!;

    public decimal? NumProposedAmount { get; set; }

    public decimal? NumApprovedAmount { get; set; }

    public long? IntUserBankId { get; set; }

    public long IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool IsCancel { get; set; }

    public bool IsComplete { get; set; }

    public bool IsActive { get; set; }

    public string? StrComment { get; set; }

    public long? IntSubjectId { get; set; }

    public long? IntBusinessUnitId { get; set; }
}
