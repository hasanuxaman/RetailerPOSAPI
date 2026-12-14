using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.DTOS.DTOs.Procurment
{
    public class GRNDto
    {
        public int Grnid { get; set; }

        public string? Grncode { get; set; }

        public int? CsId { get; set; }

        public string? Cscode { get; set; }

        public int? Poid { get; set; }

        public string? PoNumberOrPocode { get; set; }

        public int? Prid { get; set; }

        public string? PrnoOrPrcode { get; set; }

        public bool? Qastatus { get; set; }

        public decimal? ReceivedQuantity { get; set; }

        public decimal? ReceivedQuantityAmount { get; set; }

        public int? Rfqid { get; set; }

        public string? Rfqcode { get; set; }

        public int? UpdateBy { get; set; }

        public bool? IsActive { get; set; }
    }

    public class GRNToBillDto
    {
        public int Grnid { get; set; }

        public string? Grncode { get; set; }

        public int? CsId { get; set; }

        public string? Cscode { get; set; }

        public int? Poid { get; set; }

        public string? PoNumberOrPocode { get; set; }

        public int? Prid { get; set; }

        public string? PrnoOrPrcode { get; set; }

        public bool? Qastatus { get; set; }

        public decimal? ReceivedQuantity { get; set; }

        public decimal? ReceivedQuantityAmount { get; set; }

        public int? Rfqid { get; set; }

        public string? Rfqcode { get; set; }

        public int? UpdateBy { get; set; }

        public bool? IsActive { get; set; }
    }
}
