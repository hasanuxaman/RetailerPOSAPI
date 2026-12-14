using System;
using System.Collections.Generic;
using AFP.DATA.DbContexts.Models;
using Microsoft.EntityFrameworkCore;

namespace AFP.DATA.DbContexts;

public partial class ALFGRPDB : DbContext
{
    public ALFGRPDB(DbContextOptions<ALFGRPDB> options)
        : base(options)
    {
    }

    public virtual DbSet<TblAdjustmentFlow> TblAdjustmentFlow { get; set; }

    public virtual DbSet<TblAdjustmentFlowHistory> TblAdjustmentFlowHistory { get; set; }

    public virtual DbSet<TblAdjustmentValue> TblAdjustmentValue { get; set; }

    public virtual DbSet<TblAgreementDetailsRow> TblAgreementDetailsRow { get; set; }

    public virtual DbSet<TblAgreementHeader> TblAgreementHeader { get; set; }

    public virtual DbSet<TblAgreementUserRow> TblAgreementUserRow { get; set; }

    public virtual DbSet<TblApiHit> TblApiHit { get; set; }

    public virtual DbSet<TblApprovedVendorSuppliers> TblApprovedVendorSuppliers { get; set; }

    public virtual DbSet<TblBankInfo> TblBankInfo { get; set; }

    public virtual DbSet<TblBankInfoLog> TblBankInfoLog { get; set; }

    public virtual DbSet<TblBasicInfo> TblBasicInfo { get; set; }

    public virtual DbSet<TblBillFlowInstance> TblBillFlowInstance { get; set; }

    public virtual DbSet<TblBillFlowInstanceHistory> TblBillFlowInstanceHistory { get; set; }

    public virtual DbSet<TblBillGenerationFlow> TblBillGenerationFlow { get; set; }

    public virtual DbSet<TblBillGenerationFlowHistory> TblBillGenerationFlowHistory { get; set; }

    public virtual DbSet<TblBillPaymentRequest> TblBillPaymentRequest { get; set; }

    public virtual DbSet<TblBillPaymentRequestApproved> TblBillPaymentRequestApproved { get; set; }

    public virtual DbSet<TblBonusCategory> TblBonusCategory { get; set; }

    public virtual DbSet<TblBonusCategoryLog> TblBonusCategoryLog { get; set; }

    public virtual DbSet<TblBookBindingType> TblBookBindingType { get; set; }

    public virtual DbSet<TblBookBindingTypeLog> TblBookBindingTypeLog { get; set; }

    public virtual DbSet<TblBookCategory> TblBookCategory { get; set; }

    public virtual DbSet<TblBookCategoryLog> TblBookCategoryLog { get; set; }

    public virtual DbSet<TblBookClass> TblBookClass { get; set; }

    public virtual DbSet<TblBookClassLog> TblBookClassLog { get; set; }

    public virtual DbSet<TblBookCover> TblBookCover { get; set; }

    public virtual DbSet<TblBookCoverLog> TblBookCoverLog { get; set; }

    public virtual DbSet<TblBookGroup> TblBookGroup { get; set; }

    public virtual DbSet<TblBookGroupCode> TblBookGroupCode { get; set; }

    public virtual DbSet<TblBookGroupLog> TblBookGroupLog { get; set; }

    public virtual DbSet<TblBookInfo> TblBookInfo { get; set; }

    public virtual DbSet<TblBookInfoBuffer> TblBookInfoBuffer { get; set; }

    public virtual DbSet<TblBookMeasurements> TblBookMeasurements { get; set; }

    public virtual DbSet<TblBookMode> TblBookMode { get; set; }

    public virtual DbSet<TblBookModeLog> TblBookModeLog { get; set; }

    public virtual DbSet<TblBookOption> TblBookOption { get; set; }

    public virtual DbSet<TblBookOptionLog> TblBookOptionLog { get; set; }

    public virtual DbSet<TblBookPageInfo> TblBookPageInfo { get; set; }

    public virtual DbSet<TblBookPlanHeader> TblBookPlanHeader { get; set; }

    public virtual DbSet<TblBookPlanHeaderLog> TblBookPlanHeaderLog { get; set; }

    public virtual DbSet<TblBookPlanRow> TblBookPlanRow { get; set; }

    public virtual DbSet<TblBookPlanRowLog> TblBookPlanRowLog { get; set; }

    public virtual DbSet<TblBookPlanRowSubTask> TblBookPlanRowSubTask { get; set; }

    public virtual DbSet<TblBookPlanRowSubTaskLog> TblBookPlanRowSubTaskLog { get; set; }

    public virtual DbSet<TblBookPlanSubTask> TblBookPlanSubTask { get; set; }

    public virtual DbSet<TblBookPlanSubTaskLog> TblBookPlanSubTaskLog { get; set; }

    public virtual DbSet<TblBookPlanTask> TblBookPlanTask { get; set; }

    public virtual DbSet<TblBookPlanTaskLog> TblBookPlanTaskLog { get; set; }

    public virtual DbSet<TblBookPlanUnit> TblBookPlanUnit { get; set; }

    public virtual DbSet<TblBookPlanUnitLog> TblBookPlanUnitLog { get; set; }

    public virtual DbSet<TblBookSettings> TblBookSettings { get; set; }

    public virtual DbSet<TblBookSettingsLog> TblBookSettingsLog { get; set; }

    public virtual DbSet<TblBookSize> TblBookSize { get; set; }

    public virtual DbSet<TblBookSizeLog> TblBookSizeLog { get; set; }

    public virtual DbSet<TblBookSource> TblBookSource { get; set; }

    public virtual DbSet<TblBookType> TblBookType { get; set; }

    public virtual DbSet<TblBookTypeLog> TblBookTypeLog { get; set; }

    public virtual DbSet<TblBusinessTypes> TblBusinessTypes { get; set; }

    public virtual DbSet<TblBusinessUnit> TblBusinessUnit { get; set; }

    public virtual DbSet<TblBusinessUnitLog> TblBusinessUnitLog { get; set; }

    public virtual DbSet<TblComparativeStatementFiles> TblComparativeStatementFiles { get; set; }

    public virtual DbSet<TblComparativeStatements> TblComparativeStatements { get; set; }

    public virtual DbSet<TblComparativeStatementsApproved> TblComparativeStatementsApproved { get; set; }

    public virtual DbSet<TblComparativeStatementsMasterInfo> TblComparativeStatementsMasterInfo { get; set; }

    public virtual DbSet<TblContactPerson> TblContactPerson { get; set; }

    public virtual DbSet<TblCostingAttribute> TblCostingAttribute { get; set; }

    public virtual DbSet<TblCostingBasicInfo> TblCostingBasicInfo { get; set; }

    public virtual DbSet<TblCostingForma> TblCostingForma { get; set; }

    public virtual DbSet<TblCostingInner> TblCostingInner { get; set; }

    public virtual DbSet<TblCostingPhaseTracking> TblCostingPhaseTracking { get; set; }

    public virtual DbSet<TblCostingPostani> TblCostingPostani { get; set; }

    public virtual DbSet<TblCountry> TblCountry { get; set; }

    public virtual DbSet<TblCsflowInstance> TblCsflowInstance { get; set; }

    public virtual DbSet<TblCsflowInstanceHistory> TblCsflowInstanceHistory { get; set; }

    public virtual DbSet<TblDepartment> TblDepartment { get; set; }

    public virtual DbSet<TblDepartmentLog> TblDepartmentLog { get; set; }

    public virtual DbSet<TblDesignation> TblDesignation { get; set; }

    public virtual DbSet<TblDesignationLog> TblDesignationLog { get; set; }

    public virtual DbSet<TblDeviceLock> TblDeviceLock { get; set; }

    public virtual DbSet<TblDivision> TblDivision { get; set; }

    public virtual DbSet<TblDivisionLog> TblDivisionLog { get; set; }

    public virtual DbSet<TblFinancialYear> TblFinancialYear { get; set; }

    public virtual DbSet<TblFinancialYearLog> TblFinancialYearLog { get; set; }

    public virtual DbSet<TblFlowHeader> TblFlowHeader { get; set; }

    public virtual DbSet<TblFlowInstance> TblFlowInstance { get; set; }

    public virtual DbSet<TblFlowInstanceHistory> TblFlowInstanceHistory { get; set; }

    public virtual DbSet<TblFlowStatus> TblFlowStatus { get; set; }

    public virtual DbSet<TblFlowStepsListRow> TblFlowStepsListRow { get; set; }

    public virtual DbSet<TblFlowStepsRowRelation> TblFlowStepsRowRelation { get; set; }

    public virtual DbSet<TblFlowUserStepsRow> TblFlowUserStepsRow { get; set; }

    public virtual DbSet<TblFunctions> TblFunctions { get; set; }

    public virtual DbSet<TblGlobalSettings> TblGlobalSettings { get; set; }

    public virtual DbSet<TblGoodsReciveNumber> TblGoodsReciveNumber { get; set; }

    public virtual DbSet<TblGoodsReciveNumberToBillApproved> TblGoodsReciveNumberToBillApproved { get; set; }

    public virtual DbSet<TblItemCategory> TblItemCategory { get; set; }

    public virtual DbSet<TblItemGroup> TblItemGroup { get; set; }

    public virtual DbSet<TblItemMaster> TblItemMaster { get; set; }

    public virtual DbSet<TblJobExecutionLog> TblJobExecutionLog { get; set; }

    public virtual DbSet<TblMarketplace> TblMarketplace { get; set; }

    public virtual DbSet<TblMatterArchive> TblMatterArchive { get; set; }

    public virtual DbSet<TblMatterArchiveLog> TblMatterArchiveLog { get; set; }

    public virtual DbSet<TblMenuGroupRow> TblMenuGroupRow { get; set; }

    public virtual DbSet<TblMenuGroupRowLog> TblMenuGroupRowLog { get; set; }

    public virtual DbSet<TblMenuShortcut> TblMenuShortcut { get; set; }

    public virtual DbSet<TblNatureOfEmployment> TblNatureOfEmployment { get; set; }

    public virtual DbSet<TblNatureOfEmploymentLog> TblNatureOfEmploymentLog { get; set; }

    public virtual DbSet<TblNavigationItem> TblNavigationItem { get; set; }

    public virtual DbSet<TblNavigationItemLog> TblNavigationItemLog { get; set; }

    public virtual DbSet<TblNotifications> TblNotifications { get; set; }

    public virtual DbSet<TblNotificationsGroups> TblNotificationsGroups { get; set; }

    public virtual DbSet<TblNotificationsUserGroup> TblNotificationsUserGroup { get; set; }

    public virtual DbSet<TblOpExMargin> TblOpExMargin { get; set; }

    public virtual DbSet<TblPaper> TblPaper { get; set; }

    public virtual DbSet<TblPaperGsm> TblPaperGsm { get; set; }

    public virtual DbSet<TblPaperLog> TblPaperLog { get; set; }

    public virtual DbSet<TblPaperSize> TblPaperSize { get; set; }

    public virtual DbSet<TblPaperSizeLog> TblPaperSizeLog { get; set; }

    public virtual DbSet<TblPart> TblPart { get; set; }

    public virtual DbSet<TblPartLog> TblPartLog { get; set; }

    public virtual DbSet<TblPastingFormaInfo> TblPastingFormaInfo { get; set; }

    public virtual DbSet<TblPastingInnerInfo> TblPastingInnerInfo { get; set; }

    public virtual DbSet<TblPastingOrder> TblPastingOrder { get; set; }

    public virtual DbSet<TblPastingPostaniInfo> TblPastingPostaniInfo { get; set; }

    public virtual DbSet<TblPauseReason> TblPauseReason { get; set; }

    public virtual DbSet<TblPauseReasonLog> TblPauseReasonLog { get; set; }

    public virtual DbSet<TblPaymentRequistFlowInstance> TblPaymentRequistFlowInstance { get; set; }

    public virtual DbSet<TblPaymentRequistFlowInstanceHistory> TblPaymentRequistFlowInstanceHistory { get; set; }

    public virtual DbSet<TblPofiles> TblPofiles { get; set; }

    public virtual DbSet<TblPosition> TblPosition { get; set; }

    public virtual DbSet<TblPositionLog> TblPositionLog { get; set; }

    public virtual DbSet<TblPovendorTermsAndConditions> TblPovendorTermsAndConditions { get; set; }

    public virtual DbSet<TblPreProductionCost> TblPreProductionCost { get; set; }

    public virtual DbSet<TblProcurementBillGenerate> TblProcurementBillGenerate { get; set; }

    public virtual DbSet<TblProcurementBillGenerateApproved> TblProcurementBillGenerateApproved { get; set; }

    public virtual DbSet<TblProcurementType> TblProcurementType { get; set; }

    public virtual DbSet<TblProduct> TblProduct { get; set; }

    public virtual DbSet<TblProductionCost> TblProductionCost { get; set; }

    public virtual DbSet<TblProductionCostDetails> TblProductionCostDetails { get; set; }

    public virtual DbSet<TblProducts> TblProducts { get; set; }

    public virtual DbSet<TblProject> TblProject { get; set; }

    public virtual DbSet<TblProjectLog> TblProjectLog { get; set; }

    public virtual DbSet<TblProjectSeries> TblProjectSeries { get; set; }

    public virtual DbSet<TblProjectSeriesLog> TblProjectSeriesLog { get; set; }

    public virtual DbSet<TblPublisher> TblPublisher { get; set; }

    public virtual DbSet<TblPublisherLog> TblPublisherLog { get; set; }

    public virtual DbSet<TblPurchaseOrder> TblPurchaseOrder { get; set; }

    public virtual DbSet<TblQualityAssurance> TblQualityAssurance { get; set; }

    public virtual DbSet<TblReportingTo> TblReportingTo { get; set; }

    public virtual DbSet<TblReportingToLog> TblReportingToLog { get; set; }

    public virtual DbSet<TblRequestForQuotation> TblRequestForQuotation { get; set; }

    public virtual DbSet<TblRequestForQuotationVendorList> TblRequestForQuotationVendorList { get; set; }

    public virtual DbSet<TblRequests> TblRequests { get; set; }

    public virtual DbSet<TblRequisition> TblRequisition { get; set; }

    public virtual DbSet<TblRequisitionApproved> TblRequisitionApproved { get; set; }

    public virtual DbSet<TblRequisitionFlowInstance> TblRequisitionFlowInstance { get; set; }

    public virtual DbSet<TblRequsitionFlowInstanceHistory> TblRequsitionFlowInstanceHistory { get; set; }

    public virtual DbSet<TblRnDsection> TblRnDsection { get; set; }

    public virtual DbSet<TblRnDsectionLog> TblRnDsectionLog { get; set; }

    public virtual DbSet<TblRoleHeader> TblRoleHeader { get; set; }

    public virtual DbSet<TblRoleHeaderLog> TblRoleHeaderLog { get; set; }

    public virtual DbSet<TblRoleRow> TblRoleRow { get; set; }

    public virtual DbSet<TblRoleRowLog> TblRoleRowLog { get; set; }

    public virtual DbSet<TblSection> TblSection { get; set; }

    public virtual DbSet<TblSectionLog> TblSectionLog { get; set; }

    public virtual DbSet<TblStoreGodownFlowInstance> TblStoreGodownFlowInstance { get; set; }

    public virtual DbSet<TblStoreGodownFlowInstanceHistory> TblStoreGodownFlowInstanceHistory { get; set; }

    public virtual DbSet<TblStoreOrGodown> TblStoreOrGodown { get; set; }

    public virtual DbSet<TblStoreOrGodownApproved> TblStoreOrGodownApproved { get; set; }

    public virtual DbSet<TblSubSection> TblSubSection { get; set; }

    public virtual DbSet<TblSubSectionLog> TblSubSectionLog { get; set; }

    public virtual DbSet<TblSubTaskProgressReport> TblSubTaskProgressReport { get; set; }

    public virtual DbSet<TblSubject> TblSubject { get; set; }

    public virtual DbSet<TblSubjectLog> TblSubjectLog { get; set; }

    public virtual DbSet<TblSystemRoleName> TblSystemRoleName { get; set; }

    public virtual DbSet<TblSystemUserRolePermission> TblSystemUserRolePermission { get; set; }

    public virtual DbSet<TblUnitOfMeasurement> TblUnitOfMeasurement { get; set; }

    public virtual DbSet<TblUserActivityLogs> TblUserActivityLogs { get; set; }

    public virtual DbSet<TblUserBankInfo> TblUserBankInfo { get; set; }

    public virtual DbSet<TblUserBankInfoLog> TblUserBankInfoLog { get; set; }

    public virtual DbSet<TblUserGroupHeader> TblUserGroupHeader { get; set; }

    public virtual DbSet<TblUserGroupHeaderLog> TblUserGroupHeaderLog { get; set; }

    public virtual DbSet<TblUserGroupRow> TblUserGroupRow { get; set; }

    public virtual DbSet<TblUserGroupRowLog> TblUserGroupRowLog { get; set; }

    public virtual DbSet<TblUserInfo> TblUserInfo { get; set; }

    public virtual DbSet<TblUserInfoLog> TblUserInfoLog { get; set; }

    public virtual DbSet<TblUserLogs> TblUserLogs { get; set; }

    public virtual DbSet<TblUserMenuPermission> TblUserMenuPermission { get; set; }

    public virtual DbSet<TblUserToken> TblUserToken { get; set; }

    public virtual DbSet<TblVendSuppProduct> TblVendSuppProduct { get; set; }

    public virtual DbSet<TblVendSupplItemCetagory> TblVendSupplItemCetagory { get; set; }

    public virtual DbSet<TblVendSupplItemGroup> TblVendSupplItemGroup { get; set; }

    public virtual DbSet<TblVendorFlowInstance> TblVendorFlowInstance { get; set; }

    public virtual DbSet<TblVendorFlowInstanceHistory> TblVendorFlowInstanceHistory { get; set; }

    public virtual DbSet<TblVendorSupItemMaster> TblVendorSupItemMaster { get; set; }

    public virtual DbSet<TblVendorSupplier> TblVendorSupplier { get; set; }

    public virtual DbSet<TblVendorSupplierFile> TblVendorSupplierFile { get; set; }

    public virtual DbSet<TblVolume> TblVolume { get; set; }

    public virtual DbSet<TblVolumeLog> TblVolumeLog { get; set; }

    public virtual DbSet<TblWorkOrderSubTask> TblWorkOrderSubTask { get; set; }

    public virtual DbSet<TblWorkOrderSubTaskLog> TblWorkOrderSubTaskLog { get; set; }

    public virtual DbSet<TblWriterBillGeneration> TblWriterBillGeneration { get; set; }

    public virtual DbSet<TblWriterBillGenerationLog> TblWriterBillGenerationLog { get; set; }

    public virtual DbSet<TblWriterPaymentFlow> TblWriterPaymentFlow { get; set; }

    public virtual DbSet<TblWriterPaymentFlowHistory> TblWriterPaymentFlowHistory { get; set; }

    public virtual DbSet<TblWriterTransaction> TblWriterTransaction { get; set; }

    public virtual DbSet<TblWriterTransactionLog> TblWriterTransactionLog { get; set; }

    public virtual DbSet<TblWriterTransactionSummary> TblWriterTransactionSummary { get; set; }

    public virtual DbSet<TblYear> TblYear { get; set; }

    public virtual DbSet<TblYearLog> TblYearLog { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TblAdjustmentFlow>(entity =>
        {
            entity.HasKey(e => e.IntAdjustmentFlowId);

            entity.ToTable("tblAdjustmentFlow", "rnd");

            entity.Property(e => e.IntAdjustmentFlowId).HasColumnName("intAdjustmentFlowId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntAdjustmentId).HasColumnName("intAdjustmentId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntCurrentStepId).HasColumnName("intCurrentStepId");
            entity.Property(e => e.IntFlowHeaderId).HasColumnName("intFlowHeaderId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.StrAdjustmentType)
                .HasMaxLength(50)
                .HasColumnName("strAdjustmentType");
            entity.Property(e => e.StrComment)
                .HasMaxLength(100)
                .HasColumnName("strComment");
            entity.Property(e => e.StrStatus)
                .HasMaxLength(50)
                .HasColumnName("strStatus");
        });

        modelBuilder.Entity<TblAdjustmentFlowHistory>(entity =>
        {
            entity.HasKey(e => e.IntAdjustmentFlowHistoryId);

            entity.ToTable("tblAdjustmentFlowHistory", "rnd");

            entity.Property(e => e.IntAdjustmentFlowHistoryId).HasColumnName("intAdjustmentFlowHistoryId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntAdjustmentFlowId).HasColumnName("intAdjustmentFlowId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntFlowStepId).HasColumnName("intFlowStepId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.StrAction)
                .HasMaxLength(50)
                .HasColumnName("strAction");
            entity.Property(e => e.StrActionType)
                .HasMaxLength(50)
                .HasColumnName("strActionType");
            entity.Property(e => e.StrComment)
                .HasMaxLength(100)
                .HasColumnName("strComment");
            entity.Property(e => e.StrNextAction)
                .HasMaxLength(50)
                .HasColumnName("strNextAction");
        });

        modelBuilder.Entity<TblAdjustmentValue>(entity =>
        {
            entity.HasKey(e => e.IntAdjustmentValueId);

            entity.ToTable("tblAdjustmentValue", "rnd");

            entity.Property(e => e.IntAdjustmentValueId).HasColumnName("intAdjustmentValueId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntAdjustmentFlowId).HasColumnName("intAdjustmentFlowId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.StrAdjustmentKey)
                .HasMaxLength(50)
                .HasColumnName("strAdjustmentKey");
            entity.Property(e => e.StrAdjustmentValue)
                .HasMaxLength(100)
                .HasColumnName("strAdjustmentValue");
        });

        modelBuilder.Entity<TblAgreementDetailsRow>(entity =>
        {
            entity.HasKey(e => e.IntAgreementDetailsRowId).HasName("PK__tblAgree__FD018964E210518A");

            entity.ToTable("tblAgreementDetailsRow", "rnd");

            entity.Property(e => e.IntAgreementDetailsRowId).HasColumnName("intAgreementDetailsRowId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntAgreementHeaderId).HasColumnName("intAgreementHeaderId");
            entity.Property(e => e.IntBookCategoryId).HasColumnName("intBookCategoryId");
            entity.Property(e => e.IntBookClassId).HasColumnName("intBookClassId");
            entity.Property(e => e.IntBookPlanSubTaskId).HasColumnName("intBookPlanSubTaskId");
            entity.Property(e => e.IntBookTypeId).HasColumnName("intBookTypeId");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntRnDsectionId).HasColumnName("intRnDSectionId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.IsStatus)
                .HasDefaultValue(true)
                .HasColumnName("isStatus");
            entity.Property(e => e.NumFlexibility)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numFlexibility");
            entity.Property(e => e.NumMaxAmount)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numMaxAmount");
            entity.Property(e => e.NumMinAmount)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numMinAmount");
            entity.Property(e => e.StrAgreementRuleId)
                .HasMaxLength(50)
                .HasColumnName("strAgreementRuleId");
        });

        modelBuilder.Entity<TblAgreementHeader>(entity =>
        {
            entity.HasKey(e => e.IntAgreementHeaderId);

            entity.ToTable("tblAgreementHeader", "rnd");

            entity.Property(e => e.IntAgreementHeaderId).HasColumnName("intAgreementHeaderId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.IsStatus)
                .HasDefaultValue(true)
                .HasColumnName("isStatus");
            entity.Property(e => e.StrAgreemenName)
                .HasMaxLength(255)
                .HasColumnName("strAgreemenName");
            entity.Property(e => e.StrAgreementDescription)
                .HasMaxLength(255)
                .HasColumnName("strAgreementDescription");
            entity.Property(e => e.StrAgreementId)
                .HasMaxLength(10)
                .HasColumnName("strAgreementId");
        });

        modelBuilder.Entity<TblAgreementUserRow>(entity =>
        {
            entity.HasKey(e => e.IntAgreementUserRowId);

            entity.ToTable("tblAgreementUserRow", "rnd");

            entity.Property(e => e.IntAgreementUserRowId).HasColumnName("intAgreementUserRowId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntAgreementHeaderId).HasColumnName("intAgreementHeaderId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IntUserId).HasColumnName("intUserId");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.IsStatus)
                .HasDefaultValue(true)
                .HasColumnName("isStatus");
        });

        modelBuilder.Entity<TblApiHit>(entity =>
        {
            entity.HasKey(e => e.IntApiHitId).HasName("PK__tblApiHi__1A8C85EFA1D4B5AD");

            entity.ToTable("tblApiHit");

            entity.Property(e => e.IntApiHitId).HasColumnName("intApiHitId");
            entity.Property(e => e.IntHitCount).HasColumnName("intHitCount");
            entity.Property(e => e.StrPath).HasColumnName("strPath");
        });

        modelBuilder.Entity<TblApprovedVendorSuppliers>(entity =>
        {
            entity.HasKey(e => e.IntId);

            entity.ToTable("TblApprovedVendorSuppliers", "pro");

            entity.Property(e => e.IntId).HasColumnName("intId");
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.IntBusinessType).HasColumnName("intBusinessType");
            entity.Property(e => e.IntBusinessUnit).HasColumnName("intBusinessUnit");
            entity.Property(e => e.IntMarketPlace).HasColumnName("intMarketPlace");
            entity.Property(e => e.IntProcurementFor).HasColumnName("intProcurementFor");
            entity.Property(e => e.IsActive).HasColumnName("isActive");
            entity.Property(e => e.IsStatus).HasColumnName("isStatus");
            entity.Property(e => e.StrAddress)
                .HasMaxLength(255)
                .HasColumnName("strAddress");
            entity.Property(e => e.StrBankDetail)
                .HasMaxLength(255)
                .HasColumnName("strBankDetail");
            entity.Property(e => e.StrBusiOwnerEmail)
                .HasMaxLength(255)
                .HasColumnName("strBusiOwnerEmail");
            entity.Property(e => e.StrBusiOwnerName)
                .HasMaxLength(255)
                .HasColumnName("strBusiOwnerName");
            entity.Property(e => e.StrBusiOwnerPhoneNumber)
                .HasMaxLength(50)
                .HasColumnName("strBusiOwnerPhoneNumber");
            entity.Property(e => e.StrBusinessName)
                .HasMaxLength(255)
                .HasColumnName("strBusinessName");
            entity.Property(e => e.StrContractOrAgreementNo)
                .HasMaxLength(255)
                .HasColumnName("strContractOrAgreementNo");
            entity.Property(e => e.StrEmail)
                .HasMaxLength(255)
                .HasColumnName("strEmail");
            entity.Property(e => e.StrPhoneNumber)
                .HasMaxLength(50)
                .HasColumnName("strPhoneNumber");
            entity.Property(e => e.StrServiceLength)
                .HasMaxLength(255)
                .HasColumnName("strServiceLength");
            entity.Property(e => e.StrTaxInfo)
                .HasMaxLength(255)
                .HasColumnName("strTaxInfo");
            entity.Property(e => e.StrTradeLicence)
                .HasMaxLength(255)
                .HasColumnName("strTradeLicence");
            entity.Property(e => e.StrVatInfo)
                .HasMaxLength(255)
                .HasColumnName("strVatInfo");
            entity.Property(e => e.StrVendorCode)
                .HasMaxLength(255)
                .HasColumnName("strVendorCode");
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<TblBankInfo>(entity =>
        {
            entity.HasKey(e => e.IntBankId);

            entity.ToTable("tblBankInfo");

            entity.Property(e => e.IntBankId).HasColumnName("intBankId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrBankCode)
                .HasMaxLength(50)
                .HasColumnName("strBankCode");
            entity.Property(e => e.StrBankContactNumber)
                .HasMaxLength(50)
                .HasColumnName("strBankContactNumber");
            entity.Property(e => e.StrBankEmail)
                .HasMaxLength(50)
                .HasColumnName("strBankEmail");
            entity.Property(e => e.StrBankFullName)
                .HasMaxLength(255)
                .HasColumnName("strBankFullName");
            entity.Property(e => e.StrBankHeadOfficeAddress)
                .HasMaxLength(255)
                .HasColumnName("strBankHeadOfficeAddress");
            entity.Property(e => e.StrBankRoutingNumber)
                .HasMaxLength(50)
                .HasColumnName("strBankRoutingNumber");
            entity.Property(e => e.StrBankSwiftcode)
                .HasMaxLength(50)
                .HasColumnName("strBankSWIFTCode");
        });

        modelBuilder.Entity<TblBankInfoLog>(entity =>
        {
            entity.HasKey(e => e.IntBankLogId);

            entity.ToTable("tblBankInfoLog");

            entity.Property(e => e.IntBankLogId).HasColumnName("intBankLogId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBankId).HasColumnName("intBankId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrBankCode)
                .HasMaxLength(50)
                .HasColumnName("strBankCode");
            entity.Property(e => e.StrBankContactNumber)
                .HasMaxLength(50)
                .HasColumnName("strBankContactNumber");
            entity.Property(e => e.StrBankEmail)
                .HasMaxLength(50)
                .HasColumnName("strBankEmail");
            entity.Property(e => e.StrBankFullName)
                .HasMaxLength(255)
                .HasColumnName("strBankFullName");
            entity.Property(e => e.StrBankHeadOfficeAddress)
                .HasMaxLength(255)
                .HasColumnName("strBankHeadOfficeAddress");
            entity.Property(e => e.StrBankRoutingNumber)
                .HasMaxLength(50)
                .HasColumnName("strBankRoutingNumber");
            entity.Property(e => e.StrBankSwiftcode)
                .HasMaxLength(50)
                .HasColumnName("strBankSWIFTCode");
        });

        modelBuilder.Entity<TblBasicInfo>(entity =>
        {
            entity.HasKey(e => e.IntBasicInfoId).HasName("PK__tblBasic__F10E74A4E7E49EA2");

            entity.ToTable("tblBasicInfo", "cst");

            entity.Property(e => e.IntBasicInfoId).HasColumnName("intBasicInfoId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntQuantity).HasColumnName("intQuantity");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.NumFormaBlackColor)
                .HasDefaultValue(0m)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numFormaBlackColor");
            entity.Property(e => e.NumFormaFourColor)
                .HasDefaultValue(0m)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numFormaFourColor");
            entity.Property(e => e.NumFormaOneColor)
                .HasDefaultValue(0m)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numFormaOneColor");
            entity.Property(e => e.NumFormaThreeColor)
                .HasDefaultValue(0m)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numFormaThreeColor");
            entity.Property(e => e.NumFormaTotalColor)
                .HasDefaultValue(0m)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numFormaTotalColor");
            entity.Property(e => e.NumFormaTwoColor)
                .HasDefaultValue(0m)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numFormaTwoColor");
            entity.Property(e => e.NumInnerBlackColor)
                .HasDefaultValue(0m)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numInnerBlackColor");
            entity.Property(e => e.NumInnerFourColor)
                .HasDefaultValue(0m)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numInnerFourColor");
            entity.Property(e => e.NumInnerOneColor)
                .HasDefaultValue(0m)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numInnerOneColor");
            entity.Property(e => e.NumInnerThreeColor)
                .HasDefaultValue(0m)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numInnerThreeColor");
            entity.Property(e => e.NumInnerTotalColor)
                .HasDefaultValue(0m)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numInnerTotalColor");
            entity.Property(e => e.NumInnerTwoColor)
                .HasDefaultValue(0m)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numInnerTwoColor");
            entity.Property(e => e.NumPostaniBlackColor)
                .HasDefaultValue(0m)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numPostaniBlackColor");
            entity.Property(e => e.NumPostaniFourColor)
                .HasDefaultValue(0m)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numPostaniFourColor");
            entity.Property(e => e.NumPostaniOneColor)
                .HasDefaultValue(0m)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numPostaniOneColor");
            entity.Property(e => e.NumPostaniThreeColor)
                .HasDefaultValue(0m)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numPostaniThreeColor");
            entity.Property(e => e.NumPostaniTotalColor)
                .HasDefaultValue(0m)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numPostaniTotalColor");
            entity.Property(e => e.NumPostaniTwoColor)
                .HasDefaultValue(0m)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numPostaniTwoColor");
            entity.Property(e => e.PaperWastage)
                .HasDefaultValue(0m)
                .HasColumnType("numeric(18, 6)");
            entity.Property(e => e.SalesReturn)
                .HasDefaultValue(0m)
                .HasColumnType("numeric(18, 6)");
            entity.Property(e => e.StrBookcode)
                .HasMaxLength(50)
                .HasColumnName("strBookcode");
            entity.Property(e => e.TotalForma)
                .HasDefaultValue(0m)
                .HasColumnType("numeric(18, 6)");
        });

        modelBuilder.Entity<TblBillFlowInstance>(entity =>
        {
            entity.HasKey(e => e.IntFlowInstanceId);

            entity.ToTable("TblBillFlowInstance", "pro");

            entity.Property(e => e.IntFlowInstanceId).HasColumnName("intFlowInstanceId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBillbufferId).HasColumnName("intBillbufferId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntCurrentStepId).HasColumnName("intCurrentStepId");
            entity.Property(e => e.IntFlowHeaderId).HasColumnName("intFlowHeaderId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.StrBillCode)
                .HasMaxLength(50)
                .HasColumnName("strBillCode");
            entity.Property(e => e.StrStatus).HasColumnName("strStatus");
        });

        modelBuilder.Entity<TblBillFlowInstanceHistory>(entity =>
        {
            entity.HasKey(e => e.IntFlowInstanceHistoryId);

            entity.ToTable("TblBillFlowInstanceHistory", "pro");

            entity.Property(e => e.IntFlowInstanceHistoryId).HasColumnName("intFlowInstanceHistoryId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntFlowInstanceId).HasColumnName("intFlowInstanceId");
            entity.Property(e => e.IntFlowStepId).HasColumnName("intFlowStepId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.StrAction).HasColumnName("strAction");
            entity.Property(e => e.StrActionType)
                .HasMaxLength(50)
                .HasColumnName("strActionType");
            entity.Property(e => e.StrBillCode)
                .HasMaxLength(50)
                .HasColumnName("strBillCode");
            entity.Property(e => e.StrComments).HasColumnName("strComments");
            entity.Property(e => e.StrNextAction).HasColumnName("strNextAction");
        });

        modelBuilder.Entity<TblBillGenerationFlow>(entity =>
        {
            entity.HasKey(e => e.IntBillGenerationFlowId);

            entity.ToTable("tblBillGenerationFlow", "rnd");

            entity.Property(e => e.IntBillGenerationFlowId).HasColumnName("intBillGenerationFlowId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntCurrentStepId).HasColumnName("intCurrentStepId");
            entity.Property(e => e.IntFlowHeaderId).HasColumnName("intFlowHeaderId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IntWorkOrderSubTaskId).HasColumnName("intWorkOrderSubTaskId");
            entity.Property(e => e.IntWriterUserId).HasColumnName("intWriterUserId");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsBillGenerate).HasColumnName("isBillGenerate");
            entity.Property(e => e.IsBillStart).HasColumnName("isBillStart");
            entity.Property(e => e.NumAcceptedWork)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numAcceptedWork");
            entity.Property(e => e.NumAdvisedAmount)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numAdvisedAmount");
            entity.Property(e => e.NumBillAmountMax)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numBillAmountMax");
            entity.Property(e => e.NumBillAmountMin)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numBillAmountMin");
            entity.Property(e => e.StrComment)
                .HasMaxLength(255)
                .HasColumnName("strComment");
            entity.Property(e => e.StrStatus)
                .HasMaxLength(50)
                .HasColumnName("strStatus");
            entity.Property(e => e.StrWorkOrderNo)
                .HasMaxLength(50)
                .HasColumnName("strWorkOrderNo");
        });

        modelBuilder.Entity<TblBillGenerationFlowHistory>(entity =>
        {
            entity.HasKey(e => e.IntBillGenerationFlowHistoryId);

            entity.ToTable("tblBillGenerationFlowHistory", "rnd");

            entity.Property(e => e.IntBillGenerationFlowHistoryId).HasColumnName("intBillGenerationFlowHistoryId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBillGenerationFlowId).HasColumnName("intBillGenerationFlowId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntFlowStepId).HasColumnName("intFlowStepId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.NumAdvisedAmount)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numAdvisedAmount");
            entity.Property(e => e.StrAction)
                .HasMaxLength(50)
                .HasColumnName("strAction");
            entity.Property(e => e.StrActionType)
                .HasMaxLength(50)
                .HasColumnName("strActionType");
            entity.Property(e => e.StrComment)
                .HasMaxLength(255)
                .HasColumnName("strComment");
            entity.Property(e => e.StrNextAction)
                .HasMaxLength(50)
                .HasColumnName("strNextAction");
        });

        modelBuilder.Entity<TblBillPaymentRequest>(entity =>
        {
            entity.HasKey(e => e.PayReqId).HasName("PK__BillPaym__BC1ACC3EBF72F054");

            entity.ToTable("TblBillPaymentRequest", "pro");

            entity.Property(e => e.BankName)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.BillCode)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Comments)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasColumnName("isActive");
            entity.Property(e => e.IsStatus).HasColumnName("isStatus");
            entity.Property(e => e.PaymentRequistCode)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.ProposedAmount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
            entity.Property(e => e.VendorName)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TblBillPaymentRequestApproved>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("TblBillPaymentRequestApproved", "pro");

            entity.Property(e => e.BankName)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.BillCode)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Comments)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasColumnName("isActive");
            entity.Property(e => e.IsStatus).HasColumnName("isStatus");
            entity.Property(e => e.PayReqId).ValueGeneratedOnAdd();
            entity.Property(e => e.PaymentRequistCode)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.ProposedAmount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
            entity.Property(e => e.VendorName)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TblBonusCategory>(entity =>
        {
            entity.HasKey(e => e.IntBonusCategoryId);

            entity.ToTable("tblBonusCategory", "rnd");

            entity.Property(e => e.IntBonusCategoryId).HasColumnName("intBonusCategoryId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrBonusCategoryName)
                .HasMaxLength(5)
                .HasColumnName("strBonusCategoryName");
        });

        modelBuilder.Entity<TblBonusCategoryLog>(entity =>
        {
            entity.HasKey(e => e.IntBonusCategoryLogId);

            entity.ToTable("tblBonusCategoryLog", "rnd");

            entity.Property(e => e.IntBonusCategoryLogId).HasColumnName("intBonusCategoryLogId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBonusCategoryId).HasColumnName("intBonusCategoryId");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrBonusCategoryName)
                .HasMaxLength(5)
                .HasColumnName("strBonusCategoryName");
        });

        modelBuilder.Entity<TblBookBindingType>(entity =>
        {
            entity.HasKey(e => e.IntBookBindingTypeId);

            entity.ToTable("tblBookBindingType", "rnd");

            entity.Property(e => e.IntBookBindingTypeId).HasColumnName("intBookBindingTypeId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrBookBindingTypeName)
                .HasMaxLength(100)
                .HasColumnName("strBookBindingTypeName");
        });

        modelBuilder.Entity<TblBookBindingTypeLog>(entity =>
        {
            entity.HasKey(e => e.IntBookBindingTypeLogId);

            entity.ToTable("tblBookBindingTypeLog", "rnd");

            entity.Property(e => e.IntBookBindingTypeLogId).HasColumnName("intBookBindingTypeLogId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBookBindingTypeId).HasColumnName("intBookBindingTypeId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrBookBindingTypeName)
                .HasMaxLength(100)
                .HasColumnName("strBookBindingTypeName");
        });

        modelBuilder.Entity<TblBookCategory>(entity =>
        {
            entity.HasKey(e => e.IntBookCategoryId);

            entity.ToTable("tblBookCategory", "rnd");

            entity.Property(e => e.IntBookCategoryId).HasColumnName("intBookCategoryId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrBookCategoryName)
                .HasMaxLength(50)
                .HasColumnName("strBookCategoryName");
        });

        modelBuilder.Entity<TblBookCategoryLog>(entity =>
        {
            entity.HasKey(e => e.IntBookCategoryLogId);

            entity.ToTable("tblBookCategoryLog", "rnd");

            entity.Property(e => e.IntBookCategoryLogId).HasColumnName("intBookCategoryLogId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBookCategoryId).HasColumnName("intBookCategoryId");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrBookCategoryName)
                .HasMaxLength(50)
                .HasColumnName("strBookCategoryName");
        });

        modelBuilder.Entity<TblBookClass>(entity =>
        {
            entity.HasKey(e => e.IntBookClassId);

            entity.ToTable("tblBookClass", "rnd");

            entity.Property(e => e.IntBookClassId).HasColumnName("intBookClassId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrBookClassName)
                .HasMaxLength(50)
                .HasColumnName("strBookClassName");
            entity.Property(e => e.TblBookClassSno).HasColumnName("tblBookClassSNo");
        });

        modelBuilder.Entity<TblBookClassLog>(entity =>
        {
            entity.HasKey(e => e.IntBookClassLogId);

            entity.ToTable("tblBookClassLog", "rnd");

            entity.Property(e => e.IntBookClassLogId).HasColumnName("intBookClassLogId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBookClassId).HasColumnName("intBookClassId");
            entity.Property(e => e.IntBookClassSno).HasColumnName("intBookClassSNo");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrBookClassName)
                .HasMaxLength(50)
                .HasColumnName("strBookClassName");
        });

        modelBuilder.Entity<TblBookCover>(entity =>
        {
            entity.HasKey(e => e.IntBookCoverId);

            entity.ToTable("tblBookCover", "rnd");

            entity.Property(e => e.IntBookCoverId).HasColumnName("intBookCoverId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUomconvertion).HasColumnName("intUOMConvertion");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrBookCoverName)
                .HasMaxLength(100)
                .HasColumnName("strBookCoverName");
            entity.Property(e => e.StrType)
                .HasMaxLength(50)
                .HasColumnName("strType");
        });

        modelBuilder.Entity<TblBookCoverLog>(entity =>
        {
            entity.HasKey(e => e.IntBookCoverLogId);

            entity.ToTable("tblBookCoverLog", "rnd");

            entity.Property(e => e.IntBookCoverLogId).HasColumnName("intBookCoverLogId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBookCoverId).HasColumnName("intBookCoverId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUomconvertion).HasColumnName("intUOMConvertion");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrBookCoverName)
                .HasMaxLength(100)
                .HasColumnName("strBookCoverName");
            entity.Property(e => e.StrType)
                .HasMaxLength(50)
                .HasColumnName("strType");
        });

        modelBuilder.Entity<TblBookGroup>(entity =>
        {
            entity.HasKey(e => e.IntBookGroupId);

            entity.ToTable("tblBookGroup", "rnd");

            entity.Property(e => e.IntBookGroupId).HasColumnName("intBookGroupId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrBookGroupName)
                .HasMaxLength(50)
                .HasColumnName("strBookGroupName");
        });

        modelBuilder.Entity<TblBookGroupCode>(entity =>
        {
            entity.HasKey(e => e.IntBookGroupCodeId);

            entity.ToTable("tblBookGroupCode", "cst");

            entity.Property(e => e.IntBookGroupCodeId).HasColumnName("intBookGroupCodeId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrBookCode)
                .HasMaxLength(50)
                .HasColumnName("strBookCode");
            entity.Property(e => e.StrBookGroupCode)
                .HasMaxLength(50)
                .HasColumnName("strBookGroupCode");
        });

        modelBuilder.Entity<TblBookGroupLog>(entity =>
        {
            entity.HasKey(e => e.IntBookGroupLogId);

            entity.ToTable("tblBookGroupLog", "rnd");

            entity.Property(e => e.IntBookGroupLogId).HasColumnName("intBookGroupLogId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBookGroupId).HasColumnName("intBookGroupId");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrBookGroupName)
                .HasMaxLength(50)
                .HasColumnName("strBookGroupName");
        });

        modelBuilder.Entity<TblBookInfo>(entity =>
        {
            entity.HasKey(e => e.IntBookId);

            entity.ToTable("tblBookInfo", "rnd");

            entity.Property(e => e.IntBookId).HasColumnName("intBookId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBonusCategoryId).HasColumnName("intBonusCategoryId");
            entity.Property(e => e.IntBookCategoryId).HasColumnName("intBookCategoryId");
            entity.Property(e => e.IntBookClassId).HasColumnName("intBookClassId");
            entity.Property(e => e.IntBookGroupId).HasColumnName("intBookGroupId");
            entity.Property(e => e.IntBookModeId).HasColumnName("intBookModeId");
            entity.Property(e => e.IntBookOptionId).HasColumnName("intBookOptionId");
            entity.Property(e => e.IntBookSourceId).HasColumnName("intBookSourceId");
            entity.Property(e => e.IntBookTypeId).HasColumnName("intBookTypeId");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCountryId).HasColumnName("intCountryId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntEditionVersion).HasColumnName("intEditionVersion");
            entity.Property(e => e.IntEditionYearId).HasColumnName("intEditionYearId");
            entity.Property(e => e.IntExamYearId).HasColumnName("intExamYearId");
            entity.Property(e => e.IntPaperId).HasColumnName("intPaperId");
            entity.Property(e => e.IntPartId).HasColumnName("intPartId");
            entity.Property(e => e.IntPrintColor).HasColumnName("intPrintColor");
            entity.Property(e => e.IntProjectSeriesId).HasColumnName("intProjectSeriesId");
            entity.Property(e => e.IntPublisherId).HasColumnName("intPublisherId");
            entity.Property(e => e.IntRnDsectionId).HasColumnName("intRnDSectionId");
            entity.Property(e => e.IntSubProjectId).HasColumnName("intSubProjectId");
            entity.Property(e => e.IntSubjectId).HasColumnName("intSubjectId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IntVolumeId).HasColumnName("intVolumeId");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.IsGroupBook)
                .HasDefaultValue(false)
                .HasColumnName("isGroupBook");
            entity.Property(e => e.IsInGroupBook)
                .HasDefaultValue(false)
                .HasColumnName("isInGroupBook");
            entity.Property(e => e.IsPasting)
                .HasDefaultValue(false)
                .HasColumnName("isPasting");
            entity.Property(e => e.IsProduction)
                .HasDefaultValue(false)
                .HasColumnName("isProduction");
            entity.Property(e => e.IsSingleCosting)
                .HasDefaultValue(true)
                .HasColumnName("isSingleCosting");
            entity.Property(e => e.IsStartCosting)
                .HasDefaultValue(false)
                .HasColumnName("isStartCosting");
            entity.Property(e => e.IsStatus)
                .HasDefaultValue(true)
                .HasColumnName("isStatus");
            entity.Property(e => e.StrBookCode)
                .HasMaxLength(50)
                .HasColumnName("strBookCode");
            entity.Property(e => e.StrBookNameBangla)
                .HasMaxLength(250)
                .HasColumnName("strBookNameBangla");
            entity.Property(e => e.StrBookNameEnglish)
                .HasMaxLength(250)
                .HasColumnName("strBookNameEnglish");
            entity.Property(e => e.StrMainBookCode)
                .HasMaxLength(50)
                .HasColumnName("strMainBookCode");
            entity.Property(e => e.StrOldBookCode)
                .HasMaxLength(50)
                .HasColumnName("strOldBookCode");
        });

        modelBuilder.Entity<TblBookInfoBuffer>(entity =>
        {
            entity.HasKey(e => e.IntBookBufferId).HasName("PK__tblBookI__B1BBB3A3984F4EE7");

            entity.ToTable("tblBookInfoBuffer", "rnd");

            entity.HasIndex(e => e.IntBookCategoryId, "IX_tblBookInfoBuffer_BookCategoryId");

            entity.HasIndex(e => e.StrBookCode, "IX_tblBookInfoBuffer_BookCode");

            entity.HasIndex(e => e.IntBusinessUnitId, "IX_tblBookInfoBuffer_BusinessUnitId");

            entity.HasIndex(e => e.StrMainBookCode, "IX_tblBookInfoBuffer_MainBookCode");

            entity.HasIndex(e => e.IntSubjectId, "IX_tblBookInfoBuffer_SubjectId");

            entity.Property(e => e.IntBookBufferId).HasColumnName("intBookBufferId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBonusCategoryId).HasColumnName("intBonusCategoryId");
            entity.Property(e => e.IntBookCategoryId).HasColumnName("intBookCategoryId");
            entity.Property(e => e.IntBookClassId).HasColumnName("intBookClassId");
            entity.Property(e => e.IntBookGroupId).HasColumnName("intBookGroupId");
            entity.Property(e => e.IntBookModeId).HasColumnName("intBookModeId");
            entity.Property(e => e.IntBookOptionId).HasColumnName("intBookOptionId");
            entity.Property(e => e.IntBookSourceId).HasColumnName("intBookSourceId");
            entity.Property(e => e.IntBookTypeId).HasColumnName("intBookTypeId");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCountryId).HasColumnName("intCountryId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntEditionVersion).HasColumnName("intEditionVersion");
            entity.Property(e => e.IntEditionYearId).HasColumnName("intEditionYearId");
            entity.Property(e => e.IntExamYearId).HasColumnName("intExamYearId");
            entity.Property(e => e.IntPaperId).HasColumnName("intPaperId");
            entity.Property(e => e.IntPartId).HasColumnName("intPartId");
            entity.Property(e => e.IntPrintColor).HasColumnName("intPrintColor");
            entity.Property(e => e.IntProjectSeriesId).HasColumnName("intProjectSeriesId");
            entity.Property(e => e.IntPublisherId).HasColumnName("intPublisherId");
            entity.Property(e => e.IntRnDsectionId).HasColumnName("intRnDSectionId");
            entity.Property(e => e.IntSubProjectId).HasColumnName("intSubProjectId");
            entity.Property(e => e.IntSubjectId).HasColumnName("intSubjectId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IntVolumeId).HasColumnName("intVolumeId");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.IsStatus)
                .HasDefaultValue(true)
                .HasColumnName("isStatus");
            entity.Property(e => e.StrBookCode)
                .HasMaxLength(50)
                .HasColumnName("strBookCode");
            entity.Property(e => e.StrBookNameBangla)
                .HasMaxLength(250)
                .HasColumnName("strBookNameBangla");
            entity.Property(e => e.StrBookNameEnglish)
                .HasMaxLength(250)
                .HasColumnName("strBookNameEnglish");
            entity.Property(e => e.StrMainBookCode)
                .HasMaxLength(50)
                .HasColumnName("strMainBookCode");
            entity.Property(e => e.StrOldBookCode)
                .HasMaxLength(50)
                .HasColumnName("strOldBookCode");
        });

        modelBuilder.Entity<TblBookMeasurements>(entity =>
        {
            entity.HasKey(e => e.IntBookMeasurementsId).HasName("PK__tblBookM__4ECC4C8788E1FA97");

            entity.ToTable("tblBookMeasurements", "cst");

            entity.Property(e => e.IntBookMeasurementsId).HasColumnName("intBookMeasurementsId");
            entity.Property(e => e.DteCreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBasicInfoId).HasColumnName("intBasicInfoId");
            entity.Property(e => e.IntCoverBindingTypeId).HasColumnName("intCoverBindingTypeId");
            entity.Property(e => e.IntCoverCategoryId).HasColumnName("intCoverCategoryId");
            entity.Property(e => e.IntCoverGsmid).HasColumnName("intCoverGSMId");
            entity.Property(e => e.IntCoverSettingsId).HasColumnName("intCoverSettingsId");
            entity.Property(e => e.IntCoverSizeId).HasColumnName("intCoverSizeId");
            entity.Property(e => e.IntCoverTypeId).HasColumnName("intCoverTypeId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntInnerCategoryId).HasColumnName("intInnerCategoryId");
            entity.Property(e => e.IntInnerGsmid).HasColumnName("intInnerGSMId");
            entity.Property(e => e.IntInnerSettingsId).HasColumnName("intInnerSettingsId");
            entity.Property(e => e.IntInnerSizeId).HasColumnName("intInnerSizeId");
            entity.Property(e => e.IntInnerTypeId).HasColumnName("intInnerTypeId");
            entity.Property(e => e.IntPaperCategoryId).HasColumnName("intPaperCategoryId");
            entity.Property(e => e.IntPaperGsmid).HasColumnName("intPaperGSMId");
            entity.Property(e => e.IntPaperSettingsId).HasColumnName("intPaperSettingsId");
            entity.Property(e => e.IntPaperSizeId).HasColumnName("intPaperSizeId");
            entity.Property(e => e.IntPaperTypeId).HasColumnName("intPaperTypeId");
            entity.Property(e => e.IntPostaniCategoryId).HasColumnName("intPostaniCategoryId");
            entity.Property(e => e.IntPostaniGsmid).HasColumnName("intPostaniGSMId");
            entity.Property(e => e.IntPostaniSettingsId).HasColumnName("intPostaniSettingsId");
            entity.Property(e => e.IntPostaniSizeId).HasColumnName("intPostaniSizeId");
            entity.Property(e => e.IntPostaniTypeId).HasColumnName("intPostaniTypeId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrBookCode)
                .HasMaxLength(250)
                .HasColumnName("strBookCode");
        });

        modelBuilder.Entity<TblBookMode>(entity =>
        {
            entity.HasKey(e => e.IntBookModeId);

            entity.ToTable("tblBookMode", "rnd");

            entity.Property(e => e.IntBookModeId).HasColumnName("intBookModeId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrBookModeName)
                .HasMaxLength(50)
                .HasColumnName("strBookModeName");
        });

        modelBuilder.Entity<TblBookModeLog>(entity =>
        {
            entity.HasKey(e => e.IntBookModeLogId);

            entity.ToTable("tblBookModeLog", "rnd");

            entity.Property(e => e.IntBookModeLogId).HasColumnName("intBookModeLogId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBookModeId).HasColumnName("intBookModeId");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrBookModeName)
                .HasMaxLength(50)
                .HasColumnName("strBookModeName");
        });

        modelBuilder.Entity<TblBookOption>(entity =>
        {
            entity.HasKey(e => e.IntBookOptionId).HasName("PK_tblEditionType");

            entity.ToTable("tblBookOption", "rnd");

            entity.Property(e => e.IntBookOptionId).HasColumnName("intBookOptionId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrEditionTypeName)
                .HasMaxLength(50)
                .HasColumnName("strEditionTypeName");
        });

        modelBuilder.Entity<TblBookOptionLog>(entity =>
        {
            entity.HasKey(e => e.IntBookOptionLogId).HasName("PK_tblEditionTypeLog");

            entity.ToTable("tblBookOptionLog", "rnd");

            entity.Property(e => e.IntBookOptionLogId).HasColumnName("intBookOptionLogId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBookOptionId).HasColumnName("intBookOptionId");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrEditionTypeName)
                .HasMaxLength(50)
                .HasColumnName("strEditionTypeName");
        });

        modelBuilder.Entity<TblBookPageInfo>(entity =>
        {
            entity.HasKey(e => e.IntBookPageInfoId);

            entity.ToTable("tblBookPageInfo", "rnd");

            entity.Property(e => e.IntBookPageInfoId).HasColumnName("intBookPageInfoId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.NumPageIndex)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("numPageIndex");
            entity.Property(e => e.NumPageInner1)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("numPageInner1");
            entity.Property(e => e.NumPageInner2)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("numPageInner2");
            entity.Property(e => e.NumPageLastPart)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("numPageLastPart");
            entity.Property(e => e.NumPageMainPart)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("numPageMainPart");
            entity.Property(e => e.NumPageSuggesttion)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("numPageSuggesttion");
            entity.Property(e => e.NumTotalPage)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("numTotalPage");
            entity.Property(e => e.StrBookCode)
                .HasMaxLength(50)
                .HasColumnName("strBookCode");
        });

        modelBuilder.Entity<TblBookPlanHeader>(entity =>
        {
            entity.HasKey(e => e.IntBookPlanHeaderId);

            entity.ToTable("tblBookPlanHeader", "rnd");

            entity.Property(e => e.IntBookPlanHeaderId).HasColumnName("intBookPlanHeaderId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBookSettingsId).HasColumnName("intBookSettingsId");
            entity.Property(e => e.IntBookSizeId).HasColumnName("intBookSizeId");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntPaperSizeId).HasColumnName("intPaperSizeId");
            entity.Property(e => e.IntPlannedPage).HasColumnName("intPlannedPage");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.IsPasting)
                .HasDefaultValue(false)
                .HasColumnName("isPasting");
            entity.Property(e => e.IsProduction)
                .HasDefaultValue(false)
                .HasColumnName("isProduction");
            entity.Property(e => e.NumPlannedForma)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numPlannedForma");
            entity.Property(e => e.StrBookCode)
                .HasMaxLength(50)
                .HasColumnName("strBookCode");
            entity.Property(e => e.StrComment)
                .HasMaxLength(250)
                .HasColumnName("strComment");
            entity.Property(e => e.StrCurrentStatus)
                .HasMaxLength(50)
                .HasColumnName("strCurrentStatus");
            entity.Property(e => e.StrPlanId)
                .HasMaxLength(50)
                .HasColumnName("strPlanId");
        });

        modelBuilder.Entity<TblBookPlanHeaderLog>(entity =>
        {
            entity.HasKey(e => e.IntBookPlanHeaderLogId);

            entity.ToTable("tblBookPlanHeaderLog", "rnd");

            entity.Property(e => e.IntBookPlanHeaderLogId).HasColumnName("intBookPlanHeaderLogId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBookPlanHeaderId).HasColumnName("intBookPlanHeaderId");
            entity.Property(e => e.IntBookSizeId).HasColumnName("intBookSizeId");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntPaperSizeId).HasColumnName("intPaperSizeId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.IsDone)
                .HasDefaultValue(false)
                .HasColumnName("isDone");
            entity.Property(e => e.IsPause)
                .HasDefaultValue(false)
                .HasColumnName("isPause");
            entity.Property(e => e.StrBookCode)
                .HasMaxLength(50)
                .HasColumnName("strBookCode");
            entity.Property(e => e.StrComment)
                .HasMaxLength(250)
                .HasColumnName("strComment");
            entity.Property(e => e.StrCurrentStatus)
                .HasMaxLength(50)
                .HasColumnName("strCurrentStatus");
            entity.Property(e => e.StrPlanId)
                .HasMaxLength(50)
                .HasColumnName("strPlanId");
            entity.Property(e => e.StrPlannedForma)
                .HasMaxLength(50)
                .HasColumnName("strPlannedForma");
            entity.Property(e => e.StrPlannedPage)
                .HasMaxLength(50)
                .HasColumnName("strPlannedPage");
        });

        modelBuilder.Entity<TblBookPlanRow>(entity =>
        {
            entity.HasKey(e => e.IntBookPlanRowId);

            entity.ToTable("tblBookPlanRow", "rnd");

            entity.Property(e => e.IntBookPlanRowId).HasColumnName("intBookPlanRowId");
            entity.Property(e => e.DteBookPlanEndTime)
                .HasColumnType("datetime")
                .HasColumnName("dteBookPlanEndTime");
            entity.Property(e => e.DteBookPlanStartTime)
                .HasColumnType("datetime")
                .HasColumnName("dteBookPlanStartTime");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBookPlanHeaderId).HasColumnName("intBookPlanHeaderId");
            entity.Property(e => e.IntBookPlanTaskId).HasColumnName("intBookPlanTaskId");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsAccept).HasColumnName("isAccept");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.IsDone).HasColumnName("isDone");
            entity.Property(e => e.IsPause).HasColumnName("isPause");
            entity.Property(e => e.IsStatus)
                .HasDefaultValue(true)
                .HasColumnName("isStatus");
            entity.Property(e => e.StrBookCode)
                .HasMaxLength(50)
                .HasColumnName("strBookCode");
            entity.Property(e => e.StrComment)
                .HasMaxLength(250)
                .HasColumnName("strComment");
            entity.Property(e => e.StrCurrentStatus)
                .HasMaxLength(50)
                .HasColumnName("strCurrentStatus");
        });

        modelBuilder.Entity<TblBookPlanRowLog>(entity =>
        {
            entity.HasKey(e => e.IntBookPlanRowLogId);

            entity.ToTable("tblBookPlanRowLog", "rnd");

            entity.Property(e => e.IntBookPlanRowLogId).HasColumnName("intBookPlanRowLogId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBookPlanHeaderId).HasColumnName("intBookPlanHeaderId");
            entity.Property(e => e.IntBookPlanRowId).HasColumnName("intBookPlanRowId");
            entity.Property(e => e.IntBookPlanTaskId).HasColumnName("intBookPlanTaskId");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsAccept).HasColumnName("isAccept");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.IsDone).HasColumnName("isDone");
            entity.Property(e => e.IsPause).HasColumnName("isPause");
            entity.Property(e => e.IsStatus)
                .HasDefaultValue(true)
                .HasColumnName("isStatus");
            entity.Property(e => e.StrActionType)
                .HasMaxLength(50)
                .HasColumnName("strActionType");
            entity.Property(e => e.StrBookCode)
                .HasMaxLength(50)
                .HasColumnName("strBookCode");
            entity.Property(e => e.StrCurrentStatus)
                .HasMaxLength(50)
                .HasColumnName("strCurrentStatus");
            entity.Property(e => e.StrPauseReason)
                .HasMaxLength(255)
                .HasColumnName("strPauseReason");
        });

        modelBuilder.Entity<TblBookPlanRowSubTask>(entity =>
        {
            entity.HasKey(e => e.IntBookPlanRowSubTaskId);

            entity.ToTable("tblBookPlanRowSubTask", "rnd");

            entity.Property(e => e.IntBookPlanRowSubTaskId).HasColumnName("intBookPlanRowSubTaskId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteSubTaskEndTime)
                .HasColumnType("datetime")
                .HasColumnName("dteSubTaskEndTime");
            entity.Property(e => e.DteSubTaskStartTime)
                .HasColumnType("datetime")
                .HasColumnName("dteSubTaskStartTime");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBookPlanHeaderId).HasColumnName("intBookPlanHeaderId");
            entity.Property(e => e.IntBookPlanRowId).HasColumnName("intBookPlanRowId");
            entity.Property(e => e.IntBookPlanSubTaskId).HasColumnName("intBookPlanSubTaskId");
            entity.Property(e => e.IntBookPlanTaskId).HasColumnName("intBookPlanTaskId");
            entity.Property(e => e.IntBookPlanUnitId).HasColumnName("intBookPlanUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsAccept)
                .HasDefaultValue(false)
                .HasColumnName("isAccept");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.IsDone)
                .HasDefaultValue(false)
                .HasColumnName("isDone");
            entity.Property(e => e.IsInprogress)
                .HasDefaultValue(false)
                .HasColumnName("isInprogress");
            entity.Property(e => e.IsPause)
                .HasDefaultValue(false)
                .HasColumnName("isPause");
            entity.Property(e => e.IsStatus)
                .HasDefaultValue(true)
                .HasColumnName("isStatus");
            entity.Property(e => e.NumAssignAmount)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numAssignAmount");
            entity.Property(e => e.NumReceivedAmount)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numReceivedAmount");
            entity.Property(e => e.StrBookCode)
                .HasMaxLength(50)
                .HasColumnName("strBookCode");
            entity.Property(e => e.StrComment)
                .HasMaxLength(250)
                .HasColumnName("strComment");
            entity.Property(e => e.StrCurrentStatus)
                .HasMaxLength(50)
                .HasColumnName("strCurrentStatus");
        });

        modelBuilder.Entity<TblBookPlanRowSubTaskLog>(entity =>
        {
            entity.HasKey(e => e.IntBookPlanRowSubTaskLogId);

            entity.ToTable("tblBookPlanRowSubTaskLog", "rnd");

            entity.Property(e => e.IntBookPlanRowSubTaskLogId).HasColumnName("intBookPlanRowSubTaskLogId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBookPlanHeaderId).HasColumnName("intBookPlanHeaderId");
            entity.Property(e => e.IntBookPlanRowId).HasColumnName("intBookPlanRowId");
            entity.Property(e => e.IntBookPlanRowSubTaskId).HasColumnName("intBookPlanRowSubTaskId");
            entity.Property(e => e.IntBookPlanSubTaskId).HasColumnName("intBookPlanSubTaskId");
            entity.Property(e => e.IntBookPlanTaskId).HasColumnName("intBookPlanTaskId");
            entity.Property(e => e.IntBookPlanUnitId).HasColumnName("intBookPlanUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsAccept)
                .HasDefaultValue(false)
                .HasColumnName("isAccept");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.IsDone)
                .HasDefaultValue(false)
                .HasColumnName("isDone");
            entity.Property(e => e.IsPause)
                .HasDefaultValue(false)
                .HasColumnName("isPause");
            entity.Property(e => e.IsStatus)
                .HasDefaultValue(true)
                .HasColumnName("isStatus");
            entity.Property(e => e.NumAssignAmount)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numAssignAmount");
            entity.Property(e => e.NumReceivedAmount)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numReceivedAmount");
            entity.Property(e => e.StrActionType)
                .HasMaxLength(50)
                .HasColumnName("strActionType");
            entity.Property(e => e.StrBookCode)
                .HasMaxLength(50)
                .HasColumnName("strBookCode");
            entity.Property(e => e.StrCurrentStatus)
                .HasMaxLength(50)
                .HasColumnName("strCurrentStatus");
            entity.Property(e => e.StrPauseReason)
                .HasMaxLength(255)
                .HasColumnName("strPauseReason");
        });

        modelBuilder.Entity<TblBookPlanSubTask>(entity =>
        {
            entity.HasKey(e => e.IntBookPlanSubTaskId);

            entity.ToTable("tblBookPlanSubTask", "rnd");

            entity.Property(e => e.IntBookPlanSubTaskId).HasColumnName("intBookPlanSubTaskId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBookPlanTaskId).HasColumnName("intBookPlanTaskId");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrBookPlanSubTaskName)
                .HasMaxLength(50)
                .HasColumnName("strBookPlanSubTaskName");
        });

        modelBuilder.Entity<TblBookPlanSubTaskLog>(entity =>
        {
            entity.HasKey(e => e.IntBookPlanSubTaskLogId);

            entity.ToTable("tblBookPlanSubTaskLog", "rnd");

            entity.Property(e => e.IntBookPlanSubTaskLogId).HasColumnName("intBookPlanSubTaskLogId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBookPlanSubTaskId).HasColumnName("intBookPlanSubTaskId");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrBookPlanSubTaskName)
                .HasMaxLength(50)
                .HasColumnName("strBookPlanSubTaskName");
        });

        modelBuilder.Entity<TblBookPlanTask>(entity =>
        {
            entity.HasKey(e => e.IntBookPlanTaskId);

            entity.ToTable("tblBookPlanTask", "rnd");

            entity.Property(e => e.IntBookPlanTaskId).HasColumnName("intBookPlanTaskId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrBookPlanTaskName)
                .HasMaxLength(50)
                .HasColumnName("strBookPlanTaskName");
        });

        modelBuilder.Entity<TblBookPlanTaskLog>(entity =>
        {
            entity.HasKey(e => e.IntBookPlanTaskLogId);

            entity.ToTable("tblBookPlanTaskLog", "rnd");

            entity.Property(e => e.IntBookPlanTaskLogId).HasColumnName("intBookPlanTaskLogId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBookPlanTaskId).HasColumnName("intBookPlanTaskId");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrBookPlanTaskName)
                .HasMaxLength(50)
                .HasColumnName("strBookPlanTaskName");
        });

        modelBuilder.Entity<TblBookPlanUnit>(entity =>
        {
            entity.HasKey(e => e.IntBookPlanUnitId);

            entity.ToTable("tblBookPlanUnit", "rnd");

            entity.Property(e => e.IntBookPlanUnitId).HasColumnName("intBookPlanUnitId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrBookPlanUnitName)
                .HasMaxLength(50)
                .HasColumnName("strBookPlanUnitName");
        });

        modelBuilder.Entity<TblBookPlanUnitLog>(entity =>
        {
            entity.HasKey(e => e.IntBookPlanUnitLogId);

            entity.ToTable("tblBookPlanUnitLog", "rnd");

            entity.Property(e => e.IntBookPlanUnitLogId).HasColumnName("intBookPlanUnitLogId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBookPlanUnitId).HasColumnName("intBookPlanUnitId");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrBookPlanUnitName)
                .HasMaxLength(50)
                .HasColumnName("strBookPlanUnitName");
        });

        modelBuilder.Entity<TblBookSettings>(entity =>
        {
            entity.HasKey(e => e.IntBookSettingsId);

            entity.ToTable("tblBookSettings", "rnd");

            entity.Property(e => e.IntBookSettingsId).HasColumnName("intBookSettingsId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrBookSettingsName)
                .HasMaxLength(50)
                .HasColumnName("strBookSettingsName");
        });

        modelBuilder.Entity<TblBookSettingsLog>(entity =>
        {
            entity.HasKey(e => e.IntBookSettingsLogId);

            entity.ToTable("tblBookSettingsLog", "rnd");

            entity.Property(e => e.IntBookSettingsLogId).HasColumnName("intBookSettingsLogId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBookSettingsId).HasColumnName("intBookSettingsId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrBookSettingsName)
                .HasMaxLength(50)
                .HasColumnName("strBookSettingsName");
        });

        modelBuilder.Entity<TblBookSize>(entity =>
        {
            entity.HasKey(e => e.IntBookSizeId);

            entity.ToTable("tblBookSize", "rnd");

            entity.Property(e => e.IntBookSizeId).HasColumnName("intBookSizeId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrBookSizeDimensions)
                .HasMaxLength(50)
                .HasColumnName("strBookSizeDimensions");
        });

        modelBuilder.Entity<TblBookSizeLog>(entity =>
        {
            entity.HasKey(e => e.IntBookSizeLogId);

            entity.ToTable("tblBookSizeLog", "rnd");

            entity.Property(e => e.IntBookSizeLogId).HasColumnName("intBookSizeLogId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBookSizeId).HasColumnName("intBookSizeId");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrBookSizeDimensions)
                .HasMaxLength(50)
                .HasColumnName("strBookSizeDimensions");
        });

        modelBuilder.Entity<TblBookSource>(entity =>
        {
            entity.HasKey(e => e.IntBookSourceId);

            entity.ToTable("tblBookSource", "rnd");

            entity.Property(e => e.IntBookSourceId).HasColumnName("intBookSourceId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrBookSourceType)
                .HasMaxLength(50)
                .HasColumnName("strBookSourceType");
        });

        modelBuilder.Entity<TblBookType>(entity =>
        {
            entity.HasKey(e => e.IntBookTypeId);

            entity.ToTable("tblBookType", "rnd");

            entity.Property(e => e.IntBookTypeId).HasColumnName("intBookTypeId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrBookTypeName)
                .HasMaxLength(50)
                .HasColumnName("strBookTypeName");
        });

        modelBuilder.Entity<TblBookTypeLog>(entity =>
        {
            entity.HasKey(e => e.IntBookTypeLogId);

            entity.ToTable("tblBookTypeLog", "rnd");

            entity.Property(e => e.IntBookTypeLogId).HasColumnName("intBookTypeLogId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBookTypeId).HasColumnName("intBookTypeId");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrBookTypeName)
                .HasMaxLength(50)
                .HasColumnName("strBookTypeName");
        });

        modelBuilder.Entity<TblBusinessTypes>(entity =>
        {
            entity.HasKey(e => e.BusinessTypeId).HasName("PK__Business__1D43DEA0E6EF7BD5");

            entity.ToTable("TblBusinessTypes", "pro");

            entity.Property(e => e.BusinessTypeId).HasColumnName("BusinessTypeID");
            entity.Property(e => e.BusinessTypeName)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<TblBusinessUnit>(entity =>
        {
            entity.HasKey(e => e.IntBusinessUnitId);

            entity.ToTable("tblBusinessUnit");

            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntSbutypeId).HasColumnName("intSBUTypeId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrCompanyName)
                .HasMaxLength(255)
                .HasColumnName("strCompanyName");
        });

        modelBuilder.Entity<TblBusinessUnitLog>(entity =>
        {
            entity.HasKey(e => e.IntBusinessUnitLogId);

            entity.ToTable("tblBusinessUnitLog");

            entity.Property(e => e.IntBusinessUnitLogId).HasColumnName("intBusinessUnitLogId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntSbutypeId).HasColumnName("intSBUTypeId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive).HasColumnName("isActive");
            entity.Property(e => e.StrCompanyName)
                .HasMaxLength(255)
                .HasColumnName("strCompanyName");
        });

        modelBuilder.Entity<TblComparativeStatementFiles>(entity =>
        {
            entity.HasKey(e => e.IntId).HasName("PK__Comparat__11B678D2B5AB0F27");

            entity.ToTable("TblComparativeStatementFiles", "pro");

            entity.Property(e => e.IntId).HasColumnName("intId");
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.FileName).HasMaxLength(255);
            entity.Property(e => e.FilePath)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.FileType).HasMaxLength(100);
            entity.Property(e => e.IntComparativeStatementId).HasColumnName("intComparativeStatementId");
            entity.Property(e => e.LastModified).HasColumnType("datetime");
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<TblComparativeStatements>(entity =>
        {
            entity.HasKey(e => e.IntCsid).HasName("PK__Comparat__BDAD1ACD81D7C4DB");

            entity.ToTable("TblComparativeStatements", "pro");

            entity.Property(e => e.IntCsid).HasColumnName("intCSId");
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.Cscode)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("CSCode");
            entity.Property(e => e.DecAdditionalCost)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("decAdditionalCost");
            entity.Property(e => e.DecDiscount)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("decDiscount");
            entity.Property(e => e.DecTotalPrice)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("decTotalPrice");
            entity.Property(e => e.DecUnitRate)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("decUnitRate");
            entity.Property(e => e.DecVatAmount)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("decVatAmount");
            entity.Property(e => e.DecVatPercent)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("decVatPercent");
            entity.Property(e => e.IntBusinessType).HasColumnName("intBusinessType");
            entity.Property(e => e.IntPaymentMode).HasColumnName("intPaymentMode");
            entity.Property(e => e.IntVatType).HasColumnName("intVatType");
            entity.Property(e => e.PurchaseRequsitionCode)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Rfqcode)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("RFQCode");
            entity.Property(e => e.Rfqid).HasColumnName("RFQId");
            entity.Property(e => e.StrVendorCode)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("strVendorCode");
            entity.Property(e => e.StrVendorName)
                .HasMaxLength(255)
                .HasColumnName("strVendorName");
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<TblComparativeStatementsApproved>(entity =>
        {
            entity.HasKey(e => e.IntCsid);

            entity.ToTable("TblComparativeStatementsApproved", "pro");

            entity.Property(e => e.IntCsid).HasColumnName("intCSId");
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.Cscode)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("CSCode");
            entity.Property(e => e.PurchaseRequsitionCode)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Rfqcode)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("RFQCode");
            entity.Property(e => e.Rfqid).HasColumnName("RFQId");
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<TblComparativeStatementsMasterInfo>(entity =>
        {
            entity.HasKey(e => e.IntCsid).HasName("PK__TblCompa__BDAD1ACDB0D7E3C0");

            entity.ToTable("TblComparativeStatementsMasterInfo", "pro");

            entity.Property(e => e.IntCsid).HasColumnName("intCSId");
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.Cscode)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("CSCode");
            entity.Property(e => e.PurchaseRequsitionCode)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Rfqcode)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("RFQCode");
            entity.Property(e => e.Rfqid).HasColumnName("RFQId");
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<TblContactPerson>(entity =>
        {
            entity.HasKey(e => e.IntContactPersonId).HasName("PK__TblConta__8999C7DFD3A609BD");

            entity.ToTable("TblContactPerson", "pro");

            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.IntCreateBy).HasColumnName("intCreateBy");
            entity.Property(e => e.IntUpdateBy).HasColumnName("intUpdateBy");
            entity.Property(e => e.StrDesignation).HasMaxLength(255);
            entity.Property(e => e.StrEmail).HasMaxLength(255);
            entity.Property(e => e.StrName).HasMaxLength(255);
            entity.Property(e => e.StrPhoneNumber).HasMaxLength(50);
            entity.Property(e => e.StrVendorSupplierCode)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<TblCostingAttribute>(entity =>
        {
            entity.HasKey(e => e.IntCostingAttributeId);

            entity.ToTable("tblCostingAttribute", "cst");

            entity.Property(e => e.IntCostingAttributeId).HasColumnName("intCostingAttributeId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.NumAttribute)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numAttribute");
            entity.Property(e => e.StrType)
                .HasMaxLength(50)
                .HasColumnName("strType");
        });

        modelBuilder.Entity<TblCostingBasicInfo>(entity =>
        {
            entity.HasKey(e => e.IntCostingBasicInfoId);

            entity.ToTable("tblCostingBasicInfo", "cst");

            entity.Property(e => e.IntCostingBasicInfoId)
                .ValueGeneratedNever()
                .HasColumnName("intCostingBasicInfoId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBookQuantity).HasColumnName("intBookQuantity");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntPaperWastage).HasColumnName("intPaperWastage");
            entity.Property(e => e.IntSalesReturn)
                .ValueGeneratedOnAdd()
                .HasColumnName("intSalesReturn");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.NumTotalForma)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numTotalForma");
        });

        modelBuilder.Entity<TblCostingForma>(entity =>
        {
            entity.HasKey(e => e.IntCostingFormaId);

            entity.ToTable("tblCostingForma", "cst");

            entity.Property(e => e.IntCostingFormaId).HasColumnName("intCostingFormaId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.NumBlackColor)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numBlackColor");
            entity.Property(e => e.NumFourColor)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numFourColor");
            entity.Property(e => e.NumOneColor)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numOneColor");
            entity.Property(e => e.NumThreeColor)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numThreeColor");
            entity.Property(e => e.NumTotalColor)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numTotalColor");
            entity.Property(e => e.NumTwoColor)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numTwoColor");
            entity.Property(e => e.StrBookCode)
                .HasMaxLength(50)
                .HasColumnName("strBookCode");
        });

        modelBuilder.Entity<TblCostingInner>(entity =>
        {
            entity.HasKey(e => e.IntCostingInnerId).HasName("PK__tblCosti__98F3B571C5BC37F4");

            entity.ToTable("tblCostingInner", "cst");

            entity.Property(e => e.IntCostingInnerId).HasColumnName("intCostingInnerId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.NumBlackColor)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numBlackColor");
            entity.Property(e => e.NumFourColor)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numFourColor");
            entity.Property(e => e.NumOneColor)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numOneColor");
            entity.Property(e => e.NumThreeColor)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numThreeColor");
            entity.Property(e => e.NumTotalColor)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numTotalColor");
            entity.Property(e => e.NumTwoColor)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numTwoColor");
            entity.Property(e => e.StrBookCode)
                .HasMaxLength(50)
                .HasColumnName("strBookCode");
        });

        modelBuilder.Entity<TblCostingPhaseTracking>(entity =>
        {
            entity.HasKey(e => e.IntPhaseTrackingId);

            entity.ToTable("tblCostingPhaseTracking", "cst");

            entity.Property(e => e.IntPhaseTrackingId).HasColumnName("intPhaseTrackingId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrBookCode)
                .HasMaxLength(50)
                .HasColumnName("strBookCode");
            entity.Property(e => e.StrCurrentTab)
                .HasMaxLength(50)
                .HasColumnName("strCurrentTab");
            entity.Property(e => e.StrNextTab)
                .HasMaxLength(50)
                .HasColumnName("strNextTab");
        });

        modelBuilder.Entity<TblCostingPostani>(entity =>
        {
            entity.HasKey(e => e.IntCostingPostaniId);

            entity.ToTable("tblCostingPostani", "cst");

            entity.Property(e => e.IntCostingPostaniId).HasColumnName("intCostingPostaniId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.NumBlackColor)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numBlackColor");
            entity.Property(e => e.NumFourColor)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numFourColor");
            entity.Property(e => e.NumOneColor)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numOneColor");
            entity.Property(e => e.NumThreeColor)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numThreeColor");
            entity.Property(e => e.NumTotalColor)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numTotalColor");
            entity.Property(e => e.NumTwoColor)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numTwoColor");
            entity.Property(e => e.StrBookCode)
                .HasMaxLength(50)
                .HasColumnName("strBookCode");
        });

        modelBuilder.Entity<TblCountry>(entity =>
        {
            entity.HasKey(e => e.IntCountryId);

            entity.ToTable("tblCountry", "rnd");

            entity.Property(e => e.IntCountryId).HasColumnName("intCountryId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrCountryCode)
                .HasMaxLength(50)
                .HasColumnName("strCountryCode");
            entity.Property(e => e.StrCountryName)
                .HasMaxLength(100)
                .HasColumnName("strCountryName");
        });

        modelBuilder.Entity<TblCsflowInstance>(entity =>
        {
            entity.HasKey(e => e.IntFlowInstanceId);

            entity.ToTable("TblCSFlowInstance", "pro");

            entity.Property(e => e.IntFlowInstanceId).HasColumnName("intFlowInstanceId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntCsbufferId).HasColumnName("intCSBufferId");
            entity.Property(e => e.IntCurrentStepId).HasColumnName("intCurrentStepId");
            entity.Property(e => e.IntFlowHeaderId).HasColumnName("intFlowHeaderId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.StrCscode)
                .HasMaxLength(50)
                .HasColumnName("strCSCode");
            entity.Property(e => e.StrStatus).HasColumnName("strStatus");
            entity.Property(e => e.VendorCode)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.VendorName)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TblCsflowInstanceHistory>(entity =>
        {
            entity.HasKey(e => e.IntFlowInstanceHistoryId);

            entity.ToTable("TblCSFlowInstanceHistory", "pro");

            entity.Property(e => e.IntFlowInstanceHistoryId).HasColumnName("intFlowInstanceHistoryId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntFlowInstanceId).HasColumnName("intFlowInstanceId");
            entity.Property(e => e.IntFlowStepId).HasColumnName("intFlowStepId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.StrAction).HasColumnName("strAction");
            entity.Property(e => e.StrActionType)
                .HasMaxLength(50)
                .HasColumnName("strActionType");
            entity.Property(e => e.StrComments).HasColumnName("strComments");
            entity.Property(e => e.StrCscode)
                .HasMaxLength(50)
                .HasColumnName("strCSCode");
            entity.Property(e => e.StrNextAction).HasColumnName("strNextAction");
            entity.Property(e => e.StrVendorCode)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("strVendorCode");
            entity.Property(e => e.StrVendorName)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("strVendorName");
            entity.Property(e => e.StrVendorRecomanded).HasColumnName("strVendorRecomanded");
        });

        modelBuilder.Entity<TblDepartment>(entity =>
        {
            entity.HasKey(e => e.IntDepartmentId);

            entity.ToTable("tblDepartment");

            entity.Property(e => e.IntDepartmentId).HasColumnName("intDepartmentId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrDepartmentName)
                .HasMaxLength(50)
                .HasColumnName("strDepartmentName");
        });

        modelBuilder.Entity<TblDepartmentLog>(entity =>
        {
            entity.HasKey(e => e.IntDepartmentLogId);

            entity.ToTable("tblDepartmentLog");

            entity.Property(e => e.IntDepartmentLogId).HasColumnName("intDepartmentLogId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntDepartmentId).HasColumnName("intDepartmentId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive).HasColumnName("isActive");
            entity.Property(e => e.StrDepartmentName)
                .HasMaxLength(50)
                .HasColumnName("strDepartmentName");
        });

        modelBuilder.Entity<TblDesignation>(entity =>
        {
            entity.HasKey(e => e.IntDesignationId);

            entity.ToTable("tblDesignation");

            entity.Property(e => e.IntDesignationId).HasColumnName("intDesignationId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrDesignationName)
                .HasMaxLength(50)
                .HasColumnName("strDesignationName");
        });

        modelBuilder.Entity<TblDesignationLog>(entity =>
        {
            entity.HasKey(e => e.IntDesignationLogId);

            entity.ToTable("tblDesignationLog");

            entity.Property(e => e.IntDesignationLogId).HasColumnName("intDesignationLogId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntDesignationId).HasColumnName("intDesignationId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive).HasColumnName("isActive");
            entity.Property(e => e.StrDesignationName)
                .HasMaxLength(50)
                .HasColumnName("strDesignationName");
        });

        modelBuilder.Entity<TblDeviceLock>(entity =>
        {
            entity.HasKey(e => e.IntDeviceLockId);

            entity.ToTable("tblDeviceLock");

            entity.Property(e => e.IntDeviceLockId).ValueGeneratedNever();
            entity.Property(e => e.DteLockTime)
                .HasColumnType("datetime")
                .HasColumnName("dteLockTime");
            entity.Property(e => e.DteUnlockTime)
                .HasColumnType("datetime")
                .HasColumnName("dteUnlockTime");
            entity.Property(e => e.StrDeviceId).HasMaxLength(100);
        });

        modelBuilder.Entity<TblDivision>(entity =>
        {
            entity.HasKey(e => e.IntDivisionId);

            entity.ToTable("tblDivision");

            entity.Property(e => e.IntDivisionId).HasColumnName("intDivisionId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrDivisionName)
                .HasMaxLength(50)
                .HasColumnName("strDivisionName");
        });

        modelBuilder.Entity<TblDivisionLog>(entity =>
        {
            entity.HasKey(e => e.DivisionLogId);

            entity.ToTable("tblDivisionLog");

            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntDivisionId).HasColumnName("intDivisionId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive).HasColumnName("isActive");
            entity.Property(e => e.StrDivisionName)
                .HasMaxLength(50)
                .HasColumnName("strDivisionName");
        });

        modelBuilder.Entity<TblFinancialYear>(entity =>
        {
            entity.HasKey(e => e.IntFinancialYearId);

            entity.ToTable("tblFinancialYear", "rnd");

            entity.Property(e => e.IntFinancialYearId).HasColumnName("intFinancialYearId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteFinancialYearFrom)
                .HasColumnType("datetime")
                .HasColumnName("dteFinancialYearFrom");
            entity.Property(e => e.DteFinancialYearTo)
                .HasColumnType("datetime")
                .HasColumnName("dteFinancialYearTo");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrFinancialYear)
                .HasMaxLength(50)
                .HasColumnName("strFinancialYear");
        });

        modelBuilder.Entity<TblFinancialYearLog>(entity =>
        {
            entity.HasKey(e => e.IntFinancialYearLogId);

            entity.ToTable("tblFinancialYearLog", "rnd");

            entity.Property(e => e.IntFinancialYearLogId).HasColumnName("intFinancialYearLogId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteFinancialYearFrom)
                .HasColumnType("datetime")
                .HasColumnName("dteFinancialYearFrom");
            entity.Property(e => e.DteFinancialYearTo)
                .HasColumnType("datetime")
                .HasColumnName("dteFinancialYearTo");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntFinancialYearId).HasColumnName("intFinancialYearId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrFinancialYear)
                .HasMaxLength(50)
                .HasColumnName("strFinancialYear");
        });

        modelBuilder.Entity<TblFlowHeader>(entity =>
        {
            entity.HasKey(e => e.IntFlowHeaderId);

            entity.ToTable("tblFlowHeader");

            entity.Property(e => e.IntFlowHeaderId).HasColumnName("intFlowHeaderId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.IsStatus)
                .HasDefaultValue(true)
                .HasColumnName("isStatus");
            entity.Property(e => e.StrFlowCode)
                .HasMaxLength(10)
                .HasColumnName("strFlowCode");
            entity.Property(e => e.StrFlowDescription)
                .HasMaxLength(255)
                .HasColumnName("strFlowDescription");
            entity.Property(e => e.StrFlowName)
                .HasMaxLength(50)
                .HasColumnName("strFlowName");
        });

        modelBuilder.Entity<TblFlowInstance>(entity =>
        {
            entity.HasKey(e => e.IntFlowInstanceId).HasName("PK__tblFlowI__047FFB0902DE721F");

            entity.ToTable("tblFlowInstance", "rnd");

            entity.Property(e => e.IntFlowInstanceId).HasColumnName("intFlowInstanceId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBookBufferId).HasColumnName("intBookBufferId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntCurrentStepId).HasColumnName("intCurrentStepId");
            entity.Property(e => e.IntFlowHeaderId).HasColumnName("intFlowHeaderId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsCancel).HasDefaultValue(false);
            entity.Property(e => e.IsComplete).HasDefaultValue(false);
            entity.Property(e => e.StrBookCode)
                .HasMaxLength(50)
                .HasColumnName("strBookCode");
            entity.Property(e => e.StrStatus).HasColumnName("strStatus");
        });

        modelBuilder.Entity<TblFlowInstanceHistory>(entity =>
        {
            entity.HasKey(e => e.IntFlowInstanceHistoryId).HasName("PK__tblFlowI__2B13EF6131354764");

            entity.ToTable("tblFlowInstanceHistory", "rnd");

            entity.Property(e => e.IntFlowInstanceHistoryId).HasColumnName("intFlowInstanceHistoryId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntFlowInstanceId).HasColumnName("intFlowInstanceId");
            entity.Property(e => e.IntFlowStepId).HasColumnName("intFlowStepId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsCancel).HasDefaultValue(false);
            entity.Property(e => e.StrAction).HasColumnName("strAction");
            entity.Property(e => e.StrActionType)
                .HasMaxLength(50)
                .HasColumnName("strActionType");
            entity.Property(e => e.StrBookCode)
                .HasMaxLength(50)
                .HasColumnName("strBookCode");
            entity.Property(e => e.StrComments).HasColumnName("strComments");
            entity.Property(e => e.StrNextAction).HasColumnName("strNextAction");
        });

        modelBuilder.Entity<TblFlowStatus>(entity =>
        {
            entity.HasKey(e => e.IntFlowStatusId).HasName("PK__tblFlowS__423C9DD711EFBBD4");

            entity.ToTable("tblFlowStatus");

            entity.Property(e => e.IntFlowStatusId).HasColumnName("intFlowStatusId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntFlowStepOrder).HasColumnName("intFlowStepOrder");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.IsStatus)
                .HasDefaultValue(true)
                .HasColumnName("isStatus");
            entity.Property(e => e.StrFlowStatusCode)
                .HasMaxLength(10)
                .HasColumnName("strFlowStatusCode");
            entity.Property(e => e.StrFlowStatusName)
                .HasMaxLength(50)
                .HasColumnName("strFlowStatusName");
        });

        modelBuilder.Entity<TblFlowStepsListRow>(entity =>
        {
            entity.HasKey(e => e.IntFlowStepsListRowId);

            entity.ToTable("tblFlowStepsListRow");

            entity.Property(e => e.IntFlowStepsListRowId).HasColumnName("intFlowStepsListRowId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntFlowHeaderId).HasColumnName("intFlowHeaderId");
            entity.Property(e => e.IntFlowStatusId).HasColumnName("intFlowStatusId");
            entity.Property(e => e.IntFlowStatusLevel).HasColumnName("intFlowStatusLevel");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.IsStatus)
                .HasDefaultValue(true)
                .HasColumnName("isStatus");
        });

        modelBuilder.Entity<TblFlowStepsRowRelation>(entity =>
        {
            entity.HasKey(e => e.IntFlowStepsRowRelationId).HasName("PK_tblFlowtblStepsRowRelation");

            entity.ToTable("tblFlowStepsRowRelation");

            entity.Property(e => e.IntFlowStepsRowRelationId).HasColumnName("intFlowStepsRowRelationId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntCurrentFlowStatuLevel).HasColumnName("intCurrentFlowStatuLevel");
            entity.Property(e => e.IntCurrentFlowStepsListRowId).HasColumnName("intCurrentFlowStepsListRowId");
            entity.Property(e => e.IntFlowHeaderId).HasColumnName("intFlowHeaderId");
            entity.Property(e => e.IntNextFlowStatuLevel).HasColumnName("intNextFlowStatuLevel");
            entity.Property(e => e.IntNextFlowStepsListRowId).HasColumnName("intNextFlowStepsListRowId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.IsStatus)
                .HasDefaultValue(true)
                .HasColumnName("isStatus");
        });

        modelBuilder.Entity<TblFlowUserStepsRow>(entity =>
        {
            entity.HasKey(e => e.IntFlowUserStepsRowId);

            entity.ToTable("tblFlowUserStepsRow");

            entity.Property(e => e.IntFlowUserStepsRowId).HasColumnName("intFlowUserStepsRowId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntAssignId).HasColumnName("intAssignId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntFlowHeaderId).HasColumnName("intFlowHeaderId");
            entity.Property(e => e.IntFlowStepsListRowId).HasColumnName("intFlowStepsListRowId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.IsApprove).HasDefaultValue(true);
            entity.Property(e => e.IsCancel).HasDefaultValue(false);
            entity.Property(e => e.IsReject).HasDefaultValue(true);
            entity.Property(e => e.IsStatus)
                .HasDefaultValue(true)
                .HasColumnName("isStatus");
            entity.Property(e => e.IsUpdate).HasColumnName("isUpdate");
            entity.Property(e => e.StrAssignType)
                .HasMaxLength(50)
                .HasColumnName("strAssignType");
        });

        modelBuilder.Entity<TblFunctions>(entity =>
        {
            entity.HasKey(e => e.IntFunctionId).HasName("PK_Functions");

            entity.ToTable("TblFunctions", "pro");

            entity.Property(e => e.IntFunctionId).HasColumnName("intFunctionID");
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.StrDescription)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("strDescription");
            entity.Property(e => e.StrFunctionName)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("strFunctionName");
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<TblGlobalSettings>(entity =>
        {
            entity.HasKey(e => e.IntId).HasName("PK__tblGloba__11B678D21423B69B");

            entity.ToTable("tblGlobalSettings");

            entity.HasIndex(e => e.StrSettingkey, "UQ__tblGloba__337DE361405E8E37").IsUnique();

            entity.Property(e => e.IntId).HasColumnName("intId");
            entity.Property(e => e.DteCreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive).HasColumnName("isActive");
            entity.Property(e => e.StrDataType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("strDataType");
            entity.Property(e => e.StrDescription).HasColumnName("strDescription");
            entity.Property(e => e.StrSettingValue).HasColumnName("strSettingValue");
            entity.Property(e => e.StrSettingkey)
                .HasMaxLength(255)
                .HasColumnName("strSettingkey");
        });

        modelBuilder.Entity<TblGoodsReciveNumber>(entity =>
        {
            entity.HasKey(e => e.IntGrnid).HasName("PK__TblGoods__12D2982CBE2EEA7D");

            entity.ToTable("TblGoodsReciveNumber", "pro");

            entity.Property(e => e.IntGrnid).HasColumnName("intGRNId");
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.Cscode)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("CSCode");
            entity.Property(e => e.Grncode)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("GRNCode");
            entity.Property(e => e.IntCreateBy).HasColumnName("intCreateBy");
            entity.Property(e => e.IntCsId).HasColumnName("intCsId");
            entity.Property(e => e.IntPoNumberOrPocode)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("intPoNumberOrPOCode");
            entity.Property(e => e.IntPrnoOrPrcode)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("intPRNoOrPRCode");
            entity.Property(e => e.IntQastatus).HasColumnName("intQAStatus");
            entity.Property(e => e.IntRfqid).HasColumnName("intRFQId");
            entity.Property(e => e.IntUpdateBy).HasColumnName("intUpdateBy");
            entity.Property(e => e.Poid).HasColumnName("POId");
            entity.Property(e => e.Prid).HasColumnName("PRId");
            entity.Property(e => e.Rfqcode)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("RFQCode");
            entity.Property(e => e.StrReceivedQuantity)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("strReceivedQuantity");
            entity.Property(e => e.StrReceivedQuantityAmount)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("strReceivedQuantityAmount");
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<TblGoodsReciveNumberToBillApproved>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("TblGoodsReciveNumberToBillApproved", "pro");

            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.Cscode)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("CSCode");
            entity.Property(e => e.Grncode)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("GRNCode");
            entity.Property(e => e.IntCreateBy).HasColumnName("intCreateBy");
            entity.Property(e => e.IntCsId).HasColumnName("intCsId");
            entity.Property(e => e.IntGrnid)
                .ValueGeneratedOnAdd()
                .HasColumnName("intGRNId");
            entity.Property(e => e.IntPoNumberOrPocode)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("intPoNumberOrPOCode");
            entity.Property(e => e.IntPrnoOrPrcode)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("intPRNoOrPRCode");
            entity.Property(e => e.IntQastatus).HasColumnName("intQAStatus");
            entity.Property(e => e.IntRfqid).HasColumnName("intRFQId");
            entity.Property(e => e.IntUpdateBy).HasColumnName("intUpdateBy");
            entity.Property(e => e.Poid).HasColumnName("POId");
            entity.Property(e => e.Prid).HasColumnName("PRId");
            entity.Property(e => e.Rfqcode)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("RFQCode");
            entity.Property(e => e.StrReceivedQuantity)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("strReceivedQuantity");
            entity.Property(e => e.StrReceivedQuantityAmount)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("strReceivedQuantityAmount");
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<TblItemCategory>(entity =>
        {
            entity.HasKey(e => e.ItemCategoryId).HasName("PK__TblItemC__C24A2905F2BD72D4");

            entity.ToTable("TblItemCategory", "pro");

            entity.Property(e => e.ItemCategoryId).HasColumnName("ItemCategoryID");
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.ItemCategoryName).HasMaxLength(255);
            entity.Property(e => e.UpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<TblItemGroup>(entity =>
        {
            entity.HasKey(e => e.ItemGroupId).HasName("PK__ItemGrou__CCB7CA9DFEA8C8E7");

            entity.ToTable("TblItemGroup", "pro");

            entity.Property(e => e.ItemGroupId).HasColumnName("ItemGroupID");
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.ItemGroupName).HasMaxLength(255);
            entity.Property(e => e.UpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<TblItemMaster>(entity =>
        {
            entity.HasKey(e => e.IntItemMasterId).HasName("PK__TblItemM__CB07710A4A338FC4");

            entity.ToTable("TblItemMaster", "pro");

            entity.Property(e => e.IntItemMasterId).HasColumnName("intItemMasterId");
            entity.Property(e => e.CreateBy).HasMaxLength(100);
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IntReqositionFor).HasColumnName("intReqositionFor");
            entity.Property(e => e.StrDescription)
                .HasMaxLength(500)
                .HasColumnName("strDescription");
            entity.Property(e => e.StrItemMasterCode)
                .HasMaxLength(100)
                .HasColumnName("strItemMasterCode");
            entity.Property(e => e.StrItemMasterName)
                .HasMaxLength(255)
                .HasColumnName("strItemMasterName");
            entity.Property(e => e.UpdateBy).HasMaxLength(100);
            entity.Property(e => e.UpdateDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<TblJobExecutionLog>(entity =>
        {
            entity.HasKey(e => e.IntLogId).HasName("PK__tblJobEx__A6C747943F4399C8");

            entity.ToTable("tblJobExecutionLog");

            entity.Property(e => e.IntLogId).HasColumnName("intLogId");
            entity.Property(e => e.DteExecutionTime)
                .HasColumnType("datetime")
                .HasColumnName("dteExecutionTime");
            entity.Property(e => e.StrErrorMessage).HasColumnName("strErrorMessage");
            entity.Property(e => e.StrJobName)
                .HasMaxLength(100)
                .HasColumnName("strJobName");
            entity.Property(e => e.StrStatus)
                .HasMaxLength(50)
                .HasColumnName("strStatus");
        });

        modelBuilder.Entity<TblMarketplace>(entity =>
        {
            entity.HasKey(e => e.MarketplaceId).HasName("PK__Marketpl__038670AD6D5EB882");

            entity.ToTable("TblMarketplace", "pro");

            entity.Property(e => e.MarketplaceId).HasColumnName("MarketplaceID");
            entity.Property(e => e.BuyerId)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("BuyerID");
            entity.Property(e => e.Category)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CreateBy).HasMaxLength(100);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.ItemDescription)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.MarketPalceName)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Price).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.SellerId)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("SellerID");
            entity.Property(e => e.UpdateBy).HasMaxLength(100);
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<TblMatterArchive>(entity =>
        {
            entity.HasKey(e => e.IntMatterArchiveId);

            entity.ToTable("tblMatterArchive", "rnd");

            entity.Property(e => e.IntMatterArchiveId).HasColumnName("intMatterArchiveId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrBookCode)
                .HasMaxLength(50)
                .HasColumnName("strBookCode");
            entity.Property(e => e.StrOriginalFileName)
                .HasMaxLength(255)
                .HasColumnName("strOriginalFileName");
            entity.Property(e => e.StrUploadedFilePath)
                .HasMaxLength(255)
                .HasColumnName("strUploadedFilePath");
        });

        modelBuilder.Entity<TblMatterArchiveLog>(entity =>
        {
            entity.HasKey(e => e.IntMatterArchiveLogId);

            entity.ToTable("tblMatterArchiveLog", "rnd");

            entity.Property(e => e.IntMatterArchiveLogId).HasColumnName("intMatterArchiveLogId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntMatterArchiveId).HasColumnName("intMatterArchiveId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrBookCode)
                .HasMaxLength(50)
                .HasColumnName("strBookCode");
            entity.Property(e => e.StrOriginalFileName)
                .HasMaxLength(255)
                .HasColumnName("strOriginalFileName");
            entity.Property(e => e.StrUploadedFilePath)
                .HasMaxLength(255)
                .HasColumnName("strUploadedFilePath");
        });

        modelBuilder.Entity<TblMenuGroupRow>(entity =>
        {
            entity.HasKey(e => e.InMenuGroupRowId);

            entity.ToTable("tblMenuGroupRow");

            entity.Property(e => e.InMenuGroupRowId).HasColumnName("inMenuGroupRowId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntNavigationItemId).HasColumnName("intNavigationItemId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IntUserGroupHeaderId).HasColumnName("intUserGroupHeaderId");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.IsCreate)
                .HasDefaultValue(false)
                .HasColumnName("isCreate");
            entity.Property(e => e.IsDelete)
                .HasDefaultValue(false)
                .HasColumnName("isDelete");
            entity.Property(e => e.IsRead)
                .HasDefaultValue(false)
                .HasColumnName("isRead");
            entity.Property(e => e.IsStatus)
                .HasDefaultValue(true)
                .HasColumnName("isStatus");
            entity.Property(e => e.IsUpdate)
                .HasDefaultValue(false)
                .HasColumnName("isUpdate");
        });

        modelBuilder.Entity<TblMenuGroupRowLog>(entity =>
        {
            entity.HasKey(e => e.InMenuGroupRowLogId);

            entity.ToTable("tblMenuGroupRowLog");

            entity.Property(e => e.InMenuGroupRowLogId).HasColumnName("inMenuGroupRowLogId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.InMenuGroupRowId).HasColumnName("inMenuGroupRowId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntNavigationItemId).HasColumnName("intNavigationItemId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IntUserGroupHeaderId).HasColumnName("intUserGroupHeaderId");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.IsCreate)
                .HasDefaultValue(false)
                .HasColumnName("isCreate");
            entity.Property(e => e.IsDelete)
                .HasDefaultValue(false)
                .HasColumnName("isDelete");
            entity.Property(e => e.IsRead)
                .HasDefaultValue(false)
                .HasColumnName("isRead");
            entity.Property(e => e.IsStatus)
                .HasDefaultValue(true)
                .HasColumnName("isStatus");
            entity.Property(e => e.IsUpdate)
                .HasDefaultValue(false)
                .HasColumnName("isUpdate");
        });

        modelBuilder.Entity<TblMenuShortcut>(entity =>
        {
            entity.HasKey(e => e.IntMenuShortcutId);

            entity.ToTable("tblMenuShortcut");

            entity.Property(e => e.IntMenuShortcutId).HasColumnName("intMenuShortcutId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntMenuItemId).HasColumnName("intMenuItemId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IntUserId).HasColumnName("intUserId");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
        });

        modelBuilder.Entity<TblNatureOfEmployment>(entity =>
        {
            entity.HasKey(e => e.IntNatureOfEmploymentId);

            entity.ToTable("tblNatureOfEmployment");

            entity.Property(e => e.IntNatureOfEmploymentId).HasColumnName("intNatureOfEmploymentId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrNatureOfEmploymentName)
                .HasMaxLength(50)
                .HasColumnName("strNatureOfEmploymentName");
        });

        modelBuilder.Entity<TblNatureOfEmploymentLog>(entity =>
        {
            entity.HasKey(e => e.IntNatureOfEmploymentLogId);

            entity.ToTable("tblNatureOfEmploymentLog");

            entity.Property(e => e.IntNatureOfEmploymentLogId).HasColumnName("intNatureOfEmploymentLogId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntNatureOfEmploymentId).HasColumnName("intNatureOfEmploymentId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrNatureOfEmploymentName)
                .HasMaxLength(50)
                .HasColumnName("strNatureOfEmploymentName");
        });

        modelBuilder.Entity<TblNavigationItem>(entity =>
        {
            entity.HasKey(e => e.IntItemId).HasName("PK_tblUserMenu");

            entity.ToTable("tblNavigationItem");

            entity.Property(e => e.IntItemId).HasColumnName("intItemId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntLabelSl).HasColumnName("intLabelSL");
            entity.Property(e => e.IntParentId).HasColumnName("intParentId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrBaseUrl).HasColumnName("strBaseUrl");
            entity.Property(e => e.StrIcon)
                .HasMaxLength(50)
                .HasColumnName("strIcon");
            entity.Property(e => e.StrTitle).HasColumnName("strTitle");
            entity.Property(e => e.StrType)
                .HasMaxLength(20)
                .HasColumnName("strType");
            entity.Property(e => e.StrUrl).HasColumnName("strUrl");
        });

        modelBuilder.Entity<TblNavigationItemLog>(entity =>
        {
            entity.HasKey(e => e.IntNavigationLogId).HasName("PK_tblUserMenuLog");

            entity.ToTable("tblNavigationItemLog");

            entity.Property(e => e.IntNavigationLogId).HasColumnName("intNavigationLogId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntItemId).HasColumnName("intItemId");
            entity.Property(e => e.IntLabelSl).HasColumnName("intLabelSL");
            entity.Property(e => e.IntParentId).HasColumnName("intParentId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrBaseUrl).HasColumnName("strBaseUrl");
            entity.Property(e => e.StrIcon)
                .HasMaxLength(50)
                .HasColumnName("strIcon");
            entity.Property(e => e.StrTitle).HasColumnName("strTitle");
            entity.Property(e => e.StrType)
                .HasMaxLength(20)
                .HasColumnName("strType");
            entity.Property(e => e.StrUrl).HasColumnName("strUrl");
        });

        modelBuilder.Entity<TblNotifications>(entity =>
        {
            entity.HasKey(e => e.IntNotificationId);

            entity.ToTable("tblNotifications");

            entity.Property(e => e.IntNotificationId).HasColumnName("intNotificationId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteReadAt)
                .HasColumnType("datetime")
                .HasColumnName("dteReadAt");
            entity.Property(e => e.DteSentAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteSentAt");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntSentToGroupId).HasColumnName("intSentToGroupId");
            entity.Property(e => e.IntSentToUserId).HasColumnName("intSentToUserId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrMessage).HasColumnName("strMessage");
        });

        modelBuilder.Entity<TblNotificationsGroups>(entity =>
        {
            entity.HasKey(e => e.IntNotificationsGroupId);

            entity.ToTable("tblNotificationsGroups");

            entity.Property(e => e.IntNotificationsGroupId).HasColumnName("intNotificationsGroupId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrDescription).HasColumnName("strDescription");
            entity.Property(e => e.StrGroupName)
                .HasMaxLength(255)
                .HasColumnName("strGroupName");
        });

        modelBuilder.Entity<TblNotificationsUserGroup>(entity =>
        {
            entity.HasKey(e => e.IntNotificationsUserGroupId);

            entity.ToTable("tblNotificationsUserGroup");

            entity.Property(e => e.IntNotificationsUserGroupId).HasColumnName("intNotificationsUserGroupId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntGroupId).HasColumnName("intGroupId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IntUserId).HasColumnName("intUserId");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
        });

        modelBuilder.Entity<TblOpExMargin>(entity =>
        {
            entity.HasKey(e => e.IntOpExMarginId).HasName("PK__tblOpExM__5FB395658CD0D711");

            entity.ToTable("tblOpExMargin", "cst");

            entity.Property(e => e.IntOpExMarginId).HasColumnName("intOpExMarginId");
            entity.Property(e => e.DteCreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBasicInfoId).HasColumnName("intBasicInfoId");
            entity.Property(e => e.IntBookMeasurementsId).HasColumnName("intBookMeasurementsId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntPreProductionCostId).HasColumnName("intPreProductionCostID");
            entity.Property(e => e.IntProductionCostId).HasColumnName("intProductionCostId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.NumCashBackCommissionFactor)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numCashBackCommissionFactor");
            entity.Property(e => e.NumCashBackCommissionTotal)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numCashBackCommissionTotal");
            entity.Property(e => e.NumFinalSellingPrice)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numFinalSellingPrice");
            entity.Property(e => e.NumIdevelopmentProgramCostFactor)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numIDevelopmentProgramCostFactor");
            entity.Property(e => e.NumIdevelopmentProgramCostTotal)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numIDevelopmentProgramCostTotal");
            entity.Property(e => e.NumMarketingDepartmentOverheadFactor)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numMarketingDepartmentOverheadFactor");
            entity.Property(e => e.NumMarketingDepartmentOverheadTotal)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numMarketingDepartmentOverheadTotal");
            entity.Property(e => e.NumOpExAdExpFactor)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numOpExAdExpFactor");
            entity.Property(e => e.NumOpExAdExpTotal)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numOpExAdExpTotal");
            entity.Property(e => e.NumOpExSubTotal)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numOpExSubTotal");
            entity.Property(e => e.NumPriceWithoutConsideringReturn)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numPriceWithoutConsideringReturn");
            entity.Property(e => e.NumProductionCostPerUnit)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numProductionCostPerUnit");
            entity.Property(e => e.NumProfitMarginFactor)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numProfitMarginFactor");
            entity.Property(e => e.NumProfitMarginTotal)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numProfitMarginTotal");
            entity.Property(e => e.NumQuantityAfterProductionLoss)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numQuantityAfterProductionLoss");
            entity.Property(e => e.NumReturnAdjustmentCostFactor)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numReturnAdjustmentCostFactor");
            entity.Property(e => e.NumReturnAdjustmentCostTotal)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numReturnAdjustmentCostTotal");
            entity.Property(e => e.NumSalesCommissionFactor)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numSalesCommissionFactor");
            entity.Property(e => e.NumSalesCommissionTotal)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numSalesCommissionTotal");
            entity.Property(e => e.NumTotalCost)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numTotalCost");
            entity.Property(e => e.StrBookCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("strBookCode");
        });

        modelBuilder.Entity<TblPaper>(entity =>
        {
            entity.HasKey(e => e.IntPaperId);

            entity.ToTable("tblPaper", "rnd");

            entity.Property(e => e.IntPaperId).HasColumnName("intPaperId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrPaperCode)
                .HasMaxLength(10)
                .HasColumnName("strPaperCode");
            entity.Property(e => e.StrPaperName)
                .HasMaxLength(50)
                .HasColumnName("strPaperName");
        });

        modelBuilder.Entity<TblPaperGsm>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tblPaperGSM", "cst");

            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntGsmValue).HasColumnName("intGsmValue");
            entity.Property(e => e.IntPaperGsmId)
                .ValueGeneratedOnAdd()
                .HasColumnName("intPaperGsmId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrType)
                .HasMaxLength(50)
                .HasColumnName("strType");
        });

        modelBuilder.Entity<TblPaperLog>(entity =>
        {
            entity.HasKey(e => e.IntPaperLogId);

            entity.ToTable("tblPaperLog", "rnd");

            entity.Property(e => e.IntPaperLogId).HasColumnName("intPaperLogId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntPaperId).HasColumnName("intPaperId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrPaperCode)
                .HasMaxLength(10)
                .HasColumnName("strPaperCode");
            entity.Property(e => e.StrPaperName)
                .HasMaxLength(50)
                .HasColumnName("strPaperName");
        });

        modelBuilder.Entity<TblPaperSize>(entity =>
        {
            entity.HasKey(e => e.IntPaperSizeId);

            entity.ToTable("tblPaperSize", "rnd");

            entity.Property(e => e.IntPaperSizeId).HasColumnName("intPaperSizeId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrPaperSizeDimensions)
                .HasMaxLength(50)
                .HasColumnName("strPaperSizeDimensions");
        });

        modelBuilder.Entity<TblPaperSizeLog>(entity =>
        {
            entity.HasKey(e => e.IntPaperSizeLogId);

            entity.ToTable("tblPaperSizeLog", "rnd");

            entity.Property(e => e.IntPaperSizeLogId).HasColumnName("intPaperSizeLogId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntPaperSizeId).HasColumnName("intPaperSizeId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrPaperSizeDimensions)
                .HasMaxLength(50)
                .HasColumnName("strPaperSizeDimensions");
        });

        modelBuilder.Entity<TblPart>(entity =>
        {
            entity.HasKey(e => e.IntPartId);

            entity.ToTable("tblPart", "rnd");

            entity.Property(e => e.IntPartId).HasColumnName("intPartId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrPartCode)
                .HasMaxLength(10)
                .HasColumnName("strPartCode");
            entity.Property(e => e.StrPartName)
                .HasMaxLength(50)
                .HasColumnName("strPartName");
        });

        modelBuilder.Entity<TblPartLog>(entity =>
        {
            entity.HasKey(e => e.IntPartLogId);

            entity.ToTable("tblPartLog", "rnd");

            entity.Property(e => e.IntPartLogId).HasColumnName("intPartLogId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntPartId).HasColumnName("intPartId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrPartCode)
                .HasMaxLength(10)
                .HasColumnName("strPartCode");
            entity.Property(e => e.StrPartName)
                .HasMaxLength(50)
                .HasColumnName("strPartName");
        });

        modelBuilder.Entity<TblPastingFormaInfo>(entity =>
        {
            entity.HasKey(e => e.IntPastingFormaInfoId);

            entity.ToTable("tblPastingFormaInfo", "rnd");

            entity.Property(e => e.IntPastingFormaInfoId).HasColumnName("intPastingFormaInfoId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.NumBlackColor)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numBlackColor");
            entity.Property(e => e.NumFourColor)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numFourColor");
            entity.Property(e => e.NumOneColor)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numOneColor");
            entity.Property(e => e.NumThreeColor)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numThreeColor");
            entity.Property(e => e.NumTotalColor)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numTotalColor");
            entity.Property(e => e.NumTwoColor)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numTwoColor");
            entity.Property(e => e.StrBookCode)
                .HasMaxLength(50)
                .HasColumnName("strBookCode");
        });

        modelBuilder.Entity<TblPastingInnerInfo>(entity =>
        {
            entity.HasKey(e => e.IntPastingInnerInfoId);

            entity.ToTable("tblPastingInnerInfo", "rnd");

            entity.Property(e => e.IntPastingInnerInfoId).HasColumnName("intPastingInnerInfoId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.NumBlackColor)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numBlackColor");
            entity.Property(e => e.NumFourColor)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numFourColor");
            entity.Property(e => e.NumOneColor)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numOneColor");
            entity.Property(e => e.NumThreeColor)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numThreeColor");
            entity.Property(e => e.NumTotalColor)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numTotalColor");
            entity.Property(e => e.NumTwoColor)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numTwoColor");
            entity.Property(e => e.StrBookCode)
                .HasMaxLength(50)
                .HasColumnName("strBookCode");
        });

        modelBuilder.Entity<TblPastingOrder>(entity =>
        {
            entity.HasKey(e => e.IntPastingOrderId).HasName("PK__tblPasti__1DEAD89325892A7A");

            entity.ToTable("tblPastingOrder", "rnd");

            entity.Property(e => e.IntPastingOrderId).HasColumnName("intPastingOrderId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBookBindingTypeId).HasColumnName("intBookBindingTypeId");
            entity.Property(e => e.IntBookCoverId).HasColumnName("intBookCoverId");
            entity.Property(e => e.IntBookPageInfoId).HasColumnName("intBookPageInfoId");
            entity.Property(e => e.IntBookSettingsId).HasColumnName("intBookSettingsId");
            entity.Property(e => e.IntBookSizeId).HasColumnName("intBookSizeId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntMachineFormaId).HasColumnName("intMachineFormaId");
            entity.Property(e => e.IntMachineInnerId).HasColumnName("intMachineInnerId");
            entity.Property(e => e.IntMachinePostaniId).HasColumnName("intMachinePostaniId");
            entity.Property(e => e.IntPastingFormaInfoId).HasColumnName("intPastingFormaInfoId");
            entity.Property(e => e.IntPastingInnerInfoId).HasColumnName("intPastingInnerInfoId");
            entity.Property(e => e.IntPastingPartyId).HasColumnName("intPastingPartyId");
            entity.Property(e => e.IntPastingPostaniInfoId).HasColumnName("intPastingPostaniInfoId");
            entity.Property(e => e.IntRunInfo).HasColumnName("intRunInfo");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IntZuriInfo).HasColumnName("intZuriInfo");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.NumAcceptedForma)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numAcceptedForma");
            entity.Property(e => e.NumPastingBill)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numPastingBill");
            entity.Property(e => e.NumPastingBillForma)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numPastingBillForma");
            entity.Property(e => e.NumPlanForma)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numPlanForma");
            entity.Property(e => e.NumReceivedForma)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numReceivedForma");
            entity.Property(e => e.NumTotalBookForma)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numTotalBookForma");
            entity.Property(e => e.NumTotalPastingBill)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numTotalPastingBill");
            entity.Property(e => e.StrBookCode)
                .HasMaxLength(50)
                .HasColumnName("strBookCode");
            entity.Property(e => e.StrComment)
                .HasMaxLength(250)
                .HasColumnName("strComment");
            entity.Property(e => e.StrPastingOrderNo)
                .HasMaxLength(50)
                .HasColumnName("strPastingOrderNo");
        });

        modelBuilder.Entity<TblPastingPostaniInfo>(entity =>
        {
            entity.HasKey(e => e.IntPastingPostaniInfoId);

            entity.ToTable("tblPastingPostaniInfo", "rnd");

            entity.Property(e => e.IntPastingPostaniInfoId).HasColumnName("intPastingPostaniInfoId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.NumBlackColor)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numBlackColor");
            entity.Property(e => e.NumFourColor)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numFourColor");
            entity.Property(e => e.NumOneColor)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numOneColor");
            entity.Property(e => e.NumThreeColor)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numThreeColor");
            entity.Property(e => e.NumTotalColor)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numTotalColor");
            entity.Property(e => e.NumTwoColor)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numTwoColor");
            entity.Property(e => e.StrBookCode)
                .HasMaxLength(50)
                .HasColumnName("strBookCode");
        });

        modelBuilder.Entity<TblPauseReason>(entity =>
        {
            entity.HasKey(e => e.IntPauseReasonId);

            entity.ToTable("tblPauseReason", "rnd");

            entity.Property(e => e.IntPauseReasonId).HasColumnName("intPauseReasonId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrPauseReasonName)
                .HasMaxLength(255)
                .HasColumnName("strPauseReasonName");
        });

        modelBuilder.Entity<TblPauseReasonLog>(entity =>
        {
            entity.HasKey(e => e.IntPauseReasonLogId);

            entity.ToTable("tblPauseReasonLog", "rnd");

            entity.Property(e => e.IntPauseReasonLogId).HasColumnName("intPauseReasonLogId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntPauseReasonId).HasColumnName("intPauseReasonId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrPauseReasonName)
                .HasMaxLength(255)
                .HasColumnName("strPauseReasonName");
        });

        modelBuilder.Entity<TblPaymentRequistFlowInstance>(entity =>
        {
            entity.HasKey(e => e.IntFlowInstanceId);

            entity.ToTable("TblPaymentRequistFlowInstance", "pro");

            entity.Property(e => e.IntFlowInstanceId).HasColumnName("intFlowInstanceId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntCurrentStepId).HasColumnName("intCurrentStepId");
            entity.Property(e => e.IntFlowHeaderId).HasColumnName("intFlowHeaderId");
            entity.Property(e => e.IntPaymentIdbufferId).HasColumnName("intPaymentIdbufferId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.StrPaymentRequistCode)
                .HasMaxLength(50)
                .HasColumnName("strPaymentRequistCode");
            entity.Property(e => e.StrStatus).HasColumnName("strStatus");
        });

        modelBuilder.Entity<TblPaymentRequistFlowInstanceHistory>(entity =>
        {
            entity.HasKey(e => e.IntFlowInstanceHistoryId);

            entity.ToTable("TblPaymentRequistFlowInstanceHistory", "pro");

            entity.Property(e => e.IntFlowInstanceHistoryId).HasColumnName("intFlowInstanceHistoryId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntFlowInstanceId).HasColumnName("intFlowInstanceId");
            entity.Property(e => e.IntFlowStepId).HasColumnName("intFlowStepId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.StrAction).HasColumnName("strAction");
            entity.Property(e => e.StrActionType)
                .HasMaxLength(50)
                .HasColumnName("strActionType");
            entity.Property(e => e.StrComments).HasColumnName("strComments");
            entity.Property(e => e.StrNextAction).HasColumnName("strNextAction");
            entity.Property(e => e.StrPaymentRequistCode)
                .HasMaxLength(50)
                .HasColumnName("strPaymentRequistCode");
        });

        modelBuilder.Entity<TblPofiles>(entity =>
        {
            entity.HasKey(e => e.IntId);

            entity.ToTable("TblPOFiles", "pro");

            entity.Property(e => e.IntId).HasColumnName("intId");
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.FileName).HasMaxLength(255);
            entity.Property(e => e.FilePath)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.IntPoid).HasColumnName("intPOId");
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<TblPosition>(entity =>
        {
            entity.HasKey(e => e.IntPositionId);

            entity.ToTable("tblPosition");

            entity.Property(e => e.IntPositionId).HasColumnName("intPositionId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrPositionName)
                .HasMaxLength(50)
                .HasColumnName("strPositionName");
        });

        modelBuilder.Entity<TblPositionLog>(entity =>
        {
            entity.HasKey(e => e.IntPositionLogId);

            entity.ToTable("tblPositionLog");

            entity.Property(e => e.IntPositionLogId).HasColumnName("intPositionLogId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntPositionId).HasColumnName("intPositionId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive).HasColumnName("isActive");
            entity.Property(e => e.StrPositionName)
                .HasMaxLength(50)
                .HasColumnName("strPositionName");
        });

        modelBuilder.Entity<TblPovendorTermsAndConditions>(entity =>
        {
            entity.HasKey(e => e.IntId).HasName("PK__POVendor__11B678D2B67A6EC4");

            entity.ToTable("TblPOVendorTermsAndConditions", "pro");

            entity.Property(e => e.IntId).HasColumnName("intId");
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.IntPoid).HasColumnName("intPOId");
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<TblPreProductionCost>(entity =>
        {
            entity.HasKey(e => e.IntPreProductionCostId).HasName("PK__tblPrePr__977D6C4C79F4B3E0");

            entity.ToTable("tblPreProductionCost", "cst");

            entity.Property(e => e.IntPreProductionCostId).HasColumnName("intPreProductionCostId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBasicInfoId).HasColumnName("intBasicInfoId");
            entity.Property(e => e.IntBookMeasurementsId).HasColumnName("intBookMeasurementsId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.NumComputerPhotocopyQuantity)
                .HasColumnType("numeric(18, 3)")
                .HasColumnName("numComputerPhotocopyQuantity");
            entity.Property(e => e.NumComputerPhotocopyTotal)
                .HasColumnType("numeric(18, 3)")
                .HasColumnName("numComputerPhotocopyTotal");
            entity.Property(e => e.NumComputerPhotocopyUnitCost)
                .HasColumnType("numeric(18, 3)")
                .HasColumnName("numComputerPhotocopyUnitCost");
            entity.Property(e => e.NumDesigningCoverQuantity)
                .HasColumnType("numeric(18, 3)")
                .HasColumnName("numDesigningCoverQuantity");
            entity.Property(e => e.NumDesigningCoverTotal)
                .HasColumnType("numeric(18, 3)")
                .HasColumnName("numDesigningCoverTotal");
            entity.Property(e => e.NumDesigningCoverUnitCost)
                .HasColumnType("numeric(18, 3)")
                .HasColumnName("numDesigningCoverUnitCost");
            entity.Property(e => e.NumEditingQuantity)
                .HasColumnType("numeric(18, 3)")
                .HasColumnName("numEditingQuantity");
            entity.Property(e => e.NumEditingTotal)
                .HasColumnType("numeric(18, 3)")
                .HasColumnName("numEditingTotal");
            entity.Property(e => e.NumEditingUnitCost)
                .HasColumnType("numeric(18, 3)")
                .HasColumnName("numEditingUnitCost");
            entity.Property(e => e.NumInnerDesignQuantity)
                .HasColumnType("numeric(18, 3)")
                .HasColumnName("numInnerDesignQuantity");
            entity.Property(e => e.NumInnerDesignTotal)
                .HasColumnType("numeric(18, 3)")
                .HasColumnName("numInnerDesignTotal");
            entity.Property(e => e.NumInnerDesignUnitCost)
                .HasColumnType("numeric(18, 3)")
                .HasColumnName("numInnerDesignUnitCost");
            entity.Property(e => e.NumLetterSettingQuantity)
                .HasColumnType("numeric(18, 3)")
                .HasColumnName("numLetterSettingQuantity");
            entity.Property(e => e.NumLetterSettingTotal)
                .HasColumnType("numeric(18, 3)")
                .HasColumnName("numLetterSettingTotal");
            entity.Property(e => e.NumLetterSettingUnitCost)
                .HasColumnType("numeric(18, 3)")
                .HasColumnName("numLetterSettingUnitCost");
            entity.Property(e => e.NumPastingQuantity)
                .HasColumnType("numeric(18, 3)")
                .HasColumnName("numPastingQuantity");
            entity.Property(e => e.NumPastingTotal)
                .HasColumnType("numeric(18, 3)")
                .HasColumnName("numPastingTotal");
            entity.Property(e => e.NumPastingUnitCost)
                .HasColumnType("numeric(18, 3)")
                .HasColumnName("numPastingUnitCost");
            entity.Property(e => e.NumPreProductionTotalCost)
                .HasColumnType("numeric(18, 3)")
                .HasColumnName("numPreProductionTotalCost");
            entity.Property(e => e.NumProofReadingQuantity)
                .HasColumnType("numeric(18, 3)")
                .HasColumnName("numProofReadingQuantity");
            entity.Property(e => e.NumProofReadingTotal)
                .HasColumnType("numeric(18, 3)")
                .HasColumnName("numProofReadingTotal");
            entity.Property(e => e.NumProofReadingUnitCost)
                .HasColumnType("numeric(18, 3)")
                .HasColumnName("numProofReadingUnitCost");
            entity.Property(e => e.NumRnDoverheadQuantity)
                .HasColumnType("numeric(18, 3)")
                .HasColumnName("numRnDOverheadQuantity");
            entity.Property(e => e.NumRnDoverheadTotal)
                .HasColumnType("numeric(18, 3)")
                .HasColumnName("numRnDOverheadTotal");
            entity.Property(e => e.NumRnDoverheadUnitCost)
                .HasColumnType("numeric(18, 3)")
                .HasColumnName("numRnDOverheadUnitCost");
            entity.Property(e => e.NumWritingQuantity)
                .HasColumnType("numeric(18, 3)")
                .HasColumnName("numWritingQuantity");
            entity.Property(e => e.NumWritingTotal)
                .HasColumnType("numeric(18, 3)")
                .HasColumnName("numWritingTotal");
            entity.Property(e => e.NumWritingUnitCost)
                .HasColumnType("numeric(18, 3)")
                .HasColumnName("numWritingUnitCost");
            entity.Property(e => e.StrBookCode)
                .HasMaxLength(50)
                .HasColumnName("strBookCode");
        });

        modelBuilder.Entity<TblProcurementBillGenerate>(entity =>
        {
            entity.HasKey(e => e.IntBillId).HasName("PK__Procurem__2E8950F49B00CDBB");

            entity.ToTable("TblProcurementBillGenerate", "pro");

            entity.Property(e => e.IntBillId).HasColumnName("intBillId");
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.DecReceivedAmount)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("decReceivedAmount");
            entity.Property(e => e.DecReceivedQty)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("decReceivedQty");
            entity.Property(e => e.IntProductId).HasColumnName("intProductId");
            entity.Property(e => e.IntRequisitionTypeOrFor).HasColumnName("intRequisitionTypeOrFor");
            entity.Property(e => e.IntStoreId).HasColumnName("intStoreId");
            entity.Property(e => e.StrBillCode)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("strBillCode");
            entity.Property(e => e.StrGrncode)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("strGRNCode");
            entity.Property(e => e.StrPrcode)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("strPRCode");
            entity.Property(e => e.StrVendorCode)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("strVendorCode");
            entity.Property(e => e.StrVendorName)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("strVendorName");
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<TblProcurementBillGenerateApproved>(entity =>
        {
            entity.HasKey(e => e.IntBillId);

            entity.ToTable("TblProcurementBillGenerateApproved", "pro");

            entity.Property(e => e.IntBillId).HasColumnName("intBillId");
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.DecReceivedAmount)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("decReceivedAmount");
            entity.Property(e => e.DecReceivedQty)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("decReceivedQty");
            entity.Property(e => e.IntProductId).HasColumnName("intProductId");
            entity.Property(e => e.IntRequisitionTypeOrFor).HasColumnName("intRequisitionTypeOrFor");
            entity.Property(e => e.IntStoreId).HasColumnName("intStoreId");
            entity.Property(e => e.StrBillCode)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("strBillCode");
            entity.Property(e => e.StrGrncode)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("strGRNCode");
            entity.Property(e => e.StrPrcode)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("strPRCode");
            entity.Property(e => e.StrVendorCode)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("strVendorCode");
            entity.Property(e => e.StrVendorName)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("strVendorName");
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<TblProcurementType>(entity =>
        {
            entity.HasKey(e => e.ProcurementTypeId).HasName("PK__Procurem__9D51F6B28CFD07B2");

            entity.ToTable("TblProcurementType", "pro");

            entity.Property(e => e.ProcurementTypeId).HasColumnName("ProcurementTypeID");
            entity.Property(e => e.CreateBy).HasMaxLength(100);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.DepartmentId).HasColumnName("DepartmentID");
            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.ProcurementTypeName)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.UpdateBy).HasMaxLength(100);
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<TblProduct>(entity =>
        {
            entity.HasKey(e => e.ProductId).HasName("PK__TblProdu__B40CC6ED81BE799A");

            entity.ToTable("TblProduct", "pro");

            entity.Property(e => e.ProductId).HasColumnName("ProductID");
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DecStockQuantity)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("decStockQuantity");
            entity.Property(e => e.DeciPrice)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("deciPrice");
            entity.Property(e => e.IntItemCategoryId).HasColumnName("intItemCategoryId");
            entity.Property(e => e.IntItemGroupId).HasColumnName("intItemGroupId");
            entity.Property(e => e.IntItemMasterId).HasColumnName("intItemMasterId");
            entity.Property(e => e.IntProcurmentForOrTypeId).HasColumnName("intProcurmentForOrTypeId");
            entity.Property(e => e.IntProductType).HasColumnName("intProductType");
            entity.Property(e => e.StrDescription).HasColumnName("strDescription");
            entity.Property(e => e.StrProductCode)
                .HasMaxLength(10)
                .IsFixedLength()
                .HasColumnName("strProductCode");
            entity.Property(e => e.StrProductName)
                .HasMaxLength(255)
                .HasColumnName("strProductName");
            entity.Property(e => e.StrTechnicalSpacification).HasColumnName("strTechnicalSpacification");
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<TblProductionCost>(entity =>
        {
            entity.HasKey(e => e.IntProductionCostId).HasName("PK__tblProdu__23253BB56E3C87E2");

            entity.ToTable("tblProductionCost", "cst");

            entity.Property(e => e.IntProductionCostId).HasColumnName("intProductionCostId");
            entity.Property(e => e.DteCreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBasicInfoId).HasColumnName("intBasicInfoId");
            entity.Property(e => e.IntBookMeasurementsId).HasColumnName("intBookMeasurementsId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntPreProductionCostId).HasColumnName("intPreProductionCostID");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.NumTotalProductionCost)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numTotalProductionCost");
            entity.Property(e => e.StrBookCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("strBookCode");
        });

        modelBuilder.Entity<TblProductionCostDetails>(entity =>
        {
            entity.HasKey(e => e.IntProductionCostDetailId).HasName("PK__tblProdu__500B8AFC5FE028D6");

            entity.ToTable("tblProductionCostDetails", "cst");

            entity.Property(e => e.IntProductionCostDetailId).HasColumnName("intProductionCostDetailId");
            entity.Property(e => e.DteCreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntProductionCostId).HasColumnName("intProductionCostId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.NumFactor)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numFactor");
            entity.Property(e => e.NumQuantity)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numQuantity");
            entity.Property(e => e.NumTotal)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numTotal");
            entity.Property(e => e.NumUnitCost)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numUnitCost");
            entity.Property(e => e.StrCostType)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("strCostType");
        });

        modelBuilder.Entity<TblProducts>(entity =>
        {
            entity.HasKey(e => e.ProductItemId).HasName("PK_TblProductItem_1");

            entity.ToTable("TblProducts", "pro");

            entity.Property(e => e.Brand).HasMaxLength(255);
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.Description).HasColumnType("text");
            entity.Property(e => e.DetailFeature).HasColumnType("text");
            entity.Property(e => e.Height).HasMaxLength(50);
            entity.Property(e => e.ItemName).HasMaxLength(255);
            entity.Property(e => e.Length).HasMaxLength(50);
            entity.Property(e => e.Model).HasMaxLength(255);
            entity.Property(e => e.Origin).HasMaxLength(255);
            entity.Property(e => e.ProductCode)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Size).HasMaxLength(50);
            entity.Property(e => e.Surface).HasMaxLength(255);
            entity.Property(e => e.Unit).HasMaxLength(50);
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
            entity.Property(e => e.Volume).HasMaxLength(50);
            entity.Property(e => e.Weight).HasMaxLength(50);
            entity.Property(e => e.Width).HasMaxLength(50);
            entity.Property(e => e.WorkingHour).HasMaxLength(50);
        });

        modelBuilder.Entity<TblProject>(entity =>
        {
            entity.HasKey(e => e.IntProjectId);

            entity.ToTable("tblProject", "rnd");

            entity.Property(e => e.IntProjectId).HasColumnName("intProjectId");
            entity.Property(e => e.DteCndDeliveryDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCndDeliveryDate");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteProductionDeliveryDate)
                .HasColumnType("datetime")
                .HasColumnName("dteProductionDeliveryDate");
            entity.Property(e => e.DteRndDeliveryDate)
                .HasColumnType("datetime")
                .HasColumnName("dteRndDeliveryDate");
            entity.Property(e => e.DteTentativeEndDate)
                .HasColumnType("datetime")
                .HasColumnName("dteTentativeEndDate");
            entity.Property(e => e.DteTentativeStartDate)
                .HasColumnType("datetime")
                .HasColumnName("dteTentativeStartDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntFinancialYearId).HasColumnName("intFinancialYearId");
            entity.Property(e => e.IntProjectSeriesId).HasColumnName("intProjectSeriesId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.IsStatus)
                .HasDefaultValue(true)
                .HasColumnName("isStatus");
            entity.Property(e => e.StrComment)
                .HasMaxLength(255)
                .HasColumnName("strComment");
            entity.Property(e => e.StrProjectNameBangla)
                .HasMaxLength(250)
                .HasColumnName("strProjectNameBangla");
            entity.Property(e => e.StrProjectNameEnglish)
                .HasMaxLength(250)
                .HasColumnName("strProjectNameEnglish");
            entity.Property(e => e.StrYearlyProjectId)
                .HasMaxLength(50)
                .HasColumnName("strYearlyProjectId");
        });

        modelBuilder.Entity<TblProjectLog>(entity =>
        {
            entity.HasKey(e => e.IntProjectLogId);

            entity.ToTable("tblProjectLog", "rnd");

            entity.Property(e => e.IntProjectLogId).HasColumnName("intProjectLogId");
            entity.Property(e => e.DteCndDeliveryDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCndDeliveryDate");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteProductionDeliveryDate)
                .HasColumnType("datetime")
                .HasColumnName("dteProductionDeliveryDate");
            entity.Property(e => e.DteRndDeliveryDate)
                .HasColumnType("datetime")
                .HasColumnName("dteRndDeliveryDate");
            entity.Property(e => e.DteTentativeEndDate)
                .HasColumnType("datetime")
                .HasColumnName("dteTentativeEndDate");
            entity.Property(e => e.DteTentativeStartDate)
                .HasColumnType("datetime")
                .HasColumnName("dteTentativeStartDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntFinancialYearId).HasColumnName("intFinancialYearId");
            entity.Property(e => e.IntProjectId).HasColumnName("intProjectId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.IsStatus)
                .HasDefaultValue(true)
                .HasColumnName("isStatus");
            entity.Property(e => e.StrComment)
                .HasMaxLength(255)
                .HasColumnName("strComment");
            entity.Property(e => e.StrProjectNameBangla)
                .HasMaxLength(250)
                .HasColumnName("strProjectNameBangla");
            entity.Property(e => e.StrProjectNameEnglish)
                .HasMaxLength(250)
                .HasColumnName("strProjectNameEnglish");
            entity.Property(e => e.StrYearlyProjectId)
                .HasMaxLength(50)
                .HasColumnName("strYearlyProjectId");
        });

        modelBuilder.Entity<TblProjectSeries>(entity =>
        {
            entity.HasKey(e => e.IntProjectSeriesId);

            entity.ToTable("tblProjectSeries", "rnd");

            entity.Property(e => e.IntProjectSeriesId).HasColumnName("intProjectSeriesId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrProjectSeriesName)
                .HasMaxLength(255)
                .HasColumnName("strProjectSeriesName");
        });

        modelBuilder.Entity<TblProjectSeriesLog>(entity =>
        {
            entity.HasKey(e => e.IntProjectSeriesLogId);

            entity.ToTable("tblProjectSeriesLog", "rnd");

            entity.Property(e => e.IntProjectSeriesLogId).HasColumnName("intProjectSeriesLogId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntProjectSeriesId).HasColumnName("intProjectSeriesId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrProjectSeriesName)
                .HasMaxLength(255)
                .HasColumnName("strProjectSeriesName");
        });

        modelBuilder.Entity<TblPublisher>(entity =>
        {
            entity.HasKey(e => e.IntPublisherId).HasName("PK__tblPubli__74DCB65FED353D4C");

            entity.ToTable("tblPublisher", "rnd");

            entity.Property(e => e.IntPublisherId).HasColumnName("intPublisherId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBookSourceId).HasColumnName("intBookSourceId");
            entity.Property(e => e.IntCountryId).HasColumnName("intCountryId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrPublisherName)
                .HasMaxLength(255)
                .HasColumnName("strPublisherName");
        });

        modelBuilder.Entity<TblPublisherLog>(entity =>
        {
            entity.HasKey(e => e.IntPublisherLogId);

            entity.ToTable("tblPublisherLog", "rnd");

            entity.Property(e => e.IntPublisherLogId).HasColumnName("intPublisherLogId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBookSourceId).HasColumnName("intBookSourceId");
            entity.Property(e => e.IntCountryId).HasColumnName("intCountryId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntPublisherId).HasColumnName("intPublisherId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrPublisherName)
                .HasMaxLength(255)
                .HasColumnName("strPublisherName");
        });

        modelBuilder.Entity<TblPurchaseOrder>(entity =>
        {
            entity.HasKey(e => e.IntId).HasName("PK__Purchase__9E5447B6776F4DCF");

            entity.ToTable("TblPurchaseOrder", "pro");

            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Cscode)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("CSCode");
            entity.Property(e => e.Csid).HasColumnName("CSId");
            entity.Property(e => e.DecAdditionalCost)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("decAdditionalCost");
            entity.Property(e => e.DecDiscount)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("decDiscount");
            entity.Property(e => e.DecNetPrice)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("decNetPrice");
            entity.Property(e => e.DecTotalPrice)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("decTotalPrice");
            entity.Property(e => e.DecUnitRate)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("decUnitRate");
            entity.Property(e => e.DecVat)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("decVat");
            entity.Property(e => e.DecVatAmount)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("decVatAmount");
            entity.Property(e => e.DeliveryDate).HasColumnType("datetime");
            entity.Property(e => e.IntBusinessType).HasColumnName("intBusinessType");
            entity.Property(e => e.IntPaymentMode).HasColumnName("intPaymentMode");
            entity.Property(e => e.Pocode)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("POCode");
            entity.Property(e => e.RequsitionId).HasColumnName("RequsitionID");
            entity.Property(e => e.StrNote).HasColumnName("strNote");
            entity.Property(e => e.StrVendorCode)
                .HasMaxLength(50)
                .HasColumnName("strVendorCode");
            entity.Property(e => e.StrVendorName)
                .HasMaxLength(100)
                .HasColumnName("strVendorName");
            entity.Property(e => e.UpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<TblQualityAssurance>(entity =>
        {
            entity.HasKey(e => e.Qaid);

            entity.ToTable("TblQualityAssurance", "pro");

            entity.Property(e => e.Qaid).HasColumnName("QAId");
            entity.Property(e => e.Comments)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.Csid).HasColumnName("CSId");
            entity.Property(e => e.Poid).HasColumnName("POId");
            entity.Property(e => e.Prid).HasColumnName("PRId");
            entity.Property(e => e.Qastatus)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("QAStatus");
            entity.Property(e => e.Rfqid).HasColumnName("RFQId");
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<TblReportingTo>(entity =>
        {
            entity.HasKey(e => e.IntReportingToId);

            entity.ToTable("tblReportingTo");

            entity.Property(e => e.IntReportingToId).HasColumnName("intReportingToId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IntUserId).HasColumnName("intUserId");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrUserFullName)
                .HasMaxLength(50)
                .HasColumnName("strUserFullName");
        });

        modelBuilder.Entity<TblReportingToLog>(entity =>
        {
            entity.HasKey(e => e.IntReportingToLogId);

            entity.ToTable("tblReportingToLog");

            entity.Property(e => e.IntReportingToLogId).HasColumnName("intReportingToLogId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntReportingToId).HasColumnName("intReportingToId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IntUserId).HasColumnName("intUserId");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrUserFullName)
                .HasMaxLength(50)
                .HasColumnName("strUserFullName");
        });

        modelBuilder.Entity<TblRequestForQuotation>(entity =>
        {
            entity.HasKey(e => e.Rfqid).HasName("PK__RequestF__AA29BE8CAEBDCA08");

            entity.ToTable("TblRequestForQuotation", "pro");

            entity.Property(e => e.Rfqid).HasColumnName("RFQId");
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntProcurrerId).HasColumnName("intProcurrerId");
            entity.Property(e => e.IntRequisitionId).HasColumnName("intRequisitionId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.StrRfqcode)
                .HasMaxLength(50)
                .HasColumnName("strRFQCode");
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<TblRequestForQuotationVendorList>(entity =>
        {
            entity.HasKey(e => e.RfqVendorId);

            entity.ToTable("TblRequestForQuotationVendorList", "pro");

            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntRequisitionId).HasColumnName("intRequisitionId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IntVendorId).HasColumnName("intVendorId");
            entity.Property(e => e.Rfqid).HasColumnName("RFQId");
            entity.Property(e => e.StrRfqcode)
                .HasMaxLength(50)
                .HasColumnName("strRFQCode");
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
            entity.Property(e => e.VendorName)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TblRequests>(entity =>
        {
            entity.HasKey(e => e.IntRequestId);

            entity.ToTable("TblRequests", "pro");

            entity.Property(e => e.IntRequestId).HasColumnName("intRequestID");
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.IntCurrentStepNumber).HasColumnName("intCurrentStepNumber");
            entity.Property(e => e.IntFunctionId).HasColumnName("intFunctionID");
            entity.Property(e => e.IntNextStepNumber).HasColumnName("intNextStepNumber");
            entity.Property(e => e.StrRequestName)
                .HasMaxLength(255)
                .HasColumnName("strRequestName");
            entity.Property(e => e.UpdatedAtDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<TblRequisition>(entity =>
        {
            entity.HasKey(e => e.IntRequisitionId);

            entity.ToTable("TblRequisition", "pro");

            entity.Property(e => e.IntRequisitionId).HasColumnName("intRequisitionId");
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.DecCurrentStock)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("decCurrentStock");
            entity.Property(e => e.ExpectedDeliveryDate).HasColumnType("datetime");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntItemCategoryId).HasColumnName("intItemCategoryId");
            entity.Property(e => e.IntItemGroup).HasColumnName("intItemGroup");
            entity.Property(e => e.IntItemMaster).HasColumnName("intItemMaster");
            entity.Property(e => e.IntProductId).HasColumnName("intProductId");
            entity.Property(e => e.IntRequesitionTypeOrForId).HasColumnName("intRequesitionTypeOrForId");
            entity.Property(e => e.IntStoreNameId).HasColumnName("intStoreNameId");
            entity.Property(e => e.IsCs).HasColumnName("IsCS");
            entity.Property(e => e.RequesitionQnty).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.StrDeliveryAt)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("strDeliveryAt");
            entity.Property(e => e.StrPurposeReasone)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.StrRequisitionCode)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("strRequisitionCode");
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<TblRequisitionApproved>(entity =>
        {
            entity.HasKey(e => e.IntRequisitionId);

            entity.ToTable("TblRequisitionApproved", "pro");

            entity.Property(e => e.IntRequisitionId).HasColumnName("intRequisitionId");
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.DecCurrentStock)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("decCurrentStock");
            entity.Property(e => e.DeliveryAt)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.ExpectedDeliveryDate).HasColumnType("datetime");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntItemCategoryId).HasColumnName("intItemCategoryId");
            entity.Property(e => e.IntItemGroup).HasColumnName("intItemGroup");
            entity.Property(e => e.IntItemMaster).HasColumnName("intItemMaster");
            entity.Property(e => e.IntProductId).HasColumnName("intProductId");
            entity.Property(e => e.IntRequesitionTypeOrForId).HasColumnName("intRequesitionTypeOrForId");
            entity.Property(e => e.IntStoreNameId).HasColumnName("intStoreNameId");
            entity.Property(e => e.IsCscompleted).HasColumnName("IsCSCompleted");
            entity.Property(e => e.IsCsrequired).HasColumnName("IsCSRequired");
            entity.Property(e => e.IsRfqcompleted).HasColumnName("IsRFQCompleted");
            entity.Property(e => e.RequesitionQnty).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.StrPurposeReasone)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("strPurposeReasone");
            entity.Property(e => e.StrRequisitionCode)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("strRequisitionCode");
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<TblRequisitionFlowInstance>(entity =>
        {
            entity.HasKey(e => e.IntFlowInstanceId);

            entity.ToTable("TblRequisitionFlowInstance", "pro");

            entity.Property(e => e.IntFlowInstanceId).HasColumnName("intFlowInstanceId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntCurrentStepId).HasColumnName("intCurrentStepId");
            entity.Property(e => e.IntFlowHeaderId).HasColumnName("intFlowHeaderId");
            entity.Property(e => e.IntRequsitionBufferId).HasColumnName("intRequsitionBufferId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.StrRequsitionCode)
                .HasMaxLength(50)
                .HasColumnName("strRequsitionCode");
            entity.Property(e => e.StrStatus).HasColumnName("strStatus");
        });

        modelBuilder.Entity<TblRequsitionFlowInstanceHistory>(entity =>
        {
            entity.HasKey(e => e.IntFlowInstanceHistoryId).HasName("PK__TblRequs__2B13EF619178FA7D");

            entity.ToTable("TblRequsitionFlowInstanceHistory", "pro");

            entity.Property(e => e.IntFlowInstanceHistoryId).HasColumnName("intFlowInstanceHistoryId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntFlowInstanceId).HasColumnName("intFlowInstanceId");
            entity.Property(e => e.IntFlowStepId).HasColumnName("intFlowStepId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.StrAction).HasColumnName("strAction");
            entity.Property(e => e.StrActionType)
                .HasMaxLength(50)
                .HasColumnName("strActionType");
            entity.Property(e => e.StrComments).HasColumnName("strComments");
            entity.Property(e => e.StrNextAction).HasColumnName("strNextAction");
            entity.Property(e => e.StrRequsitionCode)
                .HasMaxLength(50)
                .HasColumnName("strRequsitionCode");
        });

        modelBuilder.Entity<TblRnDsection>(entity =>
        {
            entity.HasKey(e => e.IntRnDsectionId).HasName("PK_tblRnDSection_1");

            entity.ToTable("tblRnDSection", "rnd");

            entity.Property(e => e.IntRnDsectionId).HasColumnName("intRnDSectionId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntSectionId).HasColumnName("intSectionId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrRnDsectionName)
                .HasMaxLength(50)
                .HasColumnName("strRnDSectionName");
        });

        modelBuilder.Entity<TblRnDsectionLog>(entity =>
        {
            entity.HasKey(e => e.IntRnDsectionLogId);

            entity.ToTable("tblRnDSectionLog", "rnd");

            entity.Property(e => e.IntRnDsectionLogId).HasColumnName("intRnDSectionLogId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntRnDsectionId).HasColumnName("intRnDSectionId");
            entity.Property(e => e.IntSectionId).HasColumnName("intSectionId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrRnDsectionName)
                .HasMaxLength(50)
                .HasColumnName("strRnDSectionName");
        });

        modelBuilder.Entity<TblRoleHeader>(entity =>
        {
            entity.HasKey(e => e.IntRoleHeaderId);

            entity.ToTable("tblRoleHeader");

            entity.Property(e => e.IntRoleHeaderId).HasColumnName("intRoleHeaderId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrRoleDescription)
                .HasMaxLength(255)
                .HasColumnName("strRoleDescription");
            entity.Property(e => e.StrRoleName)
                .HasMaxLength(50)
                .HasColumnName("strRoleName");
        });

        modelBuilder.Entity<TblRoleHeaderLog>(entity =>
        {
            entity.HasKey(e => e.IntRoleHeaderLogId);

            entity.ToTable("tblRoleHeaderLog");

            entity.Property(e => e.IntRoleHeaderLogId).HasColumnName("intRoleHeaderLogId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntRoleHeaderId).HasColumnName("intRoleHeaderId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive).HasColumnName("isActive");
            entity.Property(e => e.StrRoleDescription)
                .HasMaxLength(255)
                .HasColumnName("strRoleDescription");
            entity.Property(e => e.StrRoleName)
                .HasMaxLength(50)
                .HasColumnName("strRoleName");
        });

        modelBuilder.Entity<TblRoleRow>(entity =>
        {
            entity.HasKey(e => e.IntRoleRowId);

            entity.ToTable("tblRoleRow");

            entity.Property(e => e.IntRoleRowId).HasColumnName("intRoleRowId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntNavigationItemId).HasColumnName("intNavigationItemId");
            entity.Property(e => e.IntRoleHeaderId).HasColumnName("intRoleHeaderId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.IsCreate)
                .HasDefaultValue(false)
                .HasColumnName("isCreate");
            entity.Property(e => e.IsDelete)
                .HasDefaultValue(false)
                .HasColumnName("isDelete");
            entity.Property(e => e.IsRead)
                .HasDefaultValue(false)
                .HasColumnName("isRead");
            entity.Property(e => e.IsStatus)
                .HasDefaultValue(true)
                .HasColumnName("isStatus");
            entity.Property(e => e.IsUpdate)
                .HasDefaultValue(false)
                .HasColumnName("isUpdate");
        });

        modelBuilder.Entity<TblRoleRowLog>(entity =>
        {
            entity.HasKey(e => e.IntRoleRowLogId);

            entity.ToTable("tblRoleRowLog");

            entity.Property(e => e.IntRoleRowLogId).HasColumnName("intRoleRowLogId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntNavigationItemId).HasColumnName("intNavigationItemId");
            entity.Property(e => e.IntRoleHeaderId).HasColumnName("intRoleHeaderId");
            entity.Property(e => e.IntRoleRowId).HasColumnName("intRoleRowId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive).HasColumnName("isActive");
            entity.Property(e => e.IsCreate).HasColumnName("isCreate");
            entity.Property(e => e.IsDelete).HasColumnName("isDelete");
            entity.Property(e => e.IsRead).HasColumnName("isRead");
            entity.Property(e => e.IsStatus).HasColumnName("isStatus");
            entity.Property(e => e.IsUpdate).HasColumnName("isUpdate");
        });

        modelBuilder.Entity<TblSection>(entity =>
        {
            entity.HasKey(e => e.IntSectionId);

            entity.ToTable("tblSection");

            entity.Property(e => e.IntSectionId).HasColumnName("intSectionId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntDepartmentId).HasColumnName("intDepartmentId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrSectionName)
                .HasMaxLength(50)
                .HasColumnName("strSectionName");
        });

        modelBuilder.Entity<TblSectionLog>(entity =>
        {
            entity.HasKey(e => e.IntSectionLogId);

            entity.ToTable("tblSectionLog");

            entity.Property(e => e.IntSectionLogId).HasColumnName("intSectionLogId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntDepartmentId).HasColumnName("intDepartmentId");
            entity.Property(e => e.IntSectionId).HasColumnName("intSectionId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive).HasColumnName("isActive");
            entity.Property(e => e.StrSectionName)
                .HasMaxLength(50)
                .HasColumnName("strSectionName");
        });

        modelBuilder.Entity<TblStoreGodownFlowInstance>(entity =>
        {
            entity.HasKey(e => e.IntFlowInstanceId);

            entity.ToTable("TblStoreGodownFlowInstance", "pro");

            entity.Property(e => e.IntFlowInstanceId).HasColumnName("intFlowInstanceId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntCurrentStepId).HasColumnName("intCurrentStepId");
            entity.Property(e => e.IntFlowHeaderId).HasColumnName("intFlowHeaderId");
            entity.Property(e => e.IntStoreBufferId).HasColumnName("intStoreBufferId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.StrStatus).HasColumnName("strStatus");
            entity.Property(e => e.StrStoreCode)
                .HasMaxLength(50)
                .HasColumnName("strStoreCode");
        });

        modelBuilder.Entity<TblStoreGodownFlowInstanceHistory>(entity =>
        {
            entity.HasKey(e => e.IntFlowInstanceHistoryId);

            entity.ToTable("TblStoreGodownFlowInstanceHistory", "pro");

            entity.Property(e => e.IntFlowInstanceHistoryId).HasColumnName("intFlowInstanceHistoryId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntFlowInstanceId).HasColumnName("intFlowInstanceId");
            entity.Property(e => e.IntFlowStepId).HasColumnName("intFlowStepId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.StrAction).HasColumnName("strAction");
            entity.Property(e => e.StrActionType)
                .HasMaxLength(50)
                .HasColumnName("strActionType");
            entity.Property(e => e.StrComments).HasColumnName("strComments");
            entity.Property(e => e.StrNextAction).HasColumnName("strNextAction");
            entity.Property(e => e.StrSotreCode)
                .HasMaxLength(50)
                .HasColumnName("strSotreCode");
        });

        modelBuilder.Entity<TblStoreOrGodown>(entity =>
        {
            entity.HasKey(e => e.IntStoreOrGodownId);

            entity.ToTable("TblStoreOrGodown", "pro");

            entity.Property(e => e.IntStoreOrGodownId).HasColumnName("intStoreOrGodownId");
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.CurrentStock).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.IntBusinessUnit).HasColumnName("intBusinessUnit");
            entity.Property(e => e.IntCreateBy).HasColumnName("intCreateBy");
            entity.Property(e => e.IntRequsitionTypeId).HasColumnName("intRequsitionTypeId");
            entity.Property(e => e.ProductCode)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.StrDescription)
                .IsUnicode(false)
                .HasColumnName("strDescription");
            entity.Property(e => e.StrStoreAddress)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("strStoreAddress");
            entity.Property(e => e.StrStoreArea)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("strStoreArea");
            entity.Property(e => e.StrStoreCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("strStoreCode");
            entity.Property(e => e.StrStoreName)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("strStoreName");
            entity.Property(e => e.StrStoreType)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("strStoreType");
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<TblStoreOrGodownApproved>(entity =>
        {
            entity.HasKey(e => e.IntStoreOrGodownId);

            entity.ToTable("TblStoreOrGodownApproved", "pro");

            entity.Property(e => e.IntStoreOrGodownId).HasColumnName("intStoreOrGodownId");
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.IntBusinessUnit).HasColumnName("intBusinessUnit");
            entity.Property(e => e.IntCreateBy).HasColumnName("intCreateBy");
            entity.Property(e => e.IntRequsitionTypeId).HasColumnName("intRequsitionTypeId");
            entity.Property(e => e.StrDescription)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("strDescription");
            entity.Property(e => e.StrStoreAddress)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("strStoreAddress");
            entity.Property(e => e.StrStoreArea)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("strStoreArea");
            entity.Property(e => e.StrStoreCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("strStoreCode");
            entity.Property(e => e.StrStoreName)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("strStoreName");
            entity.Property(e => e.StrStoreType)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("strStoreType");
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<TblSubSection>(entity =>
        {
            entity.HasKey(e => e.IntSubSectionId);

            entity.ToTable("tblSubSection");

            entity.Property(e => e.IntSubSectionId).HasColumnName("intSubSectionId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntDepartmentId).HasColumnName("intDepartmentId");
            entity.Property(e => e.IntSectionId).HasColumnName("intSectionId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrSubSectionName)
                .HasMaxLength(50)
                .HasColumnName("strSubSectionName");
        });

        modelBuilder.Entity<TblSubSectionLog>(entity =>
        {
            entity.HasKey(e => e.IntSubSectionLogId);

            entity.ToTable("tblSubSectionLog");

            entity.Property(e => e.IntSubSectionLogId).HasColumnName("intSubSectionLogId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntDepartmentId).HasColumnName("intDepartmentId");
            entity.Property(e => e.IntSectionId).HasColumnName("intSectionId");
            entity.Property(e => e.IntSubSectionId).HasColumnName("intSubSectionId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive).HasColumnName("isActive");
            entity.Property(e => e.StrSubSectionName)
                .HasMaxLength(50)
                .HasColumnName("strSubSectionName");
        });

        modelBuilder.Entity<TblSubTaskProgressReport>(entity =>
        {
            entity.HasKey(e => e.IntSubTaskProgressId);

            entity.ToTable("tblSubTaskProgressReport", "rnd");

            entity.Property(e => e.IntSubTaskProgressId).HasColumnName("intSubTaskProgressId");
            entity.Property(e => e.DteCreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteStartTime)
                .HasColumnType("datetime")
                .HasColumnName("dteStartTime");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBookPlanHeaderId).HasColumnName("intBookPlanHeaderId");
            entity.Property(e => e.IntBookPlanRowSubTaskId).HasColumnName("intBookPlanRowSubTaskId");
            entity.Property(e => e.IntBookPlanSubTaskId).HasColumnName("intBookPlanSubTaskId");
            entity.Property(e => e.IntBookPlanTaskId).HasColumnName("intBookPlanTaskId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntSubTaskAssigneeUserId).HasColumnName("intSubTaskAssigneeUserId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrBookCode)
                .HasMaxLength(50)
                .HasColumnName("strBookCode");
        });

        modelBuilder.Entity<TblSubject>(entity =>
        {
            entity.HasKey(e => e.IntSubjectId);

            entity.ToTable("tblSubject", "rnd");

            entity.Property(e => e.IntSubjectId).HasColumnName("intSubjectId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrSubjectName)
                .HasMaxLength(100)
                .HasColumnName("strSubjectName");
        });

        modelBuilder.Entity<TblSubjectLog>(entity =>
        {
            entity.HasKey(e => e.IntSubjectLogId);

            entity.ToTable("tblSubjectLog", "rnd");

            entity.Property(e => e.IntSubjectLogId).HasColumnName("intSubjectLogId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntSubjectId).HasColumnName("intSubjectId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrSubjectName)
                .HasMaxLength(100)
                .HasColumnName("strSubjectName");
        });

        modelBuilder.Entity<TblSystemRoleName>(entity =>
        {
            entity.HasKey(e => e.IntSysRoleId);

            entity.ToTable("tblSystemRoleName");

            entity.Property(e => e.IntSysRoleId).HasColumnName("intSysRoleId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrSystemRoleName)
                .HasMaxLength(50)
                .HasColumnName("strSystemRoleName");
        });

        modelBuilder.Entity<TblSystemUserRolePermission>(entity =>
        {
            entity.HasKey(e => e.IntSystemUserRolePermissionId);

            entity.ToTable("tblSystemUserRolePermission");

            entity.Property(e => e.IntSystemUserRolePermissionId).HasColumnName("intSystemUserRolePermissionId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntSysRoleId).HasColumnName("intSysRoleId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IntUserId).HasColumnName("intUserId");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
        });

        modelBuilder.Entity<TblUnitOfMeasurement>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__UnitOfMe__3214EC0733718F36");

            entity.ToTable("TblUnitOfMeasurement", "pro");

            entity.Property(e => e.Abbreviation).HasMaxLength(20);
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Type)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.UpdateDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<TblUserActivityLogs>(entity =>
        {
            entity.HasKey(e => e.IntUserActivityLogsId);

            entity.ToTable("tblUserActivityLogs");

            entity.Property(e => e.IntUserActivityLogsId).HasColumnName("intUserActivityLogsId");
            entity.Property(e => e.DteTimestamp).HasColumnName("dteTimestamp");
            entity.Property(e => e.IntStatusCode).HasColumnName("intStatusCode");
            entity.Property(e => e.StrIpAddress).HasColumnName("strIpAddress");
            entity.Property(e => e.StrMethod).HasColumnName("strMethod");
            entity.Property(e => e.StrPath).HasColumnName("strPath");
            entity.Property(e => e.StrRequestBody).HasColumnName("strRequestBody");
            entity.Property(e => e.StrResponseBody).HasColumnName("strResponseBody");
            entity.Property(e => e.StrUserEmail).HasColumnName("strUserEmail");
            entity.Property(e => e.StrUserId).HasColumnName("strUserId");
        });

        modelBuilder.Entity<TblUserBankInfo>(entity =>
        {
            entity.HasKey(e => e.IntUserBankId);

            entity.ToTable("tblUserBankInfo");

            entity.Property(e => e.IntUserBankId).HasColumnName("intUserBankId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBankId).HasColumnName("intBankId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IntUserId).HasColumnName("intUserId");
            entity.Property(e => e.IsActive).HasColumnName("isActive");
            entity.Property(e => e.StrAccountMobileNo)
                .HasMaxLength(50)
                .HasColumnName("strAccountMobileNo");
            entity.Property(e => e.StrBankAccountName)
                .HasMaxLength(255)
                .HasColumnName("strBankAccountName");
            entity.Property(e => e.StrBankAccountNumber)
                .HasMaxLength(50)
                .HasColumnName("strBankAccountNumber");
            entity.Property(e => e.StrBranchName)
                .HasMaxLength(255)
                .HasColumnName("strBranchName");
        });

        modelBuilder.Entity<TblUserBankInfoLog>(entity =>
        {
            entity.HasKey(e => e.IntUserBankLogId);

            entity.ToTable("tblUserBankInfoLog");

            entity.Property(e => e.IntUserBankLogId)
                .ValueGeneratedNever()
                .HasColumnName("intUserBankLogId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBankId).HasColumnName("intBankId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IntUserBankId).HasColumnName("intUserBankId");
            entity.Property(e => e.IntUserId).HasColumnName("intUserId");
            entity.Property(e => e.IsActive).HasColumnName("isActive");
            entity.Property(e => e.StrAccountMobileNo)
                .HasMaxLength(50)
                .HasColumnName("strAccountMobileNo");
            entity.Property(e => e.StrBankAccountName)
                .HasMaxLength(255)
                .HasColumnName("strBankAccountName");
            entity.Property(e => e.StrBankAccountNumber)
                .HasMaxLength(50)
                .HasColumnName("strBankAccountNumber");
            entity.Property(e => e.StrBranchName)
                .HasMaxLength(255)
                .HasColumnName("strBranchName");
        });

        modelBuilder.Entity<TblUserGroupHeader>(entity =>
        {
            entity.HasKey(e => e.IntUserGroupHeaderId);

            entity.ToTable("tblUserGroupHeader");

            entity.Property(e => e.IntUserGroupHeaderId).HasColumnName("intUserGroupHeaderId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.IsStatus)
                .HasDefaultValue(true)
                .HasColumnName("isStatus");
            entity.Property(e => e.StrGroupCode)
                .HasMaxLength(50)
                .HasColumnName("strGroupCode");
            entity.Property(e => e.StrGroupDescription)
                .HasMaxLength(255)
                .HasColumnName("strGroupDescription");
            entity.Property(e => e.StrGroupType)
                .HasMaxLength(50)
                .HasColumnName("strGroupType");
            entity.Property(e => e.StrUserGroupName)
                .HasMaxLength(100)
                .HasColumnName("strUserGroupName");
        });

        modelBuilder.Entity<TblUserGroupHeaderLog>(entity =>
        {
            entity.HasKey(e => e.IntUserGroupHeaderLogId);

            entity.ToTable("tblUserGroupHeaderLog");

            entity.Property(e => e.IntUserGroupHeaderLogId).HasColumnName("intUserGroupHeaderLogId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IntUserGroupHeaderId).HasColumnName("intUserGroupHeaderId");
            entity.Property(e => e.IsActive).HasColumnName("isActive");
            entity.Property(e => e.IsStatus)
                .HasDefaultValue(true)
                .HasColumnName("isStatus");
            entity.Property(e => e.StrGroupCode)
                .HasMaxLength(50)
                .HasColumnName("strGroupCode");
            entity.Property(e => e.StrGroupDescription)
                .HasMaxLength(255)
                .HasColumnName("strGroupDescription");
            entity.Property(e => e.StrGroupType)
                .HasMaxLength(50)
                .HasColumnName("strGroupType");
            entity.Property(e => e.StrUserGroupName)
                .HasMaxLength(100)
                .HasColumnName("strUserGroupName");
        });

        modelBuilder.Entity<TblUserGroupRow>(entity =>
        {
            entity.HasKey(e => e.IntUserGroupRowId);

            entity.ToTable("tblUserGroupRow");

            entity.Property(e => e.IntUserGroupRowId).HasColumnName("intUserGroupRowId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IntUserGroupHeaderId).HasColumnName("intUserGroupHeaderId");
            entity.Property(e => e.IntUserId).HasColumnName("intUserId");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.IsGroupLeader).HasDefaultValue(false);
            entity.Property(e => e.IsStatus)
                .HasDefaultValue(true)
                .HasColumnName("isStatus");
        });

        modelBuilder.Entity<TblUserGroupRowLog>(entity =>
        {
            entity.HasKey(e => e.IntUserGroupRowLogId);

            entity.ToTable("tblUserGroupRowLog");

            entity.Property(e => e.IntUserGroupRowLogId).HasColumnName("intUserGroupRowLogId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IntUserGroupHeaderId).HasColumnName("intUserGroupHeaderId");
            entity.Property(e => e.IntUserGroupRowId).HasColumnName("intUserGroupRowId");
            entity.Property(e => e.IntUserId).HasColumnName("intUserId");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.IsGroupLeader).HasDefaultValue(false);
            entity.Property(e => e.IsStatus)
                .HasDefaultValue(true)
                .HasColumnName("isStatus");
        });

        modelBuilder.Entity<TblUserInfo>(entity =>
        {
            entity.HasKey(e => e.IntUserId);

            entity.ToTable("tblUserInfo");

            entity.Property(e => e.IntUserId).HasColumnName("intUserId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteDateOfJoining)
                .HasColumnType("datetime")
                .HasColumnName("dteDateOfJoining");
            entity.Property(e => e.DteDob)
                .HasColumnType("datetime")
                .HasColumnName("dteDOB");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntDepartmentId).HasColumnName("intDepartmentId");
            entity.Property(e => e.IntDesignationId).HasColumnName("intDesignationId");
            entity.Property(e => e.IntNatureOfEmploymentId).HasColumnName("intNatureOfEmploymentId");
            entity.Property(e => e.IntReportingToId).HasColumnName("intReportingToId");
            entity.Property(e => e.IntSectionId).HasColumnName("intSectionId");
            entity.Property(e => e.IntSubSectionId).HasColumnName("intSubSectionId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IntUserDivisionId).HasColumnName("intUserDivisionId");
            entity.Property(e => e.IntUserPositionId).HasColumnName("intUserPositionId");
            entity.Property(e => e.IntUserRoleId).HasColumnName("intUserRoleId");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.IsStatus)
                .HasDefaultValue(true)
                .HasColumnName("isStatus");
            entity.Property(e => e.StrEmployeeId)
                .HasMaxLength(50)
                .HasColumnName("strEmployeeId");
            entity.Property(e => e.StrGender)
                .HasMaxLength(10)
                .HasColumnName("strGender");
            entity.Property(e => e.StrPhotoPath).HasColumnName("strPhotoPath");
            entity.Property(e => e.StrPresentAddress)
                .HasMaxLength(255)
                .HasColumnName("strPresentAddress");
            entity.Property(e => e.StrUserEmail)
                .HasMaxLength(50)
                .HasColumnName("strUserEmail");
            entity.Property(e => e.StrUserFullName)
                .HasMaxLength(50)
                .HasColumnName("strUserFullName");
            entity.Property(e => e.StrUserMobileNo)
                .HasMaxLength(11)
                .HasColumnName("strUserMobileNo");
            entity.Property(e => e.StrUserName)
                .HasMaxLength(20)
                .HasColumnName("strUserName");
            entity.Property(e => e.StrUserPassword).HasColumnName("strUserPassword");
        });

        modelBuilder.Entity<TblUserInfoLog>(entity =>
        {
            entity.HasKey(e => e.IntUserLogId);

            entity.ToTable("tblUserInfoLog");

            entity.Property(e => e.IntUserLogId).HasColumnName("intUserLogId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteDateOfJoining)
                .HasColumnType("datetime")
                .HasColumnName("dteDateOfJoining");
            entity.Property(e => e.DteDob)
                .HasColumnType("datetime")
                .HasColumnName("dteDOB");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntDepartmentId).HasColumnName("intDepartmentId");
            entity.Property(e => e.IntDesignationId).HasColumnName("intDesignationId");
            entity.Property(e => e.IntNatureOfEmploymentId).HasColumnName("intNatureOfEmploymentId");
            entity.Property(e => e.IntReportingToId).HasColumnName("intReportingToId");
            entity.Property(e => e.IntSectionId).HasColumnName("intSectionId");
            entity.Property(e => e.IntSubSectionId).HasColumnName("intSubSectionId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IntUserDivisionId).HasColumnName("intUserDivisionId");
            entity.Property(e => e.IntUserId).HasColumnName("intUserId");
            entity.Property(e => e.IntUserPositionId).HasColumnName("intUserPositionId");
            entity.Property(e => e.IntUserRoleId).HasColumnName("intUserRoleId");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.IsStatus)
                .HasDefaultValue(true)
                .HasColumnName("isStatus");
            entity.Property(e => e.StrEmployeeId)
                .HasMaxLength(50)
                .HasColumnName("strEmployeeId");
            entity.Property(e => e.StrGender)
                .HasMaxLength(10)
                .HasColumnName("strGender");
            entity.Property(e => e.StrPhotoPath).HasColumnName("strPhotoPath");
            entity.Property(e => e.StrPresentAddress)
                .HasMaxLength(255)
                .HasColumnName("strPresentAddress");
            entity.Property(e => e.StrUserEmail)
                .HasMaxLength(50)
                .HasColumnName("strUserEmail");
            entity.Property(e => e.StrUserFullName)
                .HasMaxLength(50)
                .HasColumnName("strUserFullName");
            entity.Property(e => e.StrUserMobileNo)
                .HasMaxLength(11)
                .HasColumnName("strUserMobileNo");
            entity.Property(e => e.StrUserName)
                .HasMaxLength(20)
                .HasColumnName("strUserName");
            entity.Property(e => e.StrUserPassword).HasColumnName("strUserPassword");
        });

        modelBuilder.Entity<TblUserLogs>(entity =>
        {
            entity.HasKey(e => e.IntLogId).HasName("PK__tblUserL__A6C74794ABE87C80");

            entity.ToTable("tblUserLogs");

            entity.Property(e => e.IntLogId).HasColumnName("intLogId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.IntUserId).HasColumnName("intUserId");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrActionType)
                .HasMaxLength(255)
                .HasColumnName("strActionType");
            entity.Property(e => e.StrJsonPayload).HasColumnName("strJsonPayload");
            entity.Property(e => e.StrMessage)
                .HasMaxLength(255)
                .HasColumnName("strMessage");
        });

        modelBuilder.Entity<TblUserMenuPermission>(entity =>
        {
            entity.HasKey(e => e.IntUserMenuPermissionId);

            entity.ToTable("tblUserMenuPermission");

            entity.Property(e => e.IntUserMenuPermissionId).HasColumnName("intUserMenuPermissionId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntNavigationItemId).HasColumnName("intNavigationItemId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IntUserId).HasColumnName("intUserId");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.IsCreate)
                .HasDefaultValue(false)
                .HasColumnName("isCreate");
            entity.Property(e => e.IsDelete)
                .HasDefaultValue(false)
                .HasColumnName("isDelete");
            entity.Property(e => e.IsRead)
                .HasDefaultValue(false)
                .HasColumnName("isRead");
            entity.Property(e => e.IsStatus)
                .HasDefaultValue(true)
                .HasColumnName("isStatus");
            entity.Property(e => e.IsUpdate)
                .HasDefaultValue(false)
                .HasColumnName("isUpdate");
        });

        modelBuilder.Entity<TblUserToken>(entity =>
        {
            entity.HasKey(e => e.IntUserTokenId);

            entity.ToTable("tblUserToken");

            entity.Property(e => e.IntUserTokenId).HasColumnName("intUserTokenId");
            entity.Property(e => e.DteCurrentTime)
                .HasColumnType("datetime")
                .HasColumnName("dteCurrentTime");
            entity.Property(e => e.DteExpirationTime)
                .HasColumnType("datetime")
                .HasColumnName("dteExpirationTime");
            entity.Property(e => e.IntUserId).HasColumnName("intUserId");
            entity.Property(e => e.StrDeviceId).HasMaxLength(100);
            entity.Property(e => e.StrIpAddress)
                .HasMaxLength(100)
                .HasColumnName("strIpAddress");
            entity.Property(e => e.StrJwtToken)
                .HasMaxLength(500)
                .HasColumnName("strJwtToken ");
        });

        modelBuilder.Entity<TblVendSuppProduct>(entity =>
        {
            entity.HasKey(e => e.IntVendorProductId).HasName("PK__TblVendS__ABB411634C3BD44A");

            entity.ToTable("TblVendSuppProduct", "pro");

            entity.Property(e => e.IntVendorProductId).HasColumnName("intVendorProductId");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IntProductId).HasColumnName("intProductID");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.StrVendorProductName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("strVendorProductName");
            entity.Property(e => e.StrVendorSuplierCode)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("strVendorSuplierCode");
            entity.Property(e => e.UpdateDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<TblVendSupplItemCetagory>(entity =>
        {
            entity.HasKey(e => e.IntVendorItemCategoryId).HasName("PK__TblVendS__FF759C343198D4F9");

            entity.ToTable("TblVendSupplItemCetagory", "pro");

            entity.Property(e => e.IntVendorItemCategoryId).HasColumnName("intVendorItemCategoryId");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IntItemCategoryId).HasColumnName("intItemCategoryID");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.StrVendorItemCategoryName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("strVendorItemCategoryName");
            entity.Property(e => e.StrVendorSuplierCode)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("strVendorSuplierCode");
            entity.Property(e => e.UpdateDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<TblVendSupplItemGroup>(entity =>
        {
            entity.HasKey(e => e.IntVendorItemGroupId).HasName("PK__TblVendS__F8BF734F1A621682");

            entity.ToTable("TblVendSupplItemGroup", "pro");

            entity.Property(e => e.IntVendorItemGroupId).HasColumnName("intVendorItemGroupId");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IntItemGroupId).HasColumnName("intItemGroupID");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.StrVendorItemGroupName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("strVendorItemGroupName");
            entity.Property(e => e.StrVendorSuplierCode)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("strVendorSuplierCode");
            entity.Property(e => e.UpdateDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<TblVendorFlowInstance>(entity =>
        {
            entity.HasKey(e => e.IntFlowInstanceId);

            entity.ToTable("TblVendorFlowInstance", "pro");

            entity.Property(e => e.IntFlowInstanceId).HasColumnName("intFlowInstanceId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntCurrentStepId).HasColumnName("intCurrentStepId");
            entity.Property(e => e.IntFlowHeaderId).HasColumnName("intFlowHeaderId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IntVendorBufferId).HasColumnName("intVendorBufferId");
            entity.Property(e => e.StrStatus).HasColumnName("strStatus");
            entity.Property(e => e.StrVendorCode)
                .HasMaxLength(50)
                .HasColumnName("strVendorCode");
        });

        modelBuilder.Entity<TblVendorFlowInstanceHistory>(entity =>
        {
            entity.HasKey(e => e.IntFlowInstanceHistoryId).HasName("PK__TblVendo__2B13EF6106DB36B0");

            entity.ToTable("TblVendorFlowInstanceHistory", "pro");

            entity.Property(e => e.IntFlowInstanceHistoryId).HasColumnName("intFlowInstanceHistoryId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntFlowInstanceId).HasColumnName("intFlowInstanceId");
            entity.Property(e => e.IntFlowStepId).HasColumnName("intFlowStepId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.StrAction).HasColumnName("strAction");
            entity.Property(e => e.StrActionType)
                .HasMaxLength(50)
                .HasColumnName("strActionType");
            entity.Property(e => e.StrComments).HasColumnName("strComments");
            entity.Property(e => e.StrNextAction).HasColumnName("strNextAction");
            entity.Property(e => e.StrVendorCode)
                .HasMaxLength(50)
                .HasColumnName("strVendorCode");
        });

        modelBuilder.Entity<TblVendorSupItemMaster>(entity =>
        {
            entity.HasKey(e => e.IntVendorItemMasterId).HasName("PK__TblVendo__7D6994397F5EB262");

            entity.ToTable("TblVendorSupItemMaster", "pro");

            entity.Property(e => e.IntVendorItemMasterId).HasColumnName("intVendorItemMasterId");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.StrVendorItemMasterName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("strVendorItemMasterName");
            entity.Property(e => e.StrVendorSuplierCode)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("strVendorSuplierCode");
            entity.Property(e => e.UpdateDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<TblVendorSupplier>(entity =>
        {
            entity.HasKey(e => e.IntId).HasName("PK__TblVendo__3214EC0716531AD7");

            entity.ToTable("TblVendorSupplier", "pro");

            entity.Property(e => e.IntId).HasColumnName("intId");
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.IntBusinessType).HasColumnName("intBusinessType");
            entity.Property(e => e.IntBusinessUnit).HasColumnName("intBusinessUnit");
            entity.Property(e => e.IntMarketPlace).HasColumnName("intMarketPlace");
            entity.Property(e => e.IntProcurementFor).HasColumnName("intProcurementFor");
            entity.Property(e => e.StrAddress)
                .HasMaxLength(255)
                .HasColumnName("strAddress");
            entity.Property(e => e.StrBankDetail)
                .HasMaxLength(255)
                .HasColumnName("strBankDetail");
            entity.Property(e => e.StrBusiOwnerEmail)
                .HasMaxLength(255)
                .HasColumnName("strBusiOwnerEmail");
            entity.Property(e => e.StrBusiOwnerName)
                .HasMaxLength(255)
                .HasColumnName("strBusiOwnerName");
            entity.Property(e => e.StrBusiOwnerPhoneNumber)
                .HasMaxLength(50)
                .HasColumnName("strBusiOwnerPhoneNumber");
            entity.Property(e => e.StrBusinessName)
                .HasMaxLength(255)
                .HasColumnName("strBusinessName");
            entity.Property(e => e.StrContractOrAgreementNo)
                .HasMaxLength(255)
                .HasColumnName("strContractOrAgreementNo");
            entity.Property(e => e.StrEmail)
                .HasMaxLength(255)
                .HasColumnName("strEmail");
            entity.Property(e => e.StrPhoneNumber)
                .HasMaxLength(50)
                .HasColumnName("strPhoneNumber");
            entity.Property(e => e.StrServiceLength)
                .HasMaxLength(255)
                .HasColumnName("strServiceLength");
            entity.Property(e => e.StrTaxInfo)
                .HasMaxLength(255)
                .HasColumnName("strTaxInfo");
            entity.Property(e => e.StrTradeLicence)
                .HasMaxLength(255)
                .HasColumnName("strTradeLicence");
            entity.Property(e => e.StrVatInfo)
                .HasMaxLength(255)
                .HasColumnName("strVatInfo");
            entity.Property(e => e.StrVendorCode)
                .HasMaxLength(255)
                .HasColumnName("strVendorCode");
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<TblVendorSupplierFile>(entity =>
        {
            entity.HasKey(e => e.IntFileId).HasName("PK__TblVendo__6F0F98BF8535A0CC");

            entity.ToTable("TblVendorSupplierFile", "pro");

            entity.Property(e => e.IntFileId).HasColumnName("intFileId");
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.StrFileName)
                .HasMaxLength(255)
                .HasColumnName("strFileName");
            entity.Property(e => e.StrFilePath)
                .HasMaxLength(250)
                .HasColumnName("strFilePath");
            entity.Property(e => e.StrVendorCode)
                .HasMaxLength(250)
                .HasColumnName("strVendorCode");
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<TblVolume>(entity =>
        {
            entity.HasKey(e => e.IntVolumeId);

            entity.ToTable("tblVolume", "rnd");

            entity.Property(e => e.IntVolumeId).HasColumnName("intVolumeId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrVolumeCode)
                .HasMaxLength(10)
                .HasColumnName("strVolumeCode");
            entity.Property(e => e.StrVolumeName)
                .HasMaxLength(50)
                .HasColumnName("strVolumeName");
        });

        modelBuilder.Entity<TblVolumeLog>(entity =>
        {
            entity.HasKey(e => e.IntVolumeLogId).HasName("PK_tblVoumeLog");

            entity.ToTable("tblVolumeLog", "rnd");

            entity.Property(e => e.IntVolumeLogId).HasColumnName("intVolumeLogId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IntVolumeId).HasColumnName("intVolumeId");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrVolumeCode)
                .HasMaxLength(10)
                .HasColumnName("strVolumeCode");
            entity.Property(e => e.StrVolumeName)
                .HasMaxLength(50)
                .HasColumnName("strVolumeName");
        });

        modelBuilder.Entity<TblWorkOrderSubTask>(entity =>
        {
            entity.HasKey(e => e.IntWorkOrderSubTaskId);

            entity.ToTable("tblWorkOrderSubTask", "rnd");

            entity.Property(e => e.IntWorkOrderSubTaskId).HasColumnName("intWorkOrderSubTaskId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteSubTaskEndTime)
                .HasColumnType("datetime")
                .HasColumnName("dteSubTaskEndTime");
            entity.Property(e => e.DteSubTaskStartTime)
                .HasColumnType("datetime")
                .HasColumnName("dteSubTaskStartTime");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBookPlanHeaderId).HasColumnName("intBookPlanHeaderId");
            entity.Property(e => e.IntBookPlanRowId).HasColumnName("intBookPlanRowId");
            entity.Property(e => e.IntBookPlanSubTaskId).HasColumnName("intBookPlanSubTaskId");
            entity.Property(e => e.IntBookPlanTaskId).HasColumnName("intBookPlanTaskId");
            entity.Property(e => e.IntBookPlanUnitId).HasColumnName("intBookPlanUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsAccept)
                .HasDefaultValue(false)
                .HasColumnName("isAccept");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.IsBillGenerate)
                .HasDefaultValue(false)
                .HasColumnName("isBillGenerate");
            entity.Property(e => e.IsDone)
                .HasDefaultValue(false)
                .HasColumnName("isDone");
            entity.Property(e => e.IsPause)
                .HasDefaultValue(false)
                .HasColumnName("isPause");
            entity.Property(e => e.IsStatus)
                .HasDefaultValue(true)
                .HasColumnName("isStatus");
            entity.Property(e => e.NumAssignAmount)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numAssignAmount");
            entity.Property(e => e.NumReceivedAmount)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numReceivedAmount");
            entity.Property(e => e.StrBookCode)
                .HasMaxLength(50)
                .HasColumnName("strBookCode");
            entity.Property(e => e.StrComment)
                .HasMaxLength(250)
                .HasColumnName("strComment");
            entity.Property(e => e.StrCurrentStatus)
                .HasMaxLength(50)
                .HasColumnName("strCurrentStatus");
            entity.Property(e => e.StrWorkOrderNo)
                .HasMaxLength(50)
                .HasColumnName("strWorkOrderNo");
        });

        modelBuilder.Entity<TblWorkOrderSubTaskLog>(entity =>
        {
            entity.HasKey(e => e.IntWorkOrderSubTaskLogId);

            entity.ToTable("tblWorkOrderSubTaskLog", "rnd");

            entity.Property(e => e.IntWorkOrderSubTaskLogId).HasColumnName("intWorkOrderSubTaskLogId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBookPlanHeaderId).HasColumnName("intBookPlanHeaderId");
            entity.Property(e => e.IntBookPlanRowId).HasColumnName("intBookPlanRowId");
            entity.Property(e => e.IntBookPlanSubTaskId).HasColumnName("intBookPlanSubTaskId");
            entity.Property(e => e.IntBookPlanTaskId).HasColumnName("intBookPlanTaskId");
            entity.Property(e => e.IntBookPlanUnitId).HasColumnName("intBookPlanUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IntWorkOrderSubTaskId).HasColumnName("intWorkOrderSubTaskId");
            entity.Property(e => e.IsAccept)
                .HasDefaultValue(false)
                .HasColumnName("isAccept");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.IsBillGenerate)
                .HasDefaultValue(false)
                .HasColumnName("isBillGenerate");
            entity.Property(e => e.IsDone)
                .HasDefaultValue(false)
                .HasColumnName("isDone");
            entity.Property(e => e.IsPause)
                .HasDefaultValue(false)
                .HasColumnName("isPause");
            entity.Property(e => e.IsStatus)
                .HasDefaultValue(true)
                .HasColumnName("isStatus");
            entity.Property(e => e.NumAssignAmount)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numAssignAmount");
            entity.Property(e => e.NumReceivedAmount)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numReceivedAmount");
            entity.Property(e => e.StrActionType)
                .HasMaxLength(50)
                .HasColumnName("strActionType");
            entity.Property(e => e.StrBookCode)
                .HasMaxLength(50)
                .HasColumnName("strBookCode");
            entity.Property(e => e.StrCurrentStatus)
                .HasMaxLength(50)
                .HasColumnName("strCurrentStatus");
            entity.Property(e => e.StrPauseReason)
                .HasMaxLength(255)
                .HasColumnName("strPauseReason");
            entity.Property(e => e.StrWorkOrderNo)
                .HasMaxLength(50)
                .HasColumnName("strWorkOrderNo");
        });

        modelBuilder.Entity<TblWriterBillGeneration>(entity =>
        {
            entity.HasKey(e => e.IntWriterBillGenerationId);

            entity.ToTable("tblWriterBillGeneration", "rnd");

            entity.Property(e => e.IntWriterBillGenerationId).HasColumnName("intWriterBillGenerationId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IntWriterUserId).HasColumnName("intWriterUserId");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.NumAcceptedWork)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numAcceptedWork");
            entity.Property(e => e.NumAdvisedAmount)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numAdvisedAmount");
            entity.Property(e => e.NumBillAmountMax)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numBillAmountMax");
            entity.Property(e => e.NumBillAmountMin)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numBillAmountMin");
            entity.Property(e => e.StrBookCode)
                .HasMaxLength(50)
                .HasColumnName("strBookCode");
            entity.Property(e => e.StrComment)
                .HasMaxLength(255)
                .HasColumnName("strComment");
            entity.Property(e => e.StrWorkOrderNo)
                .HasMaxLength(50)
                .HasColumnName("strWorkOrderNo");
            entity.Property(e => e.StrWriterBillGenerationNo)
                .HasMaxLength(50)
                .HasColumnName("strWriterBillGenerationNo");
        });

        modelBuilder.Entity<TblWriterBillGenerationLog>(entity =>
        {
            entity.HasKey(e => e.IntWriterBillGenerationLogId);

            entity.ToTable("tblWriterBillGenerationLog", "rnd");

            entity.Property(e => e.IntWriterBillGenerationLogId).HasColumnName("intWriterBillGenerationLogId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IntWriterBillGenerationId).HasColumnName("intWriterBillGenerationId");
            entity.Property(e => e.IntWriterUserId).HasColumnName("intWriterUserId");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.NumAcceptedWork)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numAcceptedWork");
            entity.Property(e => e.NumAdvisedAmount)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numAdvisedAmount");
            entity.Property(e => e.NumBillAmountMax)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numBillAmountMax");
            entity.Property(e => e.NumBillAmountMin)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numBillAmountMin");
            entity.Property(e => e.StrBookCode)
                .HasMaxLength(50)
                .HasColumnName("strBookCode");
            entity.Property(e => e.StrComment)
                .HasMaxLength(255)
                .HasColumnName("strComment");
            entity.Property(e => e.StrWorkOrderNo)
                .HasMaxLength(50)
                .HasColumnName("strWorkOrderNo");
            entity.Property(e => e.StrWriterBillGenerationNo)
                .HasMaxLength(50)
                .HasColumnName("strWriterBillGenerationNo");
        });

        modelBuilder.Entity<TblWriterPaymentFlow>(entity =>
        {
            entity.HasKey(e => e.IntWriterPaymentFlowId).HasName("PK__tblWrite__002449BF46ADD577");

            entity.ToTable("tblWriterPaymentFlow", "rnd");

            entity.Property(e => e.IntWriterPaymentFlowId).HasColumnName("intWriterPaymentFlowId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntCurrentStepId).HasColumnName("intCurrentStepId");
            entity.Property(e => e.IntFlowHeaderId).HasColumnName("intFlowHeaderId");
            entity.Property(e => e.IntSubjectId).HasColumnName("intSubjectId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IntUserBankId).HasColumnName("intUserBankId");
            entity.Property(e => e.IntWriterUserId).HasColumnName("intWriterUserId");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.NumApprovedAmount)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numApprovedAmount");
            entity.Property(e => e.NumProposedAmount)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numProposedAmount");
            entity.Property(e => e.StrBookCode)
                .HasMaxLength(50)
                .HasColumnName("strBookCode");
            entity.Property(e => e.StrComment)
                .HasMaxLength(255)
                .HasColumnName("strComment");
            entity.Property(e => e.StrStatus)
                .HasMaxLength(50)
                .HasColumnName("strStatus");
            entity.Property(e => e.StrWriterPaymentRequestNo)
                .HasMaxLength(50)
                .HasColumnName("strWriterPaymentRequestNo");
        });

        modelBuilder.Entity<TblWriterPaymentFlowHistory>(entity =>
        {
            entity.HasKey(e => e.IntWriterPaymentFlowHistoryId).HasName("PK__tblWrite__E533DC464E752D4E");

            entity.ToTable("tblWriterPaymentFlowHistory", "rnd");

            entity.Property(e => e.IntWriterPaymentFlowHistoryId).HasColumnName("intWriterPaymentFlowHistoryId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntFlowStepId).HasColumnName("intFlowStepId");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IntWriterPaymentFlowId).HasColumnName("intWriterPaymentFlowId");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.StrAction)
                .HasMaxLength(50)
                .HasColumnName("strAction");
            entity.Property(e => e.StrActionType)
                .HasMaxLength(50)
                .HasColumnName("strActionType");
            entity.Property(e => e.StrComment)
                .HasMaxLength(255)
                .HasColumnName("strComment");
            entity.Property(e => e.StrNextAction)
                .HasMaxLength(50)
                .HasColumnName("strNextAction");
        });

        modelBuilder.Entity<TblWriterTransaction>(entity =>
        {
            entity.HasKey(e => e.IntWriterTransactionId).HasName("PK__tblWrite__BC86242716376E5A");

            entity.ToTable("tblWriterTransaction", "rnd");

            entity.Property(e => e.IntWriterTransactionId).HasColumnName("intWriterTransactionId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteTransactionDate)
                .HasColumnType("datetime")
                .HasColumnName("dteTransactionDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IntWriterId).HasColumnName("intWriterId");
            entity.Property(e => e.IsActive).HasColumnName("isActive");
            entity.Property(e => e.NumBillAmount)
                .HasDefaultValue(0m)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numBillAmount");
            entity.Property(e => e.NumPaymentAmount)
                .HasDefaultValue(0m)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numPaymentAmount");
            entity.Property(e => e.StrDescription)
                .HasMaxLength(255)
                .HasColumnName("strDescription");
            entity.Property(e => e.StrTransactionType)
                .HasMaxLength(10)
                .HasColumnName("strTransactionType");
            entity.Property(e => e.StrWriterBillNo)
                .HasMaxLength(50)
                .HasColumnName("strWriterBillNo");
            entity.Property(e => e.StrWriterTransactionNo)
                .HasMaxLength(50)
                .HasColumnName("strWriterTransactionNo");
        });

        modelBuilder.Entity<TblWriterTransactionLog>(entity =>
        {
            entity.HasKey(e => e.IntWriterTransactionLogId);

            entity.ToTable("tblWriterTransactionLog", "rnd");

            entity.Property(e => e.IntWriterTransactionLogId).HasColumnName("intWriterTransactionLogId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteTransactionDate)
                .HasColumnType("datetime")
                .HasColumnName("dteTransactionDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IntWriterId).HasColumnName("intWriterId");
            entity.Property(e => e.IntWriterTransactionId).HasColumnName("intWriterTransactionId");
            entity.Property(e => e.IsActive).HasColumnName("isActive");
            entity.Property(e => e.NumBillAmount)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numBillAmount");
            entity.Property(e => e.NumPaymentAmount)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numPaymentAmount");
            entity.Property(e => e.StrDescription)
                .HasMaxLength(255)
                .HasColumnName("strDescription");
            entity.Property(e => e.StrTransactionType)
                .HasMaxLength(10)
                .HasColumnName("strTransactionType");
            entity.Property(e => e.StrWriterBillNo)
                .HasMaxLength(50)
                .HasColumnName("strWriterBillNo");
            entity.Property(e => e.StrWriterTransactionNo)
                .HasMaxLength(50)
                .HasColumnName("strWriterTransactionNo");
        });

        modelBuilder.Entity<TblWriterTransactionSummary>(entity =>
        {
            entity.HasKey(e => new { e.IntWriterId, e.DteMonthYear }).HasName("PK__tblWrite__A3A57F0323E9A651");

            entity.ToTable("tblWriterTransactionSummary", "rnd");

            entity.Property(e => e.IntWriterId).HasColumnName("intWriterId");
            entity.Property(e => e.DteMonthYear).HasColumnName("dteMonthYear");
            entity.Property(e => e.DteCreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteLastPaymentDate)
                .HasColumnType("datetime")
                .HasColumnName("dteLastPaymentDate");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.NumLastPaymentAmount)
                .HasDefaultValue(0m)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numLastPaymentAmount");
            entity.Property(e => e.NumTotalBalance)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numTotalBalance");
            entity.Property(e => e.NumTotalGeneratedBalance)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numTotalGeneratedBalance");
            entity.Property(e => e.NumTotalPaymentAmount)
                .HasColumnType("numeric(18, 6)")
                .HasColumnName("numTotalPaymentAmount");
        });

        modelBuilder.Entity<TblYear>(entity =>
        {
            entity.HasKey(e => e.IntYearId);

            entity.ToTable("tblYear", "rnd");

            entity.Property(e => e.IntYearId).HasColumnName("intYearId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrYearNameBangla)
                .HasMaxLength(50)
                .HasColumnName("strYearNameBangla");
            entity.Property(e => e.StrYearNameEnglish)
                .HasMaxLength(50)
                .HasColumnName("strYearNameEnglish");
        });

        modelBuilder.Entity<TblYearLog>(entity =>
        {
            entity.HasKey(e => e.IntYearLogId);

            entity.ToTable("tblYearLog", "rnd");

            entity.Property(e => e.IntYearLogId).HasColumnName("intYearLogId");
            entity.Property(e => e.DteCreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("dteCreatedDate");
            entity.Property(e => e.DteUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dteUpdatedDate");
            entity.Property(e => e.IntBusinessUnitId).HasColumnName("intBusinessUnitId");
            entity.Property(e => e.IntCreatedBy).HasColumnName("intCreatedBy");
            entity.Property(e => e.IntUpdatedBy).HasColumnName("intUpdatedBy");
            entity.Property(e => e.IntYearId).HasColumnName("intYearId");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.StrYearNameBangla)
                .HasMaxLength(50)
                .HasColumnName("strYearNameBangla");
            entity.Property(e => e.StrYearNameEnglish)
                .HasMaxLength(50)
                .HasColumnName("strYearNameEnglish");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
