using AFP.DATA.DbContexts.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.DTOS.DTOs.Procurment
{
    public class PovendorTermsAndConditionsDto
    {


        public int ConditionId { get; set; }
        public int Poid { get; set; }
        public string? TermAndCondition { get; set; }
        //public int? CreateBy { get; set; }
        public int? UpdateBy { get; set; }
        //public DateTime? CreateDate { get; set; }
        //public DateTime? UpdateDate { get; set; }
        //public PurchaseOrderDto? PurchaseOrder { get; set; }

    }

}
