using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblGoodsReciveNumberToBillApproved
{
    public int IntGrnid { get; set; }

    public string? Grncode { get; set; }

    public int? IntCsId { get; set; }

    public string? Cscode { get; set; }

    public int? Poid { get; set; }

    public string? IntPoNumberOrPocode { get; set; }

    public int? Prid { get; set; }

    public string? IntPrnoOrPrcode { get; set; }

    public bool? IntQastatus { get; set; }

    public decimal? StrReceivedQuantity { get; set; }

    public decimal? StrReceivedQuantityAmount { get; set; }

    public int? IntRfqid { get; set; }

    public string? Rfqcode { get; set; }

    public int? IntUpdateBy { get; set; }

    public int? IntCreateBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public bool? IsActive { get; set; }
}
