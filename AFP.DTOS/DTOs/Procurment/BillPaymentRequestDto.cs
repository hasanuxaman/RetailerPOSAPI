using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.DTOS.DTOs.Procurment
{
    public class BillPaymentRequestDto
    {
       
        public int PayReqId { get; set; }

  
        public string? VendorName { get; set; }


        public string? PaymentRequistCode { get; set; }

        public decimal ProposedAmount { get; set; }

        public string? BankName { get; set; }

      
        public string? Comments { get; set; }


      

        public int? UpdateBy { get; set; }

        

        public bool isStatus { get; set; } = false;

        public bool isActive { get; set; } = true;
    }
}
