namespace AFP.DTOS.DTOs.CommonDtos
{
    public class SoftDeleteModel
    {
        public long Id { get; set; }
        public long UpdatedBy { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
