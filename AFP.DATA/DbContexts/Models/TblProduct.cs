using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblProduct
{
    public int ProductId { get; set; }

    public string? StrProductName { get; set; }

    public string? StrDescription { get; set; }

    public decimal? DeciPrice { get; set; }

    public decimal? DecStockQuantity { get; set; }

    public int? IntItemCategoryId { get; set; }

    public int? IntItemGroupId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? StrProductCode { get; set; }

    public int? IntItemMasterId { get; set; }

    public int? IntProcurmentForOrTypeId { get; set; }

    public int? IntProductType { get; set; }

    public string? StrTechnicalSpacification { get; set; }

    public DateTime? CreateDate { get; set; }

    public int? CreateBy { get; set; }

    public int? UpdateBy { get; set; }

    public DateTime? UpdateDate { get; set; }

    public bool? IsActive { get; set; }
}
