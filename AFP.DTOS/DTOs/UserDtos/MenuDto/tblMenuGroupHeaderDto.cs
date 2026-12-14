namespace AFP.DTOS.DTOs.UserDtos.MenuDto
{
    public class tblMenuGroupHeaderDto
    {
        public long Id { get; set; }
        public long? UpdatedBy { get; set; }
        public List<MenuGroupRow> MenuList { get; set; }
    }

    public class MenuGroupRow
    {
        public long ItemId { get; set; }
        public bool IsCreate { get; set; }
        public bool IsRead { get; set; }
        public bool IsUpdate { get; set; }
        public bool IsDelete { get; set; }
        public bool IsStatus { get; set; }
    }

}
