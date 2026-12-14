using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblPaymentRequistFlowInstance
{
    public long IntFlowInstanceId { get; set; }

    public string StrPaymentRequistCode { get; set; } = null!;

    public long IntFlowHeaderId { get; set; }

    public long IntCurrentStepId { get; set; }

    public string StrStatus { get; set; } = null!;

    public long IntUpdatedBy { get; set; }

    public long IntCreatedBy { get; set; }

    public DateTime DteUpdatedDate { get; set; }

    public DateTime DteCreatedDate { get; set; }

    public bool? IsCancel { get; set; }

    public bool IsActive { get; set; }

    public bool? IsComplete { get; set; }

    public long? IntPaymentIdbufferId { get; set; }
}
