using System.Text.Json.Serialization;

namespace AFP.DTOS.DTOs.UserDtos.MenuDto
{
    public class tblNavigationItemDto
    {
        public long Id { get; set; }
        public string? Title { get; set; }
        public string? Type { get; set; }
        public string? Icon { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Url { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public long? ParentId { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? IsCreate { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? IsRead { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? IsUpdate { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? IsDelete { get; set; }

        public List<tblNavigationItemDto> Children { get; set; } = new List<tblNavigationItemDto>();
    }
}
