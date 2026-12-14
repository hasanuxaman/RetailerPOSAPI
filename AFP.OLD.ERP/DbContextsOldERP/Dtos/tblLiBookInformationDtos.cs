using ALF_Fusion.DbContextsOldERP.ModelsOldERP;

namespace AFP.OLD.ERP.Dtos
{
    public class tblLiBookInformationDtos
    {
        public string BookId { get; set; } = null!;

        public string BookName { get; set; } = null!;

        public int ClassId { get; set; }

        public int CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public int? ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public int BookType { get; set; }

        public int SerialNo { get; set; }

        public string BookGroup { get; set; } = null!;

        public int? BSession { get; set; }

        public string? BName { get; set; }

        public string StatusD { get; set; } = null!;

        public int? BookColor { get; set; }

        public virtual LiClasses Class { get; set; } = null!;

        public virtual ICollection<LiBookVersionInfo> LiBookVersionInfo { get; set; } = new List<LiBookVersionInfo>();
    }
}
