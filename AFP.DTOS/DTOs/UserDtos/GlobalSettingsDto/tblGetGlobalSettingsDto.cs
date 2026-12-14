namespace AFP.DTOS.DTOs.UserDtos.GlobalSettingsDto
{
    public class tblGetGlobalSettingsDto
    {
        public int Id { get; set; }
        public string SettingKey { get; set; }
        public dynamic SettingValue { get; set; }
        public string DataType { get; set; }
        public string Description { get; set; }
    }
}
