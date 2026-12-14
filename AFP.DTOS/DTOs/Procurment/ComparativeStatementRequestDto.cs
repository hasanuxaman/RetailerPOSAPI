using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.DTOS.DTOs.Procurment
{
    public class ComparativeStatementRequestDto
    {
        public int ReqeuisitionId { get; set; } 
        public string? CSCode { get; set; }
        public List<ComparativeStatementDto>? ComparativeStatement { get; set; }
        public int UpdateBy { get; set; }
    }
}
