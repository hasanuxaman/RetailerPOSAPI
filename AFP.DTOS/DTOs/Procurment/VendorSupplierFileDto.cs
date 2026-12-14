using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

//public partial class VendorSupplierContra_TreadFileDto
//{
//    public int VendorSupllierFileId { get; set; }

//    public string? VendorSupplierCode { get; set; }
    

//    public string? ContractFilePath { get; set; }

//    public string? ContractFileName { get; set; }



//    public int CreateBy { get; set; }

//    public int UpdateBy { get; set; }

//    public DateTime CreateDate { get; set; }

//    public DateTime UpdateDate { get; set; }

//    public bool IsActive { get; set; }
//}
public partial class VendorSupplierFileDto
{
    public int VendorSupllierFileId { get; set; }

    public string? VendorSupplierCode { get; set; }

    public string? FilePath { get; set; }

    public string? FileName { get; set; }

    public int CreateBy { get; set; }

    public int UpdateBy { get; set; }

    public DateTime CreateDate { get; set; }

    public DateTime UpdateDate { get; set; }

    public bool IsActive { get; set; }
}
