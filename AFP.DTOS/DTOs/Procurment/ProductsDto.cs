using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.DTOS.DTOs.Procurment
{
    public class ProductsDto
    {

        public int ProductID { get; set; }
      
        public string? strProductName { get; set; }
        public string? strDescription { get; set; }
        public decimal? deciPrice { get; set; }
        public decimal? decStockQuantity { get; set; }
        public int? intItemCategoryId { get; set; }
        public int? intItemGroupId { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? strProductCode { get; set; }
        public int? intItemMasterId { get; set; }
        public int? intProcurmentForOrTypeId { get; set; }
        public int? intProductType { get; set; }
        public string? strTechnicalSpacification { get; set; }
        public DateTime? CreateDate { get; set; }
        public int? CreateBy { get; set; }
        public int? UpdateBy { get; set; }
        public DateTime? UpdateDate { get; set; }
        public bool? IsActive { get; set; }
    }

    public class ProductItemDto
    {
        public int Id { get; set; }
        public string? ItemName { get; set; }
        public string? ProductCode { get; set; }
        
        
        public int? Group { get; set; }
        public string? GroupName { get; set; }
        public int? Category { get; set; }
        public string? CategoryName { get; set; }
       
       
       
       
        public string? Description { get; set; }
        
      
        public string? Origin { get; set; }
        public string? Brand { get; set; }
        public string? Model { get; set; }
        public int? Uom { get; set; }

        public DateTime? CreateDate { get; set; }
        public int? CreateBy { get; set; }
        public int? UpdateBy { get; set; }
        public DateTime? UpdateDate { get; set; }
        public bool? IsActive { get; set; }
    
    }
    public class ProductItemDetailListDto
    {
        public int Id { get; set; }
        public string? ItemName { get; set; }
        public string? ProductCode { get; set; }
        public string? ItemMaster { get; set; }
        public string? Group { get; set; }
        public string? Category { get; set; }
        public string? RequisitionType { get; set; }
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
        //public DateTime? CreateDate { get; set; }
        //public int? CreateBy { get; set; }
        public int? UpdateBy { get; set; }
        //public DateTime? UpdateDate { get; set; }
        public bool? IsActive { get; set; }
    }
}
