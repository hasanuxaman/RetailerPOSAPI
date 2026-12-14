namespace AFP.DTOS.DTOs.CommonDtos
{
    public class PaginationModel
    {
        public dynamic Data { get; set; }
        public long PageNumber { get; set; }
        public long PageSize { get; set; }
        public long TotalPages { get; set; }
        public long TotalRecords { get; set; }

        public PaginationModel(dynamic data, long pageNumber, long pageSize, long totalRecords)
        {
            Data = data;
            PageNumber = pageNumber;
            PageSize = pageSize;
            TotalRecords = totalRecords;
            TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);
        }
    }
}
