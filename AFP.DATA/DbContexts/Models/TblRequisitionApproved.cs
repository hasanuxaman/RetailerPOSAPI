using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblRequisitionApproved
{
    public int IntRequisitionId { get; set; }

    public string? StrRequisitionCode { get; set; }

    public int? IntProductId { get; set; }

    public int? IntBusinessUnitId { get; set; }

    public int? IntRequesitionTypeOrForId { get; set; }

    public int? IntItemMaster { get; set; }

    public int? IntItemGroup { get; set; }

    public int? IntItemCategoryId { get; set; }

    public decimal? DecCurrentStock { get; set; }

    public decimal? RequesitionQnty { get; set; }

    public DateTime? ExpectedDeliveryDate { get; set; }

    public int? IntStoreNameId { get; set; }

    public string? DeliveryAt { get; set; }

    public int? CreateBy { get; set; }

    public DateTime? CreateDate { get; set; }

    public int? UpdateBy { get; set; }

    public DateTime? UpdateDate { get; set; }

    public bool? IsNewProduct { get; set; }

    public bool? IsExist { get; set; }

    public bool? IsActive { get; set; }

    public string? StrPurposeReasone { get; set; }

    public bool? IsCsrequired { get; set; }

    public bool? IsRfqcompleted { get; set; }

    public bool? IsCscompleted { get; set; }
}
