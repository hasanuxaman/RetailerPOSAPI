using System;
using System.Collections.Generic;
using AFP.OLD.ERP.DbContextsOldERP.ModelsOldERP;
using ALF_Fusion.DbContextsOldERP.ModelsOldERP;
using Microsoft.EntityFrameworkCore;

namespace ALF_Fusion.DbContextsOldERP;

public partial class ALFGRPOldERPDB : DbContext
{
    public ALFGRPOldERPDB()
    {
    }

    public ALFGRPOldERPDB(DbContextOptions<ALFGRPOldERPDB> options)
        : base(options)
    {
    }

    public virtual DbSet<LiBookG> LiBookG { get; set; }

    public virtual DbSet<LiBookInformation> LiBookInformation { get; set; }

    public virtual DbSet<LiBookType> LiBookType { get; set; }

    public virtual DbSet<LiBookVersionInfo> LiBookVersionInfo { get; set; }

    public virtual DbSet<LiCategory> LiCategory { get; set; }

    public virtual DbSet<LiClasses> LiClasses { get; set; }

    public virtual DbSet<LiReturnStock> LiReturnStock { get; set; }

    public virtual DbSet<LiStock> LiStock { get; set; }

    public virtual DbSet<VwBookInfoBookversion> VwBookInfoBookversion { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=192.168.1.67,1433;Initial Catalog=ALFDB_13;User Id=sa; password=123456;Connection Timeout=30; Encrypt=true;TrustServerCertificate=true;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<LiBookG>(entity =>
        {
            entity.HasKey(e => e.Gid);

            entity.ToTable("Li_Book_G");

            entity.Property(e => e.Gid)
                .ValueGeneratedNever()
                .HasColumnName("GID");
            entity.Property(e => e.GDetail)
                .IsUnicode(false)
                .HasColumnName("G_Detail");
            entity.Property(e => e.Gname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("GName");
        });

        modelBuilder.Entity<LiBookInformation>(entity =>
        {
            entity.HasKey(e => e.BookId);

            entity.ToTable("li_BookInformation");

            entity.HasIndex(e => e.BSession, "IX_li_BookInformation_B_Session");

            entity.HasIndex(e => e.BookColor, "IX_li_BookInformation_BookColor");

            entity.HasIndex(e => e.BookGroup, "IX_li_BookInformation_BookGroup");

            entity.HasIndex(e => e.BookName, "IX_li_BookInformation_BookName");

            entity.HasIndex(e => e.BookType, "IX_li_BookInformation_BookType");

            entity.HasIndex(e => e.ClassId, "IX_li_BookInformation_ClassID");

            entity.HasIndex(e => new { e.ClassId, e.BookType, e.BookGroup }, "IX_li_BookInformation_Class_Type_Group");

            entity.HasIndex(e => e.CreatedDate, "IX_li_BookInformation_CreatedDate");

            entity.HasIndex(e => e.ModifiedDate, "IX_li_BookInformation_ModifiedDate");

            entity.HasIndex(e => new { e.BookName, e.ClassId }, "IX_li_BookInformation_Name_Class");

            entity.HasIndex(e => e.StatusD, "IX_li_BookInformation_Status_D");

            entity.Property(e => e.BookId)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("BookID");
            entity.Property(e => e.BName)
                .HasColumnType("text")
                .HasColumnName("B_Name");
            entity.Property(e => e.BSession).HasColumnName("B_Session");
            entity.Property(e => e.BookGroup)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("R")
                .IsFixedLength();
            entity.Property(e => e.BookName)
                .HasMaxLength(256)
                .IsUnicode(false);
            entity.Property(e => e.ClassId).HasColumnName("ClassID");
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            entity.Property(e => e.SerialNo).ValueGeneratedOnAdd();
            entity.Property(e => e.StatusD)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("C")
                .IsFixedLength()
                .HasColumnName("Status_D");

            entity.HasOne(d => d.Class).WithMany(p => p.LiBookInformation)
                .HasForeignKey(d => d.ClassId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_li_BookInformation_li_Classes");
        });

        modelBuilder.Entity<LiBookType>(entity =>
        {
            entity.HasKey(e => e.BookTypeId);

            entity.ToTable("li_BookType");

            entity.Property(e => e.BookTypeId)
                .ValueGeneratedNever()
                .HasColumnName("BookTypeID");
            entity.Property(e => e.BType)
                .HasColumnType("text")
                .HasColumnName("B_Type");
            entity.Property(e => e.BookType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.BookTypeCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<LiBookVersionInfo>(entity =>
        {
            entity.HasKey(e => e.BookAcCode).HasName("PK_li_BookVersionInfo_1");

            entity.ToTable("li_BookVersionInfo");

            entity.Property(e => e.BookAcCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Bonus).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.BookId)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("BookID");
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Edition)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ExamBn)
                .HasColumnType("text")
                .HasColumnName("Exam_Bn");
            entity.Property(e => e.ExamEn)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Exam_En");
            entity.Property(e => e.Price).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Printdate).HasColumnType("datetime");
            entity.Property(e => e.SerialNo).ValueGeneratedOnAdd();
            entity.Property(e => e.SpDiscount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.StatusD)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("C")
                .IsFixedLength()
                .HasColumnName("Status_D");

            entity.HasOne(d => d.Book).WithMany(p => p.LiBookVersionInfo)
                .HasForeignKey(d => d.BookId)
                .HasConstraintName("FK_li_BookVersionInfo_li_BookInformation");
        });

        modelBuilder.Entity<LiCategory>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("li_Category");

            entity.Property(e => e.CatSl).HasColumnName("CatSL");
            entity.Property(e => e.CategoryName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Id)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("ID");
        });

        modelBuilder.Entity<LiClasses>(entity =>
        {
            entity.HasKey(e => e.ClassId);

            entity.ToTable("li_Classes");

            entity.Property(e => e.ClassId).HasColumnName("ClassID");
            entity.Property(e => e.BClass)
                .HasColumnType("text")
                .HasColumnName("B_Class");
            entity.Property(e => e.ClassDescription).IsUnicode(false);
            entity.Property(e => e.ClassName)
                .HasMaxLength(256)
                .IsUnicode(false);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.GroupId).HasColumnName("GroupID");
            entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<LiReturnStock>(entity =>
        {
            entity.HasKey(e => e.BookAcCode);

            entity.ToTable("li_ReturnStock");

            entity.Property(e => e.BookAcCode)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.BookAcCodeNavigation).WithOne(p => p.LiReturnStock)
                .HasForeignKey<LiReturnStock>(d => d.BookAcCode)
                .HasConstraintName("FK_li_ReturnStock_li_BookVersionInfo");
        });

        modelBuilder.Entity<LiStock>(entity =>
        {
            entity.HasKey(e => e.BookAcCode).HasName("PK_li_Stock_1");

            entity.ToTable("li_Stock");

            entity.Property(e => e.BookAcCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.StockQuantity).HasColumnType("decimal(18, 3)");

            entity.HasOne(d => d.BookAcCodeNavigation).WithOne(p => p.LiStock)
                .HasForeignKey<LiStock>(d => d.BookAcCode)
                .HasConstraintName("FK_li_Stock_li_BookVersionInfo");
        });

        modelBuilder.Entity<VwBookInfoBookversion>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_BookInfo_Bookversion");

            entity.Property(e => e.BClass)
                .HasColumnType("text")
                .HasColumnName("B_Class");
            entity.Property(e => e.BName)
                .HasColumnType("text")
                .HasColumnName("B_Name");
            entity.Property(e => e.BSession).HasColumnName("B_Session");
            entity.Property(e => e.BType)
                .HasColumnType("text")
                .HasColumnName("B_Type");
            entity.Property(e => e.Bonus).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.BookAcCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.BookGroup)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.BookId)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("BookID");
            entity.Property(e => e.BookName)
                .HasMaxLength(256)
                .IsUnicode(false);
            entity.Property(e => e.CatSl).HasColumnName("CatSL");
            entity.Property(e => e.CategoryName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ClassId).HasColumnName("ClassID");
            entity.Property(e => e.ClassName)
                .HasMaxLength(256)
                .IsUnicode(false);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.Edition)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ExamBn)
                .HasColumnType("text")
                .HasColumnName("Exam_Bn");
            entity.Property(e => e.ExamEn)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Exam_En");
            entity.Property(e => e.Gid).HasColumnName("GID");
            entity.Property(e => e.Gname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("GName");
            entity.Property(e => e.IsDeleted)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Price).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.SpDiscount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.StatusD)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("Status_D");
            entity.Property(e => e.StockQuantity).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.TypeName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.VersionCreate).HasColumnType("datetime");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
