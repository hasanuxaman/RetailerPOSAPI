using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.DTOS.DTOs.Costing
{
    public class tblBookGroupDto
    {
        public string GroupCode { get; set; }= string.Empty!;
        public bool IsGroupCostingOnly { get; set; }
        public List<tblBookGroupInfo> GroupBookCodes { get; set; } = new List<tblBookGroupInfo>();
        public long UpdatedBy { get; set; }
    }

    public class tblBookGroupInfo
    {
        public string BookCode { get; set; } = string.Empty!;
        public bool IsMainBookCode { get; set; }
    }
}
