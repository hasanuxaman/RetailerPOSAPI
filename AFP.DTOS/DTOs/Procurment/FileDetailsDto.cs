using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.DTOS.DTOs.Procurment
{
    public class FileDetailsDto
    {
        public string? FileCode { get; set; }
        public string? FileName { get; set; }
        public string? FilePath { get; set; }
        public long FileSize { get; set; } // Optional, if you want to return file size
        public DateTime UploadDate { get; set; }
    }
}
