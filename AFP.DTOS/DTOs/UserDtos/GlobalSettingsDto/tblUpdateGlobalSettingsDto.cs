using System.ComponentModel.DataAnnotations;

namespace AFP.DTOS.DTOs.UserDtos.GlobalSettingsDto
{
    public class AllowedDataTypeAttribute : ValidationAttribute
    {
        private readonly string[] _allowedValues;

        public AllowedDataTypeAttribute(params string[] allowedValues)
        {
            _allowedValues = allowedValues;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value is string strValue && _allowedValues.Contains(strValue.ToLower()))
                return ValidationResult.Success;

            return new ValidationResult($"Invalid DataType. Accepted values are: {string.Join(", ", _allowedValues)}.");
        }
    }

    public class tblUpdateGlobalSettingsDto
    {
        [Required]
        public required string Settingkey { get; set; }

        [Required]
        public required dynamic SettingValue { get; set; }

        [Required]
        [AllowedDataType("json", "boolean", "float", "integer", "string")]
        public required string DataType { get; set; }

        public long UpdatedBy { get; set; }
    }
}
