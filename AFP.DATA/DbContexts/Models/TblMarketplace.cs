using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblMarketplace
{
    public int MarketplaceId { get; set; }

    public string MarketPalceName { get; set; } = null!;

    public string? ItemDescription { get; set; }

    public decimal Price { get; set; }

    public int? SellerId { get; set; }

    public int? BuyerId { get; set; }

    public string? Category { get; set; }

    public bool? Status { get; set; }

    public DateTime? CreatedDate { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public string? CreateBy { get; set; }

    public string? UpdateBy { get; set; }

    public bool? IsActive { get; set; }
}
