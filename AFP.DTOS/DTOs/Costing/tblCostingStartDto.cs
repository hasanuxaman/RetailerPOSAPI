using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.DTOS.DTOs.Costing
{
    public class tblCostingStartDto
    {
        public string BookCode { get; set; }= string.Empty!;
        public long UpdatedBy { get; set; }
    }
}
