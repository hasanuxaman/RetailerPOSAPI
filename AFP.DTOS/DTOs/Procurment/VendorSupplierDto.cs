using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.RnDDtos.BookMatterArchiveDto;
using AFP.DTOS.DTOs.UserDtos;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AFP.DTOS.DTOs.Procurment
{
    public class VendorSupplierDto
    {
        public int Id { get; set; }
        public bool IsVendor { get; set; }
        public bool IsSupplier { get; set; }
        public int BusinessUnit { get; set; }
        public string? BusinessName { get; set; }
        public string? VendorCode { get; set; }
        public int BusinessType { get; set; }
        public string? BusinessTypeName { get; set; }
        public int MarketPlace { get; set; }
        public string? Address { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? BankDetail { get; set; }
        public string? TaxInfo { get; set; }
        public string? VatInfo { get; set; }
        public string? ServiceLength { get; set; }
        public string? ContractOrAgreementNo { get; set; }
        public string? TradeLicence { get; set; }
        public int ProcurementFor { get; set; }

        //public List<IFormFile>? UploadContractFile { get; set; } = new List<IFormFile>();
        //public List<IFormFile>? UploadTradelicenceFile { get; set; } = new List<IFormFile>();
        public List<TblVendorSupItemMasterDto>? ItemMaster { get; set; } = new List<TblVendorSupItemMasterDto>();
        public List<TblVendSupplItemGroupDto>? Group { get; set; } = new List<TblVendSupplItemGroupDto>();
        public List<TblVendSupplItemCetagoryDto>? Category { get; set; } = new List<TblVendSupplItemCetagoryDto>();
        public List<TblVendSuppProductDto>? Product { get; set; } = new List<TblVendSuppProductDto>();
        public string? BusiOwnerName { get; set; }
        public string? BusiOwnerPhoneNumber { get; set; }
        public string? BusiOwnerEmail { get; set; }
        public List<ContactPersonDto>? ContactPersons { get; set; } = new List<ContactPersonDto>();
        public int CreateBy { get; set; }
        public int UpdateBy { get; set; }
        //public DateTime CreateDate { get; set; }
        //public DateTime UpdateDate { get; set; }
        public List<VendorSupplierFileDto>? VendorFile { get; set; } = new List<VendorSupplierFileDto>();
        //public string? Prefix { get; set; }
        //public string? BusinessUnitName { get; set; }
        //public string? DepartmentName { get; set; }


    }
    public class VendorSupplierDtoForPO
    {
        public int Id { get; set; }
       
        public int BusinessUnit { get; set; }
        public string? BusinessName { get; set; }
        public string? VendorCode { get; set; }
        //public string? VendorName { get; set; }
        public int BusinessType { get; set; }
        public string? BusinessTypeName { get; set; }
        public  decimal? TotalPrice { get; set; }
        public  decimal? AditionalCost { get; set; }
        public  decimal? UnitRate { get; set; }
        public  decimal? Discount { get; set; }
        public  decimal? VatAmount { get; set; }
        public  int? PaymentMode { get; set; }

        public int CreateBy { get; set; }
        public int UpdateBy { get; set; }
       


    }

}
