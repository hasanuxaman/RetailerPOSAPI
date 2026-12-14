using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblPastingOrder
{
    public long IntPastingOrderId { get; set; }

    public string StrPastingOrderNo { get; set; } = null!;

    public string StrBookCode { get; set; } = null!;

    public long IntBookSizeId { get; set; }

    public long IntBookSettingsId { get; set; }

    public decimal NumPlanForma { get; set; }

    public decimal NumReceivedForma { get; set; }

    public decimal NumAcceptedForma { get; set; }

    public long IntBookPageInfoId { get; set; }

    public long IntPastingInnerInfoId { get; set; }

    public long IntPastingFormaInfoId { get; set; }

    public long IntPastingPostaniInfoId { get; set; }

    public long? IntMachineInnerId { get; set; }

    public long IntMachineFormaId { get; set; }

    public long? IntMachinePostaniId { get; set; }

    public decimal NumTotalBookForma { get; set; }

    public long IntBookCoverId { get; set; }

    public long IntBookBindingTypeId { get; set; }

    public long? IntRunInfo { get; set; }

    public long? IntZuriInfo { get; set; }

    public long IntPastingPartyId { get; set; }

    public decimal? NumPastingBillForma { get; set; }

    public decimal NumPastingBill { get; set; }

    public decimal? NumTotalPastingBill { get; set; }

    public long? IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }

    public string? StrComment { get; set; }
}
