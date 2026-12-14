using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace AFP.DTOS.DTOs.UserDtos
{
    public class tblFileUploaderDto
    {
        public string? UploadPath { get; set; }
        public string? UploadFileName { get; set; }
        [Required]
        public List<IFormFile>? file { get; set; }
    }
}
