using AFP.DATA.DbContexts.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.DTOS.DTOs.Procurment
{
    public class PurchaseOrderDto
    {
        public int POId { get; set; }
        public string? POCode { get; set; }
        public string? VendorCode { get; set; }
        public int? CSId { get; set; }
        public int RequsitionId { get; set; }
        public string? RequsitionCode { get; set; }
        public int RFQId { get; set; }

        public string? RFQCode { get; set; }
        public string? CSCode { get; set; }
        public int? BusinessType { get; set; }
        public string? BusinessTypeName { get; set; }
        public int? BusinessUnitId { get; set; }
        public string? BusinessUnitName { get; set; }
        public string? VendorName { get; set; }
        public decimal UnitRate { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal AdditionalCost { get; set; }
        public decimal Discount { get; set; }
        public decimal Vat { get; set; }
        public decimal VatAmount { get; set; }
        public decimal NetPrice { get; set; }
        public int PaymentMode { get; set; }
        public DateTime? SupplierDeliveryDate { get; set; }
        public string? Note { get; set; }
        public DateTime? RequsitionDate { get; set; }
        public string? RequsitionType { get; set; }
        public string? StroeName { get; set; }

        public string? Prefix { get; set; }

        public string? DepartmentName { get; set; }
        public List<PovendorTermsAndConditionsDto>? TermsAndConditions { get; set; }
        public List<POfilesDto>? File { get; set; }
        public int UpdateBy { get; set; }
    }
    public class POFileDto
    {
       // public int CSId { get; set; }
        public int RequsitionId { get; set; }
        public List<IFormFile>? POFile { get; set; }

    }
}
