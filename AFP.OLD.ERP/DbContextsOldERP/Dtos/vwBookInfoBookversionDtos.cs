namespace AFP.OLD.ERP.Dtos
{
    public class vwBookInfoBookversionDtos
    {

        public string BookId { get; set; } = null!;

        public string BookName { get; set; } = null!;

        public int ClassId { get; set; }

        public int BookType { get; set; }

        public string BookAcCode { get; set; } = null!;

        public string Edition { get; set; } = null!;

        public decimal Price { get; set; }

        public decimal Bonus { get; set; }

        public decimal StockQuantity { get; set; }

        public int CreatedBy { get; set; }

        public int? RetStock { get; set; }

        public string BookGroup { get; set; } = null!;

        public string StatusD { get; set; } = null!;

        public decimal SpDiscount { get; set; }

        public string? TypeName { get; set; }

        public string ClassName { get; set; } = null!;

        public string? Gname { get; set; }

        public int? Gid { get; set; }

        public string? BName { get; set; }

        public string? BClass { get; set; }

        public string? BType { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime VersionCreate { get; set; }

        public int PricingOnQty { get; set; }

        public int SerialNo { get; set; }

        public string IsDeleted { get; set; } = null!;

        public int? BSession { get; set; }

        public string? CategoryName { get; set; }

        public int? CatSl { get; set; }

        public string? ExamEn { get; set; }

        public string? ExamBn { get; set; }

        public int? BookColor { get; set; }
    }
}
