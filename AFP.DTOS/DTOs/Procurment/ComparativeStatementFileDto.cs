using AFP.DATA.DbContexts.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.DTOS.DTOs.Procurment
{
    public class ComparativeStatementFileDto
    {
        public int IntId { get; set; } 
        public int IntComparativeStatementId { get; set; } 
        public string? FileName { get; set; } 
        public string? FilePath { get; set; }
        public int UpdateBy { get; set; }
        public bool? IsActive { get; set; }

        //public List<IFormFile>? CSFile { get; set; }
        //public string? ComparativeStatementDto { get; set; } 
    }

    public class CSFileDto
    {
        public int RequsitionId { get; set; }
        public List<IFormFile>? CSFile { get; set; }
     
    }
}
