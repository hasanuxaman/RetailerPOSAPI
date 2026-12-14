using System.ComponentModel.DataAnnotations;

namespace AFP.DTOS.DTOs.UserDtos.GlobalSettingsDto
{
    public class tblAddGlobalSettingsDto
    {
        [Required]
        public string SettingKey { get; set; }

        [Required]
        public string SettingValue { get; set; }

        [Required]
        public string DataType { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public long UpdatedBy { get; set; }
    }
}
