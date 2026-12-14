using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblFlowStepsRowRelation
{
    public long IntFlowStepsRowRelationId { get; set; }

    public long IntFlowHeaderId { get; set; }

    public long IntCurrentFlowStepsListRowId { get; set; }

    public long? IntCurrentFlowStatuLevel { get; set; }

    public long IntNextFlowStepsListRowId { get; set; }

    public long? IntNextFlowStatuLevel { get; set; }

    public bool? IsFinalLevel { get; set; }

    public long? IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsStatus { get; set; }

    public bool? IsActive { get; set; }
}
