namespace AFP.DTOS.DTOs.UserDtos.MenuDto
{
    public class tblMenuShortcutDto
    {
        public long MenuShortcutId { get; set; }
        public long UserId { get; set; }
        public long MenuItemId { get; set; }
        public long? UpdatedBy { get; set; }
    }
}
