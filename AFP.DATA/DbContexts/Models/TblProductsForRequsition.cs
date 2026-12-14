using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblProducts
{
    public int ProductItemId { get; set; }

    public string? ProductCode { get; set; }

    public string? ItemName { get; set; }

    public int? ItemMaster { get; set; }

    public int? Group { get; set; }

    public int? Category { get; set; }

    public int? RequisitionType { get; set; }

    public int? ItemType { get; set; }

    public int? PaymentType { get; set; }

    public string? Description { get; set; }

    public string? Height { get; set; }

    public int? HeightUom { get; set; }

    public string? Width { get; set; }

    public int? WidthUom { get; set; }

    public string? Length { get; set; }

    public int? LengthUom { get; set; }

    public string? Weight { get; set; }

    public int? WeightUom { get; set; }

    public string? Volume { get; set; }

    public int? VolumeUom { get; set; }

    public string? Size { get; set; }

    public int? SizeUom { get; set; }

    public string? Unit { get; set; }

    public string? Surface { get; set; }

    public string? WorkingHour { get; set; }

    public string? Origin { get; set; }

    public string? Brand { get; set; }

    public string? Model { get; set; }

    public int? Uom { get; set; }

    public string? DetailFeature { get; set; }

    public DateTime? CreateDate { get; set; }

    public int? CreateBy { get; set; }

    public int? UpdateBy { get; set; }

    public DateTime? UpdateDate { get; set; }

    public bool? IsActive { get; set; }
}
