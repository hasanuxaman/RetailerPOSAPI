using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.DTOS.DTOs.Procurment
{
    public class QualityAssuranceDto
    { 
        public int QAId { get; set; }
        public int CSId { get; set; }
        public string? CSCode { get; set; }
        public int POId { get; set; }
        public string? POCode { get; set; }
        public int PRId { get; set; }
        public string? PRCode { get; set; }
        public string? RequsitionType { get; set; }
        public string? VendorName { get; set; }
        public string? ProductName { get; set; }
        public DateTime? RequsitionDate { get; set; }
        public DateTime? ExpectedDeliveryDate { get; set; }
        public string? BusinessUnitName { get; set; }
        public string? StoreName { get; set; }



        public string? QAStatus { get; set; }
        public int RFQId { get; set; }
        public string? RFQCode { get; set; }
        public string? Comment { get; set; }
        public int UpdateBy { get; set; }
        public bool IsActive { get; set; }
    }
}
