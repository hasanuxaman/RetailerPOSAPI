using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblBillGenerationFlow
{
    public long IntBillGenerationFlowId { get; set; }

    public long IntFlowHeaderId { get; set; }

    public long IntCurrentStepId { get; set; }

    public string StrStatus { get; set; } = null!;

    public long IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool IsCancel { get; set; }

    public bool IsComplete { get; set; }

    public bool IsActive { get; set; }

    public long IntWorkOrderSubTaskId { get; set; }

    public string StrWorkOrderNo { get; set; } = null!;

    public decimal? NumAcceptedWork { get; set; }

    public decimal? NumBillAmountMin { get; set; }

    public decimal? NumBillAmountMax { get; set; }

    public decimal? NumAdvisedAmount { get; set; }

    public long? IntWriterUserId { get; set; }

    public bool IsBillGenerate { get; set; }

    public string? StrComment { get; set; }

    public bool IsBillStart { get; set; }
}
