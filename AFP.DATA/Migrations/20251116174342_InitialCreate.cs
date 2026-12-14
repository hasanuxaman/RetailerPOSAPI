using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AFP.DATA.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "rnd");

            migrationBuilder.EnsureSchema(
                name: "pro");

            migrationBuilder.EnsureSchema(
                name: "cst");

            migrationBuilder.CreateTable(
                name: "tblAdjustmentFlow",
                schema: "rnd",
                columns: table => new
                {
                    intAdjustmentFlowId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intFlowHeaderId = table.Column<long>(type: "bigint", nullable: false),
                    intCurrentStepId = table.Column<long>(type: "bigint", nullable: false),
                    strStatus = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intAdjustmentId = table.Column<long>(type: "bigint", nullable: false),
                    strAdjustmentType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: false),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: false),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsCancel = table.Column<bool>(type: "bit", nullable: false),
                    IsComplete = table.Column<bool>(type: "bit", nullable: false),
                    strComment = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblAdjustmentFlow", x => x.intAdjustmentFlowId);
                });

            migrationBuilder.CreateTable(
                name: "tblAdjustmentFlowHistory",
                schema: "rnd",
                columns: table => new
                {
                    intAdjustmentFlowHistoryId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intAdjustmentFlowId = table.Column<long>(type: "bigint", nullable: false),
                    intFlowStepId = table.Column<long>(type: "bigint", nullable: false),
                    strAction = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    strNextAction = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    strActionType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    strComment = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: false),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: false),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsCancel = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblAdjustmentFlowHistory", x => x.intAdjustmentFlowHistoryId);
                });

            migrationBuilder.CreateTable(
                name: "tblAdjustmentValue",
                schema: "rnd",
                columns: table => new
                {
                    intAdjustmentValueId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intAdjustmentFlowId = table.Column<long>(type: "bigint", nullable: false),
                    strAdjustmentKey = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    strAdjustmentValue = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: false),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: false),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblAdjustmentValue", x => x.intAdjustmentValueId);
                });

            migrationBuilder.CreateTable(
                name: "tblAgreementDetailsRow",
                schema: "rnd",
                columns: table => new
                {
                    intAgreementDetailsRowId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intAgreementHeaderId = table.Column<long>(type: "bigint", nullable: false),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: false),
                    intRnDSectionId = table.Column<long>(type: "bigint", nullable: false),
                    intBookClassId = table.Column<long>(type: "bigint", nullable: false),
                    intBookCategoryId = table.Column<long>(type: "bigint", nullable: false),
                    intBookTypeId = table.Column<long>(type: "bigint", nullable: false),
                    intBookPlanSubTaskId = table.Column<long>(type: "bigint", nullable: false),
                    numMinAmount = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numMaxAmount = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numFlexibility = table.Column<decimal>(type: "numeric(18,6)", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    isStatus = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    strAgreementRuleId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__tblAgree__FD018964E210518A", x => x.intAgreementDetailsRowId);
                });

            migrationBuilder.CreateTable(
                name: "tblAgreementHeader",
                schema: "rnd",
                columns: table => new
                {
                    intAgreementHeaderId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strAgreementId = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    strAgreementDescription = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    isStatus = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    strAgreemenName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblAgreementHeader", x => x.intAgreementHeaderId);
                });

            migrationBuilder.CreateTable(
                name: "tblAgreementUserRow",
                schema: "rnd",
                columns: table => new
                {
                    intAgreementUserRowId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intUserId = table.Column<long>(type: "bigint", nullable: false),
                    intAgreementHeaderId = table.Column<long>(type: "bigint", nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    isStatus = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblAgreementUserRow", x => x.intAgreementUserRowId);
                });

            migrationBuilder.CreateTable(
                name: "tblApiHit",
                columns: table => new
                {
                    intApiHitId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strPath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    intHitCount = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__tblApiHi__1A8C85EFA1D4B5AD", x => x.intApiHitId);
                });

            migrationBuilder.CreateTable(
                name: "TblApprovedVendorSuppliers",
                schema: "pro",
                columns: table => new
                {
                    intId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IsVendor = table.Column<bool>(type: "bit", nullable: false),
                    IsSupplier = table.Column<bool>(type: "bit", nullable: false),
                    intBusinessUnit = table.Column<int>(type: "int", nullable: false),
                    strBusinessName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    strVendorCode = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    intBusinessType = table.Column<int>(type: "int", nullable: false),
                    intMarketPlace = table.Column<int>(type: "int", nullable: false),
                    strAddress = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    strPhoneNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    strEmail = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    strBankDetail = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    strTaxInfo = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    strVatInfo = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    strServiceLength = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    strContractOrAgreementNo = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    strTradeLicence = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    intProcurementFor = table.Column<int>(type: "int", nullable: false),
                    strBusiOwnerName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    strBusiOwnerPhoneNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    strBusiOwnerEmail = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    CreateBy = table.Column<int>(type: "int", nullable: false),
                    UpdateBy = table.Column<int>(type: "int", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    isStatus = table.Column<bool>(type: "bit", nullable: false),
                    isActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblApprovedVendorSuppliers", x => x.intId);
                });

            migrationBuilder.CreateTable(
                name: "tblBankInfo",
                columns: table => new
                {
                    intBankId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strBankFullName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    strBankCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    strBankSWIFTCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    strBankRoutingNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    strBankHeadOfficeAddress = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    strBankContactNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    strBankEmail = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblBankInfo", x => x.intBankId);
                });

            migrationBuilder.CreateTable(
                name: "tblBankInfoLog",
                columns: table => new
                {
                    intBankLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intBankId = table.Column<long>(type: "bigint", nullable: false),
                    strBankFullName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    strBankCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    strBankSWIFTCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    strBankRoutingNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    strBankHeadOfficeAddress = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    strBankContactNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    strBankEmail = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblBankInfoLog", x => x.intBankLogId);
                });

            migrationBuilder.CreateTable(
                name: "tblBasicInfo",
                schema: "cst",
                columns: table => new
                {
                    intBasicInfoId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strBookcode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intQuantity = table.Column<long>(type: "bigint", nullable: false),
                    numFormaBlackColor = table.Column<decimal>(type: "numeric(18,6)", nullable: true, defaultValue: 0m),
                    numFormaOneColor = table.Column<decimal>(type: "numeric(18,6)", nullable: true, defaultValue: 0m),
                    numFormaTwoColor = table.Column<decimal>(type: "numeric(18,6)", nullable: true, defaultValue: 0m),
                    numFormaThreeColor = table.Column<decimal>(type: "numeric(18,6)", nullable: true, defaultValue: 0m),
                    numFormaFourColor = table.Column<decimal>(type: "numeric(18,6)", nullable: true, defaultValue: 0m),
                    numFormaTotalColor = table.Column<decimal>(type: "numeric(18,6)", nullable: true, defaultValue: 0m),
                    numInnerBlackColor = table.Column<decimal>(type: "numeric(18,6)", nullable: true, defaultValue: 0m),
                    numInnerOneColor = table.Column<decimal>(type: "numeric(18,6)", nullable: true, defaultValue: 0m),
                    numInnerTwoColor = table.Column<decimal>(type: "numeric(18,6)", nullable: true, defaultValue: 0m),
                    numInnerThreeColor = table.Column<decimal>(type: "numeric(18,6)", nullable: true, defaultValue: 0m),
                    numInnerFourColor = table.Column<decimal>(type: "numeric(18,6)", nullable: true, defaultValue: 0m),
                    numInnerTotalColor = table.Column<decimal>(type: "numeric(18,6)", nullable: true, defaultValue: 0m),
                    numPostaniBlackColor = table.Column<decimal>(type: "numeric(18,6)", nullable: true, defaultValue: 0m),
                    numPostaniOneColor = table.Column<decimal>(type: "numeric(18,6)", nullable: true, defaultValue: 0m),
                    numPostaniTwoColor = table.Column<decimal>(type: "numeric(18,6)", nullable: true, defaultValue: 0m),
                    numPostaniThreeColor = table.Column<decimal>(type: "numeric(18,6)", nullable: true, defaultValue: 0m),
                    numPostaniFourColor = table.Column<decimal>(type: "numeric(18,6)", nullable: true, defaultValue: 0m),
                    numPostaniTotalColor = table.Column<decimal>(type: "numeric(18,6)", nullable: true, defaultValue: 0m),
                    PaperWastage = table.Column<decimal>(type: "numeric(18,6)", nullable: true, defaultValue: 0m),
                    SalesReturn = table.Column<decimal>(type: "numeric(18,6)", nullable: true, defaultValue: 0m),
                    TotalForma = table.Column<decimal>(type: "numeric(18,6)", nullable: true, defaultValue: 0m),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__tblBasic__F10E74A4E7E49EA2", x => x.intBasicInfoId);
                });

            migrationBuilder.CreateTable(
                name: "TblBillFlowInstance",
                schema: "pro",
                columns: table => new
                {
                    intFlowInstanceId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strBillCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intFlowHeaderId = table.Column<long>(type: "bigint", nullable: false),
                    intCurrentStepId = table.Column<long>(type: "bigint", nullable: false),
                    strStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: false),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: false),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    IsCancel = table.Column<bool>(type: "bit", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsComplete = table.Column<bool>(type: "bit", nullable: true),
                    intBillbufferId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblBillFlowInstance", x => x.intFlowInstanceId);
                });

            migrationBuilder.CreateTable(
                name: "TblBillFlowInstanceHistory",
                schema: "pro",
                columns: table => new
                {
                    intFlowInstanceHistoryId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intFlowInstanceId = table.Column<long>(type: "bigint", nullable: false),
                    strBillCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intFlowStepId = table.Column<long>(type: "bigint", nullable: false),
                    strAction = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    strActionType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    strComments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: false),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    IsCancel = table.Column<bool>(type: "bit", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    strNextAction = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblBillFlowInstanceHistory", x => x.intFlowInstanceHistoryId);
                });

            migrationBuilder.CreateTable(
                name: "tblBillGenerationFlow",
                schema: "rnd",
                columns: table => new
                {
                    intBillGenerationFlowId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intFlowHeaderId = table.Column<long>(type: "bigint", nullable: false),
                    intCurrentStepId = table.Column<long>(type: "bigint", nullable: false),
                    strStatus = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: false),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsCancel = table.Column<bool>(type: "bit", nullable: false),
                    IsComplete = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    intWorkOrderSubTaskId = table.Column<long>(type: "bigint", nullable: false),
                    strWorkOrderNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    numAcceptedWork = table.Column<decimal>(type: "numeric(18,6)", nullable: true),
                    numBillAmountMin = table.Column<decimal>(type: "numeric(18,6)", nullable: true),
                    numBillAmountMax = table.Column<decimal>(type: "numeric(18,6)", nullable: true),
                    numAdvisedAmount = table.Column<decimal>(type: "numeric(18,6)", nullable: true),
                    intWriterUserId = table.Column<long>(type: "bigint", nullable: true),
                    isBillGenerate = table.Column<bool>(type: "bit", nullable: false),
                    strComment = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    isBillStart = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblBillGenerationFlow", x => x.intBillGenerationFlowId);
                });

            migrationBuilder.CreateTable(
                name: "tblBillGenerationFlowHistory",
                schema: "rnd",
                columns: table => new
                {
                    intBillGenerationFlowHistoryId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intBillGenerationFlowId = table.Column<long>(type: "bigint", nullable: false),
                    intFlowStepId = table.Column<long>(type: "bigint", nullable: false),
                    strAction = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    strNextAction = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    strActionType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    strComment = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: false),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsCancel = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    numAdvisedAmount = table.Column<decimal>(type: "numeric(18,6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblBillGenerationFlowHistory", x => x.intBillGenerationFlowHistoryId);
                });

            migrationBuilder.CreateTable(
                name: "TblBillPaymentRequest",
                schema: "pro",
                columns: table => new
                {
                    PayReqId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PaymentRequistCode = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    VendorName = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    BillCode = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    ProposedAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    BankName = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    Comments = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    CreateBy = table.Column<int>(type: "int", nullable: true),
                    UpdateBy = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isStatus = table.Column<bool>(type: "bit", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__BillPaym__BC1ACC3EBF72F054", x => x.PayReqId);
                });

            migrationBuilder.CreateTable(
                name: "TblBillPaymentRequestApproved",
                schema: "pro",
                columns: table => new
                {
                    PayReqId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PaymentRequistCode = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    VendorName = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    BillCode = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    ProposedAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    BankName = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    Comments = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    CreateBy = table.Column<int>(type: "int", nullable: true),
                    UpdateBy = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isStatus = table.Column<bool>(type: "bit", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "tblBonusCategory",
                schema: "rnd",
                columns: table => new
                {
                    intBonusCategoryId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strBonusCategoryName = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblBonusCategory", x => x.intBonusCategoryId);
                });

            migrationBuilder.CreateTable(
                name: "tblBonusCategoryLog",
                schema: "rnd",
                columns: table => new
                {
                    intBonusCategoryLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intBonusCategoryId = table.Column<long>(type: "bigint", nullable: false),
                    strBonusCategoryName = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblBonusCategoryLog", x => x.intBonusCategoryLogId);
                });

            migrationBuilder.CreateTable(
                name: "tblBookBindingType",
                schema: "rnd",
                columns: table => new
                {
                    intBookBindingTypeId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strBookBindingTypeName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblBookBindingType", x => x.intBookBindingTypeId);
                });

            migrationBuilder.CreateTable(
                name: "tblBookBindingTypeLog",
                schema: "rnd",
                columns: table => new
                {
                    intBookBindingTypeLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intBookBindingTypeId = table.Column<long>(type: "bigint", nullable: false),
                    strBookBindingTypeName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblBookBindingTypeLog", x => x.intBookBindingTypeLogId);
                });

            migrationBuilder.CreateTable(
                name: "tblBookCategory",
                schema: "rnd",
                columns: table => new
                {
                    intBookCategoryId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strBookCategoryName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblBookCategory", x => x.intBookCategoryId);
                });

            migrationBuilder.CreateTable(
                name: "tblBookCategoryLog",
                schema: "rnd",
                columns: table => new
                {
                    intBookCategoryLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intBookCategoryId = table.Column<long>(type: "bigint", nullable: false),
                    strBookCategoryName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblBookCategoryLog", x => x.intBookCategoryLogId);
                });

            migrationBuilder.CreateTable(
                name: "tblBookClass",
                schema: "rnd",
                columns: table => new
                {
                    intBookClassId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strBookClassName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    tblBookClassSNo = table.Column<long>(type: "bigint", nullable: true),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblBookClass", x => x.intBookClassId);
                });

            migrationBuilder.CreateTable(
                name: "tblBookClassLog",
                schema: "rnd",
                columns: table => new
                {
                    intBookClassLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intBookClassId = table.Column<long>(type: "bigint", nullable: false),
                    strBookClassName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intBookClassSNo = table.Column<long>(type: "bigint", nullable: true),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblBookClassLog", x => x.intBookClassLogId);
                });

            migrationBuilder.CreateTable(
                name: "tblBookCover",
                schema: "rnd",
                columns: table => new
                {
                    intBookCoverId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strBookCoverName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    strType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    intUOMConvertion = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblBookCover", x => x.intBookCoverId);
                });

            migrationBuilder.CreateTable(
                name: "tblBookCoverLog",
                schema: "rnd",
                columns: table => new
                {
                    intBookCoverLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intBookCoverId = table.Column<long>(type: "bigint", nullable: false),
                    strBookCoverName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    strType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    intUOMConvertion = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblBookCoverLog", x => x.intBookCoverLogId);
                });

            migrationBuilder.CreateTable(
                name: "tblBookGroup",
                schema: "rnd",
                columns: table => new
                {
                    intBookGroupId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strBookGroupName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblBookGroup", x => x.intBookGroupId);
                });

            migrationBuilder.CreateTable(
                name: "tblBookGroupCode",
                schema: "cst",
                columns: table => new
                {
                    intBookGroupCodeId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strBookGroupCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    strBookCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblBookGroupCode", x => x.intBookGroupCodeId);
                });

            migrationBuilder.CreateTable(
                name: "tblBookGroupLog",
                schema: "rnd",
                columns: table => new
                {
                    intBookGroupLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intBookGroupId = table.Column<long>(type: "bigint", nullable: false),
                    strBookGroupName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblBookGroupLog", x => x.intBookGroupLogId);
                });

            migrationBuilder.CreateTable(
                name: "tblBookInfo",
                schema: "rnd",
                columns: table => new
                {
                    intBookId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strBookNameEnglish = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    strBookNameBangla = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    strBookCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    strMainBookCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    strOldBookCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: false),
                    intBookOptionId = table.Column<long>(type: "bigint", nullable: false),
                    intBookModeId = table.Column<long>(type: "bigint", nullable: false),
                    intRnDSectionId = table.Column<long>(type: "bigint", nullable: true),
                    intProjectSeriesId = table.Column<long>(type: "bigint", nullable: true),
                    intSubProjectId = table.Column<long>(type: "bigint", nullable: true),
                    intBookCategoryId = table.Column<long>(type: "bigint", nullable: false),
                    intBookClassId = table.Column<long>(type: "bigint", nullable: true),
                    intBookTypeId = table.Column<long>(type: "bigint", nullable: false),
                    intBookGroupId = table.Column<long>(type: "bigint", nullable: true),
                    intPrintColor = table.Column<long>(type: "bigint", nullable: false),
                    intEditionVersion = table.Column<long>(type: "bigint", nullable: true),
                    intEditionYearId = table.Column<long>(type: "bigint", nullable: true),
                    intExamYearId = table.Column<long>(type: "bigint", nullable: true),
                    intSubjectId = table.Column<long>(type: "bigint", nullable: true),
                    intPaperId = table.Column<long>(type: "bigint", nullable: true),
                    intVolumeId = table.Column<long>(type: "bigint", nullable: true),
                    intPartId = table.Column<long>(type: "bigint", nullable: true),
                    intBookSourceId = table.Column<long>(type: "bigint", nullable: false),
                    intBonusCategoryId = table.Column<long>(type: "bigint", nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: false),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isStatus = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    intPublisherId = table.Column<long>(type: "bigint", nullable: true),
                    intCountryId = table.Column<long>(type: "bigint", nullable: true),
                    isPasting = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
                    isProduction = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
                    isGroupBook = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
                    isStartCosting = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
                    isSingleCosting = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    isInGroupBook = table.Column<bool>(type: "bit", nullable: true, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblBookInfo", x => x.intBookId);
                });

            migrationBuilder.CreateTable(
                name: "tblBookInfoBuffer",
                schema: "rnd",
                columns: table => new
                {
                    intBookBufferId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strBookNameEnglish = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    strBookNameBangla = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    strBookCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    strMainBookCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    strOldBookCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: false),
                    intBookOptionId = table.Column<long>(type: "bigint", nullable: false),
                    intBookModeId = table.Column<long>(type: "bigint", nullable: false),
                    intRnDSectionId = table.Column<long>(type: "bigint", nullable: true),
                    intProjectSeriesId = table.Column<long>(type: "bigint", nullable: true),
                    intSubProjectId = table.Column<long>(type: "bigint", nullable: true),
                    intBookCategoryId = table.Column<long>(type: "bigint", nullable: false),
                    intBookClassId = table.Column<long>(type: "bigint", nullable: true),
                    intBookTypeId = table.Column<long>(type: "bigint", nullable: false),
                    intBookGroupId = table.Column<long>(type: "bigint", nullable: true),
                    intPrintColor = table.Column<long>(type: "bigint", nullable: false),
                    intEditionVersion = table.Column<long>(type: "bigint", nullable: true),
                    intEditionYearId = table.Column<long>(type: "bigint", nullable: true),
                    intExamYearId = table.Column<long>(type: "bigint", nullable: true),
                    intSubjectId = table.Column<long>(type: "bigint", nullable: true),
                    intPaperId = table.Column<long>(type: "bigint", nullable: true),
                    intVolumeId = table.Column<long>(type: "bigint", nullable: true),
                    intPartId = table.Column<long>(type: "bigint", nullable: true),
                    intBookSourceId = table.Column<long>(type: "bigint", nullable: false),
                    intBonusCategoryId = table.Column<long>(type: "bigint", nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: false),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isStatus = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    intPublisherId = table.Column<long>(type: "bigint", nullable: true),
                    intCountryId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__tblBookI__B1BBB3A3984F4EE7", x => x.intBookBufferId);
                });

            migrationBuilder.CreateTable(
                name: "tblBookMeasurements",
                schema: "cst",
                columns: table => new
                {
                    intBookMeasurementsId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intBasicInfoId = table.Column<long>(type: "bigint", nullable: false),
                    strBookCode = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    intPaperCategoryId = table.Column<long>(type: "bigint", nullable: false),
                    intPaperTypeId = table.Column<long>(type: "bigint", nullable: false),
                    intPaperSizeId = table.Column<long>(type: "bigint", nullable: false),
                    intPaperGSMId = table.Column<long>(type: "bigint", nullable: false),
                    intPaperSettingsId = table.Column<long>(type: "bigint", nullable: false),
                    intInnerCategoryId = table.Column<long>(type: "bigint", nullable: false),
                    intInnerTypeId = table.Column<long>(type: "bigint", nullable: false),
                    intInnerSizeId = table.Column<long>(type: "bigint", nullable: false),
                    intInnerGSMId = table.Column<long>(type: "bigint", nullable: false),
                    intInnerSettingsId = table.Column<long>(type: "bigint", nullable: false),
                    intPostaniCategoryId = table.Column<long>(type: "bigint", nullable: false),
                    intPostaniTypeId = table.Column<long>(type: "bigint", nullable: false),
                    intPostaniSizeId = table.Column<long>(type: "bigint", nullable: false),
                    intPostaniGSMId = table.Column<long>(type: "bigint", nullable: false),
                    intPostaniSettingsId = table.Column<long>(type: "bigint", nullable: false),
                    intCoverCategoryId = table.Column<long>(type: "bigint", nullable: false),
                    intCoverTypeId = table.Column<long>(type: "bigint", nullable: false),
                    intCoverSizeId = table.Column<long>(type: "bigint", nullable: false),
                    intCoverGSMId = table.Column<long>(type: "bigint", nullable: false),
                    intCoverSettingsId = table.Column<long>(type: "bigint", nullable: false),
                    intCoverBindingTypeId = table.Column<long>(type: "bigint", nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: false),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: false),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__tblBookM__4ECC4C8788E1FA97", x => x.intBookMeasurementsId);
                });

            migrationBuilder.CreateTable(
                name: "tblBookMode",
                schema: "rnd",
                columns: table => new
                {
                    intBookModeId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strBookModeName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblBookMode", x => x.intBookModeId);
                });

            migrationBuilder.CreateTable(
                name: "tblBookModeLog",
                schema: "rnd",
                columns: table => new
                {
                    intBookModeLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intBookModeId = table.Column<long>(type: "bigint", nullable: false),
                    strBookModeName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblBookModeLog", x => x.intBookModeLogId);
                });

            migrationBuilder.CreateTable(
                name: "tblBookOption",
                schema: "rnd",
                columns: table => new
                {
                    intBookOptionId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strEditionTypeName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblEditionType", x => x.intBookOptionId);
                });

            migrationBuilder.CreateTable(
                name: "tblBookOptionLog",
                schema: "rnd",
                columns: table => new
                {
                    intBookOptionLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intBookOptionId = table.Column<long>(type: "bigint", nullable: false),
                    strEditionTypeName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblEditionTypeLog", x => x.intBookOptionLogId);
                });

            migrationBuilder.CreateTable(
                name: "tblBookPageInfo",
                schema: "rnd",
                columns: table => new
                {
                    intBookPageInfoId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strBookCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    numPageInner1 = table.Column<decimal>(type: "decimal(18,6)", nullable: true),
                    numPageInner2 = table.Column<decimal>(type: "decimal(18,6)", nullable: true),
                    numPageSuggesttion = table.Column<decimal>(type: "decimal(18,6)", nullable: true),
                    numPageIndex = table.Column<decimal>(type: "decimal(18,6)", nullable: true),
                    numPageMainPart = table.Column<decimal>(type: "decimal(18,6)", nullable: false),
                    numPageLastPart = table.Column<decimal>(type: "decimal(18,6)", nullable: true),
                    numTotalPage = table.Column<decimal>(type: "decimal(18,6)", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblBookPageInfo", x => x.intBookPageInfoId);
                });

            migrationBuilder.CreateTable(
                name: "tblBookPlanHeader",
                schema: "rnd",
                columns: table => new
                {
                    intBookPlanHeaderId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strBookCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    strPlanId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    numPlannedForma = table.Column<decimal>(type: "numeric(18,6)", nullable: true),
                    intBookSizeId = table.Column<long>(type: "bigint", nullable: true),
                    intPlannedPage = table.Column<long>(type: "bigint", nullable: true),
                    intPaperSizeId = table.Column<long>(type: "bigint", nullable: true),
                    strCurrentStatus = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    isPasting = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
                    isProduction = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: true),
                    intBookSettingsId = table.Column<long>(type: "bigint", nullable: true),
                    strComment = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblBookPlanHeader", x => x.intBookPlanHeaderId);
                });

            migrationBuilder.CreateTable(
                name: "tblBookPlanHeaderLog",
                schema: "rnd",
                columns: table => new
                {
                    intBookPlanHeaderLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intBookPlanHeaderId = table.Column<long>(type: "bigint", nullable: false),
                    strBookCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    strPlanId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    strPlannedForma = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    intBookSizeId = table.Column<long>(type: "bigint", nullable: true),
                    strPlannedPage = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    intPaperSizeId = table.Column<long>(type: "bigint", nullable: true),
                    strCurrentStatus = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    isDone = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
                    isPause = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: true),
                    strComment = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblBookPlanHeaderLog", x => x.intBookPlanHeaderLogId);
                });

            migrationBuilder.CreateTable(
                name: "tblBookPlanRow",
                schema: "rnd",
                columns: table => new
                {
                    intBookPlanRowId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intBookPlanHeaderId = table.Column<long>(type: "bigint", nullable: false),
                    intBookPlanTaskId = table.Column<long>(type: "bigint", nullable: false),
                    strBookCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IntAssigneeUserId = table.Column<long>(type: "bigint", nullable: false),
                    dteBookPlanStartTime = table.Column<DateTime>(type: "datetime", nullable: false),
                    dteBookPlanEndTime = table.Column<DateTime>(type: "datetime", nullable: false),
                    strCurrentStatus = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    isDone = table.Column<bool>(type: "bit", nullable: true),
                    isPause = table.Column<bool>(type: "bit", nullable: true),
                    isAccept = table.Column<bool>(type: "bit", nullable: true),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    isStatus = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    strComment = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblBookPlanRow", x => x.intBookPlanRowId);
                });

            migrationBuilder.CreateTable(
                name: "tblBookPlanRowLog",
                schema: "rnd",
                columns: table => new
                {
                    intBookPlanRowLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intBookPlanRowId = table.Column<long>(type: "bigint", nullable: false),
                    intBookPlanHeaderId = table.Column<long>(type: "bigint", nullable: true),
                    intBookPlanTaskId = table.Column<long>(type: "bigint", nullable: false),
                    strBookCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IntAssigneeUserId = table.Column<long>(type: "bigint", nullable: false),
                    strCurrentStatus = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    strActionType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    strPauseReason = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    isDone = table.Column<bool>(type: "bit", nullable: true),
                    isPause = table.Column<bool>(type: "bit", nullable: true),
                    isAccept = table.Column<bool>(type: "bit", nullable: true),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    isStatus = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblBookPlanRowLog", x => x.intBookPlanRowLogId);
                });

            migrationBuilder.CreateTable(
                name: "tblBookPlanRowSubTask",
                schema: "rnd",
                columns: table => new
                {
                    intBookPlanRowSubTaskId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intBookPlanHeaderId = table.Column<long>(type: "bigint", nullable: false),
                    intBookPlanTaskId = table.Column<long>(type: "bigint", nullable: false),
                    intBookPlanSubTaskId = table.Column<long>(type: "bigint", nullable: false),
                    strBookCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IntSubTaskAssigneeUserId = table.Column<long>(type: "bigint", nullable: false),
                    numAssignAmount = table.Column<decimal>(type: "numeric(18,6)", nullable: true),
                    intBookPlanUnitId = table.Column<long>(type: "bigint", nullable: true),
                    dteSubTaskStartTime = table.Column<DateTime>(type: "datetime", nullable: false),
                    dteSubTaskEndTime = table.Column<DateTime>(type: "datetime", nullable: false),
                    strCurrentStatus = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    isDone = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
                    isPause = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
                    isAccept = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    isStatus = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    intBookPlanRowId = table.Column<long>(type: "bigint", nullable: true),
                    numReceivedAmount = table.Column<decimal>(type: "numeric(18,6)", nullable: true),
                    isInprogress = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
                    strComment = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblBookPlanRowSubTask", x => x.intBookPlanRowSubTaskId);
                });

            migrationBuilder.CreateTable(
                name: "tblBookPlanRowSubTaskLog",
                schema: "rnd",
                columns: table => new
                {
                    intBookPlanRowSubTaskLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intBookPlanRowSubTaskId = table.Column<long>(type: "bigint", nullable: true),
                    intBookPlanHeaderId = table.Column<long>(type: "bigint", nullable: false),
                    intBookPlanTaskId = table.Column<long>(type: "bigint", nullable: false),
                    intBookPlanSubTaskId = table.Column<long>(type: "bigint", nullable: false),
                    strBookCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IntSubTaskAssigneeUserId = table.Column<long>(type: "bigint", nullable: false),
                    numAssignAmount = table.Column<decimal>(type: "numeric(18,6)", nullable: true),
                    numReceivedAmount = table.Column<decimal>(type: "numeric(18,6)", nullable: true),
                    intBookPlanUnitId = table.Column<long>(type: "bigint", nullable: true),
                    strCurrentStatus = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    strActionType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    strPauseReason = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    isDone = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
                    isPause = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
                    isAccept = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    isStatus = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    intBookPlanRowId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblBookPlanRowSubTaskLog", x => x.intBookPlanRowSubTaskLogId);
                });

            migrationBuilder.CreateTable(
                name: "tblBookPlanSubTask",
                schema: "rnd",
                columns: table => new
                {
                    intBookPlanSubTaskId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strBookPlanSubTaskName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intBookPlanTaskId = table.Column<long>(type: "bigint", nullable: true),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblBookPlanSubTask", x => x.intBookPlanSubTaskId);
                });

            migrationBuilder.CreateTable(
                name: "tblBookPlanSubTaskLog",
                schema: "rnd",
                columns: table => new
                {
                    intBookPlanSubTaskLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intBookPlanSubTaskId = table.Column<long>(type: "bigint", nullable: false),
                    strBookPlanSubTaskName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblBookPlanSubTaskLog", x => x.intBookPlanSubTaskLogId);
                });

            migrationBuilder.CreateTable(
                name: "tblBookPlanTask",
                schema: "rnd",
                columns: table => new
                {
                    intBookPlanTaskId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strBookPlanTaskName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblBookPlanTask", x => x.intBookPlanTaskId);
                });

            migrationBuilder.CreateTable(
                name: "tblBookPlanTaskLog",
                schema: "rnd",
                columns: table => new
                {
                    intBookPlanTaskLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intBookPlanTaskId = table.Column<long>(type: "bigint", nullable: false),
                    strBookPlanTaskName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblBookPlanTaskLog", x => x.intBookPlanTaskLogId);
                });

            migrationBuilder.CreateTable(
                name: "tblBookPlanUnit",
                schema: "rnd",
                columns: table => new
                {
                    intBookPlanUnitId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strBookPlanUnitName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblBookPlanUnit", x => x.intBookPlanUnitId);
                });

            migrationBuilder.CreateTable(
                name: "tblBookPlanUnitLog",
                schema: "rnd",
                columns: table => new
                {
                    intBookPlanUnitLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intBookPlanUnitId = table.Column<long>(type: "bigint", nullable: false),
                    strBookPlanUnitName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblBookPlanUnitLog", x => x.intBookPlanUnitLogId);
                });

            migrationBuilder.CreateTable(
                name: "tblBookSettings",
                schema: "rnd",
                columns: table => new
                {
                    intBookSettingsId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strBookSettingsName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblBookSettings", x => x.intBookSettingsId);
                });

            migrationBuilder.CreateTable(
                name: "tblBookSettingsLog",
                schema: "rnd",
                columns: table => new
                {
                    intBookSettingsLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intBookSettingsId = table.Column<long>(type: "bigint", nullable: false),
                    strBookSettingsName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblBookSettingsLog", x => x.intBookSettingsLogId);
                });

            migrationBuilder.CreateTable(
                name: "tblBookSize",
                schema: "rnd",
                columns: table => new
                {
                    intBookSizeId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strBookSizeDimensions = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblBookSize", x => x.intBookSizeId);
                });

            migrationBuilder.CreateTable(
                name: "tblBookSizeLog",
                schema: "rnd",
                columns: table => new
                {
                    intBookSizeLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intBookSizeId = table.Column<long>(type: "bigint", nullable: false),
                    strBookSizeDimensions = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblBookSizeLog", x => x.intBookSizeLogId);
                });

            migrationBuilder.CreateTable(
                name: "tblBookSource",
                schema: "rnd",
                columns: table => new
                {
                    intBookSourceId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strBookSourceType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblBookSource", x => x.intBookSourceId);
                });

            migrationBuilder.CreateTable(
                name: "tblBookType",
                schema: "rnd",
                columns: table => new
                {
                    intBookTypeId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strBookTypeName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblBookType", x => x.intBookTypeId);
                });

            migrationBuilder.CreateTable(
                name: "tblBookTypeLog",
                schema: "rnd",
                columns: table => new
                {
                    intBookTypeLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intBookTypeId = table.Column<long>(type: "bigint", nullable: false),
                    strBookTypeName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblBookTypeLog", x => x.intBookTypeLogId);
                });

            migrationBuilder.CreateTable(
                name: "TblBusinessTypes",
                schema: "pro",
                columns: table => new
                {
                    BusinessTypeID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BusinessTypeName = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                    Description = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true),
                    CreateBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Business__1D43DEA0E6EF7BD5", x => x.BusinessTypeID);
                });

            migrationBuilder.CreateTable(
                name: "tblBusinessUnit",
                columns: table => new
                {
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strCompanyName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: false),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    intSBUTypeId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblBusinessUnit", x => x.intBusinessUnitId);
                });

            migrationBuilder.CreateTable(
                name: "tblBusinessUnitLog",
                columns: table => new
                {
                    intBusinessUnitLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: false),
                    strCompanyName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: false),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true),
                    intSBUTypeId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblBusinessUnitLog", x => x.intBusinessUnitLogId);
                });

            migrationBuilder.CreateTable(
                name: "TblComparativeStatementFiles",
                schema: "pro",
                columns: table => new
                {
                    intId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intComparativeStatementId = table.Column<int>(type: "int", nullable: true),
                    FileName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    LastModified = table.Column<DateTime>(type: "datetime", nullable: true),
                    FileSize = table.Column<long>(type: "bigint", nullable: true),
                    FileType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreateBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    FilePath = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Comparat__11B678D2B5AB0F27", x => x.intId);
                });

            migrationBuilder.CreateTable(
                name: "TblComparativeStatements",
                schema: "pro",
                columns: table => new
                {
                    intCSId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CSCode = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    PurchaseRequsitionId = table.Column<int>(type: "int", nullable: true),
                    PurchaseRequsitionCode = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    RFQId = table.Column<int>(type: "int", nullable: true),
                    RFQCode = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    strVendorCode = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    intBusinessType = table.Column<int>(type: "int", nullable: true),
                    strVendorName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    decUnitRate = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    decTotalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    decAdditionalCost = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    decDiscount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    intPaymentMode = table.Column<int>(type: "int", nullable: true),
                    CreateBy = table.Column<int>(type: "int", nullable: true),
                    UpdateBy = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    intVatType = table.Column<int>(type: "int", nullable: true),
                    decVatPercent = table.Column<decimal>(type: "decimal(18,0)", nullable: true),
                    decVatAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Comparat__BDAD1ACD81D7C4DB", x => x.intCSId);
                });

            migrationBuilder.CreateTable(
                name: "TblComparativeStatementsApproved",
                schema: "pro",
                columns: table => new
                {
                    intCSId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CSCode = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    PurchaseRequsitionId = table.Column<int>(type: "int", nullable: true),
                    PurchaseRequsitionCode = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    RFQId = table.Column<int>(type: "int", nullable: true),
                    RFQCode = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    CreateBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblComparativeStatementsApproved", x => x.intCSId);
                });

            migrationBuilder.CreateTable(
                name: "TblComparativeStatementsMasterInfo",
                schema: "pro",
                columns: table => new
                {
                    intCSId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CSCode = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    PurchaseRequsitionId = table.Column<int>(type: "int", nullable: true),
                    PurchaseRequsitionCode = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    RFQId = table.Column<int>(type: "int", nullable: true),
                    RFQCode = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    CreateBy = table.Column<int>(type: "int", nullable: true),
                    UpdateBy = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__TblCompa__BDAD1ACDB0D7E3C0", x => x.intCSId);
                });

            migrationBuilder.CreateTable(
                name: "TblContactPerson",
                schema: "pro",
                columns: table => new
                {
                    IntContactPersonId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StrVendorSupplierCode = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    StrName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    StrPhoneNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    StrEmail = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    StrDesignation = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    intCreateBy = table.Column<int>(type: "int", nullable: true),
                    intUpdateBy = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__TblConta__8999C7DFD3A609BD", x => x.IntContactPersonId);
                });

            migrationBuilder.CreateTable(
                name: "tblCostingAttribute",
                schema: "cst",
                columns: table => new
                {
                    intCostingAttributeId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    numAttribute = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    strType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCostingAttribute", x => x.intCostingAttributeId);
                });

            migrationBuilder.CreateTable(
                name: "tblCostingBasicInfo",
                schema: "cst",
                columns: table => new
                {
                    intCostingBasicInfoId = table.Column<long>(type: "bigint", nullable: false),
                    intBookQuantity = table.Column<long>(type: "bigint", nullable: false),
                    intPaperWastage = table.Column<long>(type: "bigint", nullable: false),
                    intSalesReturn = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    numTotalForma = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCostingBasicInfo", x => x.intCostingBasicInfoId);
                });

            migrationBuilder.CreateTable(
                name: "tblCostingForma",
                schema: "cst",
                columns: table => new
                {
                    intCostingFormaId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strBookCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    numBlackColor = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numOneColor = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numTwoColor = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numThreeColor = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numFourColor = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numTotalColor = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCostingForma", x => x.intCostingFormaId);
                });

            migrationBuilder.CreateTable(
                name: "tblCostingInner",
                schema: "cst",
                columns: table => new
                {
                    intCostingInnerId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strBookCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    numBlackColor = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numOneColor = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numTwoColor = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numThreeColor = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numFourColor = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numTotalColor = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__tblCosti__98F3B571C5BC37F4", x => x.intCostingInnerId);
                });

            migrationBuilder.CreateTable(
                name: "tblCostingPhaseTracking",
                schema: "cst",
                columns: table => new
                {
                    intPhaseTrackingId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strBookCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    strCurrentTab = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    strNextTab = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCostingPhaseTracking", x => x.intPhaseTrackingId);
                });

            migrationBuilder.CreateTable(
                name: "tblCostingPostani",
                schema: "cst",
                columns: table => new
                {
                    intCostingPostaniId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strBookCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    numBlackColor = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numOneColor = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numTwoColor = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numThreeColor = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numFourColor = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numTotalColor = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCostingPostani", x => x.intCostingPostaniId);
                });

            migrationBuilder.CreateTable(
                name: "tblCountry",
                schema: "rnd",
                columns: table => new
                {
                    intCountryId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strCountryName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    strCountryCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: false),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCountry", x => x.intCountryId);
                });

            migrationBuilder.CreateTable(
                name: "TblCSFlowInstance",
                schema: "pro",
                columns: table => new
                {
                    intFlowInstanceId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strCSCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intFlowHeaderId = table.Column<long>(type: "bigint", nullable: false),
                    intCurrentStepId = table.Column<long>(type: "bigint", nullable: false),
                    strStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: false),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: false),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    IsCancel = table.Column<bool>(type: "bit", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsComplete = table.Column<bool>(type: "bit", nullable: true),
                    intCSBufferId = table.Column<long>(type: "bigint", nullable: true),
                    VendorCode = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    VendorName = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    FinalVendor = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblCSFlowInstance", x => x.intFlowInstanceId);
                });

            migrationBuilder.CreateTable(
                name: "TblCSFlowInstanceHistory",
                schema: "pro",
                columns: table => new
                {
                    intFlowInstanceHistoryId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intFlowInstanceId = table.Column<long>(type: "bigint", nullable: false),
                    strCSCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intFlowStepId = table.Column<long>(type: "bigint", nullable: false),
                    strAction = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    strActionType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    strComments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: false),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    IsCancel = table.Column<bool>(type: "bit", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    strNextAction = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    strVendorCode = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    strVendorName = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    strVendorRecomanded = table.Column<bool>(type: "bit", nullable: true),
                    IsFinalVendor = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblCSFlowInstanceHistory", x => x.intFlowInstanceHistoryId);
                });

            migrationBuilder.CreateTable(
                name: "tblDepartment",
                columns: table => new
                {
                    intDepartmentId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strDepartmentName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: false),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblDepartment", x => x.intDepartmentId);
                });

            migrationBuilder.CreateTable(
                name: "tblDepartmentLog",
                columns: table => new
                {
                    intDepartmentLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intDepartmentId = table.Column<long>(type: "bigint", nullable: false),
                    strDepartmentName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: false),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    isActive = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblDepartmentLog", x => x.intDepartmentLogId);
                });

            migrationBuilder.CreateTable(
                name: "tblDesignation",
                columns: table => new
                {
                    intDesignationId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strDesignationName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: false),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblDesignation", x => x.intDesignationId);
                });

            migrationBuilder.CreateTable(
                name: "tblDesignationLog",
                columns: table => new
                {
                    intDesignationLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intDesignationId = table.Column<long>(type: "bigint", nullable: false),
                    strDesignationName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: false),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    isActive = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblDesignationLog", x => x.intDesignationLogId);
                });

            migrationBuilder.CreateTable(
                name: "tblDeviceLock",
                columns: table => new
                {
                    IntDeviceLockId = table.Column<long>(type: "bigint", nullable: false),
                    StrDeviceId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsLocked = table.Column<bool>(type: "bit", nullable: true),
                    dteLockTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    dteUnlockTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    IntUserId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblDeviceLock", x => x.IntDeviceLockId);
                });

            migrationBuilder.CreateTable(
                name: "tblDivision",
                columns: table => new
                {
                    intDivisionId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strDivisionName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: false),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblDivision", x => x.intDivisionId);
                });

            migrationBuilder.CreateTable(
                name: "tblDivisionLog",
                columns: table => new
                {
                    DivisionLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intDivisionId = table.Column<long>(type: "bigint", nullable: true),
                    strDivisionName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: false),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    isActive = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblDivisionLog", x => x.DivisionLogId);
                });

            migrationBuilder.CreateTable(
                name: "tblFinancialYear",
                schema: "rnd",
                columns: table => new
                {
                    intFinancialYearId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strFinancialYear = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    dteFinancialYearFrom = table.Column<DateTime>(type: "datetime", nullable: false),
                    dteFinancialYearTo = table.Column<DateTime>(type: "datetime", nullable: false),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblFinancialYear", x => x.intFinancialYearId);
                });

            migrationBuilder.CreateTable(
                name: "tblFinancialYearLog",
                schema: "rnd",
                columns: table => new
                {
                    intFinancialYearLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intFinancialYearId = table.Column<long>(type: "bigint", nullable: false),
                    strFinancialYear = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    dteFinancialYearFrom = table.Column<DateTime>(type: "datetime", nullable: false),
                    dteFinancialYearTo = table.Column<DateTime>(type: "datetime", nullable: false),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblFinancialYearLog", x => x.intFinancialYearLogId);
                });

            migrationBuilder.CreateTable(
                name: "tblFlowHeader",
                columns: table => new
                {
                    intFlowHeaderId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strFlowName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    strFlowCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    strFlowDescription = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isStatus = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblFlowHeader", x => x.intFlowHeaderId);
                });

            migrationBuilder.CreateTable(
                name: "tblFlowInstance",
                schema: "rnd",
                columns: table => new
                {
                    intFlowInstanceId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strBookCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intFlowHeaderId = table.Column<long>(type: "bigint", nullable: false),
                    intCurrentStepId = table.Column<long>(type: "bigint", nullable: false),
                    strStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: false),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: false),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    IsCancel = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsComplete = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
                    intBookBufferId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__tblFlowI__047FFB0902DE721F", x => x.intFlowInstanceId);
                });

            migrationBuilder.CreateTable(
                name: "tblFlowInstanceHistory",
                schema: "rnd",
                columns: table => new
                {
                    intFlowInstanceHistoryId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intFlowInstanceId = table.Column<long>(type: "bigint", nullable: false),
                    strBookCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intFlowStepId = table.Column<long>(type: "bigint", nullable: false),
                    strAction = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    strActionType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    strComments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: false),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    IsCancel = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    strNextAction = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__tblFlowI__2B13EF6131354764", x => x.intFlowInstanceHistoryId);
                });

            migrationBuilder.CreateTable(
                name: "tblFlowStatus",
                columns: table => new
                {
                    intFlowStatusId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strFlowStatusName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    strFlowStatusCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    intFlowStepOrder = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: false),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isStatus = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__tblFlowS__423C9DD711EFBBD4", x => x.intFlowStatusId);
                });

            migrationBuilder.CreateTable(
                name: "tblFlowStepsListRow",
                columns: table => new
                {
                    intFlowStepsListRowId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intFlowHeaderId = table.Column<long>(type: "bigint", nullable: true),
                    intFlowStatusId = table.Column<long>(type: "bigint", nullable: true),
                    intFlowStatusLevel = table.Column<long>(type: "bigint", nullable: true),
                    IsFinalLevel = table.Column<bool>(type: "bit", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isStatus = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblFlowStepsListRow", x => x.intFlowStepsListRowId);
                });

            migrationBuilder.CreateTable(
                name: "tblFlowStepsRowRelation",
                columns: table => new
                {
                    intFlowStepsRowRelationId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intFlowHeaderId = table.Column<long>(type: "bigint", nullable: false),
                    intCurrentFlowStepsListRowId = table.Column<long>(type: "bigint", nullable: false),
                    intCurrentFlowStatuLevel = table.Column<long>(type: "bigint", nullable: true),
                    intNextFlowStepsListRowId = table.Column<long>(type: "bigint", nullable: false),
                    intNextFlowStatuLevel = table.Column<long>(type: "bigint", nullable: true),
                    IsFinalLevel = table.Column<bool>(type: "bit", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isStatus = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblFlowtblStepsRowRelation", x => x.intFlowStepsRowRelationId);
                });

            migrationBuilder.CreateTable(
                name: "tblFlowUserStepsRow",
                columns: table => new
                {
                    intFlowUserStepsRowId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intAssignId = table.Column<long>(type: "bigint", nullable: true),
                    strAssignType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    intFlowHeaderId = table.Column<long>(type: "bigint", nullable: true),
                    intFlowStepsListRowId = table.Column<long>(type: "bigint", nullable: true),
                    IsFinalLevel = table.Column<bool>(type: "bit", nullable: true),
                    IsApprove = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    IsReject = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    IsCancel = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isStatus = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    isUpdate = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblFlowUserStepsRow", x => x.intFlowUserStepsRowId);
                });

            migrationBuilder.CreateTable(
                name: "TblFunctions",
                schema: "pro",
                columns: table => new
                {
                    intFunctionID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strFunctionName = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                    strDescription = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreateBy = table.Column<long>(type: "bigint", nullable: false),
                    UpdateBy = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Functions", x => x.intFunctionID);
                });

            migrationBuilder.CreateTable(
                name: "tblGlobalSettings",
                columns: table => new
                {
                    intId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strSettingkey = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    strSettingValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    strDataType = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    strDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    isActive = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__tblGloba__11B678D21423B69B", x => x.intId);
                });

            migrationBuilder.CreateTable(
                name: "TblGoodsReciveNumber",
                schema: "pro",
                columns: table => new
                {
                    intGRNId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GRNCode = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    intCsId = table.Column<int>(type: "int", nullable: true),
                    CSCode = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    POId = table.Column<int>(type: "int", nullable: true),
                    intPoNumberOrPOCode = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    PRId = table.Column<int>(type: "int", nullable: true),
                    intPRNoOrPRCode = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    intQAStatus = table.Column<bool>(type: "bit", nullable: true),
                    strReceivedQuantity = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    strReceivedQuantityAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    intRFQId = table.Column<int>(type: "int", nullable: true),
                    RFQCode = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    intUpdateBy = table.Column<int>(type: "int", nullable: true),
                    intCreateBy = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__TblGoods__12D2982CBE2EEA7D", x => x.intGRNId);
                });

            migrationBuilder.CreateTable(
                name: "TblGoodsReciveNumberToBillApproved",
                schema: "pro",
                columns: table => new
                {
                    intGRNId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GRNCode = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    intCsId = table.Column<int>(type: "int", nullable: true),
                    CSCode = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    POId = table.Column<int>(type: "int", nullable: true),
                    intPoNumberOrPOCode = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    PRId = table.Column<int>(type: "int", nullable: true),
                    intPRNoOrPRCode = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    intQAStatus = table.Column<bool>(type: "bit", nullable: true),
                    strReceivedQuantity = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    strReceivedQuantityAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    intRFQId = table.Column<int>(type: "int", nullable: true),
                    RFQCode = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    intUpdateBy = table.Column<int>(type: "int", nullable: true),
                    intCreateBy = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "TblItemCategory",
                schema: "pro",
                columns: table => new
                {
                    ItemCategoryID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ItemCategoryName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    UpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    CreateBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__TblItemC__C24A2905F2BD72D4", x => x.ItemCategoryID);
                });

            migrationBuilder.CreateTable(
                name: "TblItemGroup",
                schema: "pro",
                columns: table => new
                {
                    ItemGroupID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ItemGroupName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    UpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    CreateBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__ItemGrou__CCB7CA9DFEA8C8E7", x => x.ItemGroupID);
                });

            migrationBuilder.CreateTable(
                name: "TblItemMaster",
                schema: "pro",
                columns: table => new
                {
                    intItemMasterId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intReqositionFor = table.Column<int>(type: "int", nullable: true),
                    strItemMasterCode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    strItemMasterName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    strDescription = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    CreateBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    UpdateBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__TblItemM__CB07710A4A338FC4", x => x.intItemMasterId);
                });

            migrationBuilder.CreateTable(
                name: "tblJobExecutionLog",
                columns: table => new
                {
                    intLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strJobName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    dteExecutionTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    strStatus = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    strErrorMessage = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__tblJobEx__A6C747943F4399C8", x => x.intLogId);
                });

            migrationBuilder.CreateTable(
                name: "TblMarketplace",
                schema: "pro",
                columns: table => new
                {
                    MarketplaceID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MarketPalceName = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                    ItemDescription = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true),
                    Price = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    SellerID = table.Column<int>(type: "int", nullable: true, defaultValueSql: "(NULL)"),
                    BuyerID = table.Column<int>(type: "int", nullable: true, defaultValueSql: "(NULL)"),
                    Category = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    Status = table.Column<bool>(type: "bit", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    CreateBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    UpdateBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Marketpl__038670AD6D5EB882", x => x.MarketplaceID);
                });

            migrationBuilder.CreateTable(
                name: "tblMatterArchive",
                schema: "rnd",
                columns: table => new
                {
                    intMatterArchiveId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strBookCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    strUploadedFilePath = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    strOriginalFileName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblMatterArchive", x => x.intMatterArchiveId);
                });

            migrationBuilder.CreateTable(
                name: "tblMatterArchiveLog",
                schema: "rnd",
                columns: table => new
                {
                    intMatterArchiveLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intMatterArchiveId = table.Column<long>(type: "bigint", nullable: false),
                    strBookCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    strUploadedFilePath = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    strOriginalFileName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblMatterArchiveLog", x => x.intMatterArchiveLogId);
                });

            migrationBuilder.CreateTable(
                name: "tblMenuGroupRow",
                columns: table => new
                {
                    inMenuGroupRowId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intUserGroupHeaderId = table.Column<long>(type: "bigint", nullable: false),
                    intNavigationItemId = table.Column<long>(type: "bigint", nullable: false),
                    isCreate = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
                    isRead = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
                    isUpdate = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
                    isDelete = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
                    isStatus = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: false),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblMenuGroupRow", x => x.inMenuGroupRowId);
                });

            migrationBuilder.CreateTable(
                name: "tblMenuGroupRowLog",
                columns: table => new
                {
                    inMenuGroupRowLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    inMenuGroupRowId = table.Column<long>(type: "bigint", nullable: false),
                    intUserGroupHeaderId = table.Column<long>(type: "bigint", nullable: false),
                    intNavigationItemId = table.Column<long>(type: "bigint", nullable: false),
                    isCreate = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
                    isRead = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
                    isUpdate = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
                    isDelete = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
                    isStatus = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblMenuGroupRowLog", x => x.inMenuGroupRowLogId);
                });

            migrationBuilder.CreateTable(
                name: "tblMenuShortcut",
                columns: table => new
                {
                    intMenuShortcutId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intUserId = table.Column<long>(type: "bigint", nullable: false),
                    intMenuItemId = table.Column<long>(type: "bigint", nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblMenuShortcut", x => x.intMenuShortcutId);
                });

            migrationBuilder.CreateTable(
                name: "tblNatureOfEmployment",
                columns: table => new
                {
                    intNatureOfEmploymentId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strNatureOfEmploymentName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblNatureOfEmployment", x => x.intNatureOfEmploymentId);
                });

            migrationBuilder.CreateTable(
                name: "tblNatureOfEmploymentLog",
                columns: table => new
                {
                    intNatureOfEmploymentLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intNatureOfEmploymentId = table.Column<long>(type: "bigint", nullable: false),
                    strNatureOfEmploymentName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblNatureOfEmploymentLog", x => x.intNatureOfEmploymentLogId);
                });

            migrationBuilder.CreateTable(
                name: "tblNavigationItem",
                columns: table => new
                {
                    intItemId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    strType = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    strIcon = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    strUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    strBaseUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    intParentId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: false),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    intLabelSL = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblUserMenu", x => x.intItemId);
                });

            migrationBuilder.CreateTable(
                name: "tblNavigationItemLog",
                columns: table => new
                {
                    intNavigationLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intItemId = table.Column<long>(type: "bigint", nullable: false),
                    strTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    strType = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    strIcon = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    strUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    strBaseUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    intParentId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: false),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    intLabelSL = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblUserMenuLog", x => x.intNavigationLogId);
                });

            migrationBuilder.CreateTable(
                name: "tblNotifications",
                columns: table => new
                {
                    intNotificationId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strMessage = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    intSentToUserId = table.Column<long>(type: "bigint", nullable: true),
                    intSentToGroupId = table.Column<long>(type: "bigint", nullable: true),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    dteSentAt = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteReadAt = table.Column<DateTime>(type: "datetime", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: false),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblNotifications", x => x.intNotificationId);
                });

            migrationBuilder.CreateTable(
                name: "tblNotificationsGroups",
                columns: table => new
                {
                    intNotificationsGroupId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strGroupName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    strDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblNotificationsGroups", x => x.intNotificationsGroupId);
                });

            migrationBuilder.CreateTable(
                name: "tblNotificationsUserGroup",
                columns: table => new
                {
                    intNotificationsUserGroupId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intUserId = table.Column<long>(type: "bigint", nullable: false),
                    intGroupId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblNotificationsUserGroup", x => x.intNotificationsUserGroupId);
                });

            migrationBuilder.CreateTable(
                name: "tblOpExMargin",
                schema: "cst",
                columns: table => new
                {
                    intOpExMarginId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intProductionCostId = table.Column<long>(type: "bigint", nullable: false),
                    intPreProductionCostID = table.Column<long>(type: "bigint", nullable: false),
                    intBookMeasurementsId = table.Column<long>(type: "bigint", nullable: false),
                    intBasicInfoId = table.Column<long>(type: "bigint", nullable: false),
                    strBookCode = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    numTotalCost = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numQuantityAfterProductionLoss = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numProductionCostPerUnit = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numFinalSellingPrice = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numOpExAdExpFactor = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numOpExAdExpTotal = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numMarketingDepartmentOverheadFactor = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numMarketingDepartmentOverheadTotal = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numSalesCommissionFactor = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numSalesCommissionTotal = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numIDevelopmentProgramCostFactor = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numIDevelopmentProgramCostTotal = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numCashBackCommissionFactor = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numCashBackCommissionTotal = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numProfitMarginFactor = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numProfitMarginTotal = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numReturnAdjustmentCostFactor = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numReturnAdjustmentCostTotal = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numPriceWithoutConsideringReturn = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numOpExSubTotal = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: false),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: false),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__tblOpExM__5FB395658CD0D711", x => x.intOpExMarginId);
                });

            migrationBuilder.CreateTable(
                name: "tblPaper",
                schema: "rnd",
                columns: table => new
                {
                    intPaperId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strPaperName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    strPaperCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblPaper", x => x.intPaperId);
                });

            migrationBuilder.CreateTable(
                name: "tblPaperGSM",
                schema: "cst",
                columns: table => new
                {
                    intPaperGsmId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intGsmValue = table.Column<long>(type: "bigint", nullable: false),
                    strType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "tblPaperLog",
                schema: "rnd",
                columns: table => new
                {
                    intPaperLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intPaperId = table.Column<long>(type: "bigint", nullable: false),
                    strPaperName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    strPaperCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblPaperLog", x => x.intPaperLogId);
                });

            migrationBuilder.CreateTable(
                name: "tblPaperSize",
                schema: "rnd",
                columns: table => new
                {
                    intPaperSizeId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strPaperSizeDimensions = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblPaperSize", x => x.intPaperSizeId);
                });

            migrationBuilder.CreateTable(
                name: "tblPaperSizeLog",
                schema: "rnd",
                columns: table => new
                {
                    intPaperSizeLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intPaperSizeId = table.Column<long>(type: "bigint", nullable: false),
                    strPaperSizeDimensions = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblPaperSizeLog", x => x.intPaperSizeLogId);
                });

            migrationBuilder.CreateTable(
                name: "tblPart",
                schema: "rnd",
                columns: table => new
                {
                    intPartId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strPartName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    strPartCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblPart", x => x.intPartId);
                });

            migrationBuilder.CreateTable(
                name: "tblPartLog",
                schema: "rnd",
                columns: table => new
                {
                    intPartLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intPartId = table.Column<long>(type: "bigint", nullable: false),
                    strPartName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    strPartCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblPartLog", x => x.intPartLogId);
                });

            migrationBuilder.CreateTable(
                name: "tblPastingFormaInfo",
                schema: "rnd",
                columns: table => new
                {
                    intPastingFormaInfoId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strBookCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    numBlackColor = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numOneColor = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numTwoColor = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numThreeColor = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numFourColor = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numTotalColor = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblPastingFormaInfo", x => x.intPastingFormaInfoId);
                });

            migrationBuilder.CreateTable(
                name: "tblPastingInnerInfo",
                schema: "rnd",
                columns: table => new
                {
                    intPastingInnerInfoId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strBookCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    numBlackColor = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numOneColor = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numTwoColor = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numThreeColor = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numFourColor = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numTotalColor = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblPastingInnerInfo", x => x.intPastingInnerInfoId);
                });

            migrationBuilder.CreateTable(
                name: "tblPastingOrder",
                schema: "rnd",
                columns: table => new
                {
                    intPastingOrderId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strPastingOrderNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    strBookCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intBookSizeId = table.Column<long>(type: "bigint", nullable: false),
                    intBookSettingsId = table.Column<long>(type: "bigint", nullable: false),
                    numPlanForma = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numReceivedForma = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numAcceptedForma = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    intBookPageInfoId = table.Column<long>(type: "bigint", nullable: false),
                    intPastingInnerInfoId = table.Column<long>(type: "bigint", nullable: false),
                    intPastingFormaInfoId = table.Column<long>(type: "bigint", nullable: false),
                    intPastingPostaniInfoId = table.Column<long>(type: "bigint", nullable: false),
                    intMachineInnerId = table.Column<long>(type: "bigint", nullable: true),
                    intMachineFormaId = table.Column<long>(type: "bigint", nullable: false),
                    intMachinePostaniId = table.Column<long>(type: "bigint", nullable: true),
                    numTotalBookForma = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    intBookCoverId = table.Column<long>(type: "bigint", nullable: false),
                    intBookBindingTypeId = table.Column<long>(type: "bigint", nullable: false),
                    intRunInfo = table.Column<long>(type: "bigint", nullable: true),
                    intZuriInfo = table.Column<long>(type: "bigint", nullable: true),
                    intPastingPartyId = table.Column<long>(type: "bigint", nullable: false),
                    numPastingBillForma = table.Column<decimal>(type: "numeric(18,6)", nullable: true),
                    numPastingBill = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numTotalPastingBill = table.Column<decimal>(type: "numeric(18,6)", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    strComment = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__tblPasti__1DEAD89325892A7A", x => x.intPastingOrderId);
                });

            migrationBuilder.CreateTable(
                name: "tblPastingPostaniInfo",
                schema: "rnd",
                columns: table => new
                {
                    intPastingPostaniInfoId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strBookCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    numBlackColor = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numOneColor = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numTwoColor = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numThreeColor = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numFourColor = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numTotalColor = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblPastingPostaniInfo", x => x.intPastingPostaniInfoId);
                });

            migrationBuilder.CreateTable(
                name: "tblPauseReason",
                schema: "rnd",
                columns: table => new
                {
                    intPauseReasonId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strPauseReasonName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblPauseReason", x => x.intPauseReasonId);
                });

            migrationBuilder.CreateTable(
                name: "tblPauseReasonLog",
                schema: "rnd",
                columns: table => new
                {
                    intPauseReasonLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intPauseReasonId = table.Column<long>(type: "bigint", nullable: false),
                    strPauseReasonName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblPauseReasonLog", x => x.intPauseReasonLogId);
                });

            migrationBuilder.CreateTable(
                name: "TblPaymentRequistFlowInstance",
                schema: "pro",
                columns: table => new
                {
                    intFlowInstanceId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strPaymentRequistCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intFlowHeaderId = table.Column<long>(type: "bigint", nullable: false),
                    intCurrentStepId = table.Column<long>(type: "bigint", nullable: false),
                    strStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: false),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: false),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    IsCancel = table.Column<bool>(type: "bit", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsComplete = table.Column<bool>(type: "bit", nullable: true),
                    intPaymentIdbufferId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblPaymentRequistFlowInstance", x => x.intFlowInstanceId);
                });

            migrationBuilder.CreateTable(
                name: "TblPaymentRequistFlowInstanceHistory",
                schema: "pro",
                columns: table => new
                {
                    intFlowInstanceHistoryId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intFlowInstanceId = table.Column<long>(type: "bigint", nullable: false),
                    strPaymentRequistCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intFlowStepId = table.Column<long>(type: "bigint", nullable: false),
                    strAction = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    strActionType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    strComments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: false),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    IsCancel = table.Column<bool>(type: "bit", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    strNextAction = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblPaymentRequistFlowInstanceHistory", x => x.intFlowInstanceHistoryId);
                });

            migrationBuilder.CreateTable(
                name: "TblPOFiles",
                schema: "pro",
                columns: table => new
                {
                    intId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intPOId = table.Column<int>(type: "int", nullable: true),
                    FileName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    FilePath = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    CreateBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblPOFiles", x => x.intId);
                });

            migrationBuilder.CreateTable(
                name: "tblPosition",
                columns: table => new
                {
                    intPositionId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strPositionName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: false),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblPosition", x => x.intPositionId);
                });

            migrationBuilder.CreateTable(
                name: "tblPositionLog",
                columns: table => new
                {
                    intPositionLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intPositionId = table.Column<long>(type: "bigint", nullable: false),
                    strPositionName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: false),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    isActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblPositionLog", x => x.intPositionLogId);
                });

            migrationBuilder.CreateTable(
                name: "TblPOVendorTermsAndConditions",
                schema: "pro",
                columns: table => new
                {
                    intId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intPOId = table.Column<int>(type: "int", nullable: true),
                    TermAndCondition = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreateBy = table.Column<int>(type: "int", nullable: true),
                    UpdateBy = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__POVendor__11B678D2B67A6EC4", x => x.intId);
                });

            migrationBuilder.CreateTable(
                name: "tblPreProductionCost",
                schema: "cst",
                columns: table => new
                {
                    intPreProductionCostId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intBookMeasurementsId = table.Column<long>(type: "bigint", nullable: false),
                    intBasicInfoId = table.Column<long>(type: "bigint", nullable: false),
                    strBookCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    numWritingQuantity = table.Column<decimal>(type: "numeric(18,3)", nullable: false),
                    numWritingUnitCost = table.Column<decimal>(type: "numeric(18,3)", nullable: false),
                    numWritingTotal = table.Column<decimal>(type: "numeric(18,3)", nullable: false),
                    numEditingQuantity = table.Column<decimal>(type: "numeric(18,3)", nullable: false),
                    numEditingUnitCost = table.Column<decimal>(type: "numeric(18,3)", nullable: false),
                    numEditingTotal = table.Column<decimal>(type: "numeric(18,3)", nullable: false),
                    numProofReadingQuantity = table.Column<decimal>(type: "numeric(18,3)", nullable: false),
                    numProofReadingUnitCost = table.Column<decimal>(type: "numeric(18,3)", nullable: false),
                    numProofReadingTotal = table.Column<decimal>(type: "numeric(18,3)", nullable: false),
                    numComputerPhotocopyQuantity = table.Column<decimal>(type: "numeric(18,3)", nullable: false),
                    numComputerPhotocopyUnitCost = table.Column<decimal>(type: "numeric(18,3)", nullable: false),
                    numComputerPhotocopyTotal = table.Column<decimal>(type: "numeric(18,3)", nullable: false),
                    numLetterSettingQuantity = table.Column<decimal>(type: "numeric(18,3)", nullable: false),
                    numLetterSettingUnitCost = table.Column<decimal>(type: "numeric(18,3)", nullable: false),
                    numLetterSettingTotal = table.Column<decimal>(type: "numeric(18,3)", nullable: false),
                    numInnerDesignQuantity = table.Column<decimal>(type: "numeric(18,3)", nullable: false),
                    numInnerDesignUnitCost = table.Column<decimal>(type: "numeric(18,3)", nullable: false),
                    numInnerDesignTotal = table.Column<decimal>(type: "numeric(18,3)", nullable: false),
                    numPastingQuantity = table.Column<decimal>(type: "numeric(18,3)", nullable: false),
                    numPastingUnitCost = table.Column<decimal>(type: "numeric(18,3)", nullable: false),
                    numPastingTotal = table.Column<decimal>(type: "numeric(18,3)", nullable: false),
                    numDesigningCoverQuantity = table.Column<decimal>(type: "numeric(18,3)", nullable: false),
                    numDesigningCoverUnitCost = table.Column<decimal>(type: "numeric(18,3)", nullable: false),
                    numDesigningCoverTotal = table.Column<decimal>(type: "numeric(18,3)", nullable: false),
                    numRnDOverheadQuantity = table.Column<decimal>(type: "numeric(18,3)", nullable: false),
                    numRnDOverheadUnitCost = table.Column<decimal>(type: "numeric(18,3)", nullable: false),
                    numRnDOverheadTotal = table.Column<decimal>(type: "numeric(18,3)", nullable: false),
                    numPreProductionTotalCost = table.Column<decimal>(type: "numeric(18,3)", nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__tblPrePr__977D6C4C79F4B3E0", x => x.intPreProductionCostId);
                });

            migrationBuilder.CreateTable(
                name: "TblProcurementBillGenerate",
                schema: "pro",
                columns: table => new
                {
                    intBillId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strBillCode = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    strPRCode = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    strVendorCode = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    strVendorName = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    intRequisitionTypeOrFor = table.Column<int>(type: "int", nullable: true),
                    intProductId = table.Column<int>(type: "int", nullable: true),
                    intStoreId = table.Column<int>(type: "int", nullable: true),
                    strGRNCode = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    decReceivedQty = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    decReceivedAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreateBy = table.Column<int>(type: "int", nullable: true),
                    UpdateBy = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsStatus = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Procurem__2E8950F49B00CDBB", x => x.intBillId);
                });

            migrationBuilder.CreateTable(
                name: "TblProcurementBillGenerateApproved",
                schema: "pro",
                columns: table => new
                {
                    intBillId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strBillCode = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    strPRCode = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    strVendorCode = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    strVendorName = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    intRequisitionTypeOrFor = table.Column<int>(type: "int", nullable: true),
                    intProductId = table.Column<int>(type: "int", nullable: true),
                    intStoreId = table.Column<int>(type: "int", nullable: true),
                    strGRNCode = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    decReceivedQty = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    decReceivedAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreateBy = table.Column<int>(type: "int", nullable: true),
                    UpdateBy = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsStatus = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblProcurementBillGenerateApproved", x => x.intBillId);
                });

            migrationBuilder.CreateTable(
                name: "TblProcurementType",
                schema: "pro",
                columns: table => new
                {
                    ProcurementTypeID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProcurementTypeName = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                    Description = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true),
                    DepartmentID = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    CreateBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    UpdateBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Procurem__9D51F6B28CFD07B2", x => x.ProcurementTypeID);
                });

            migrationBuilder.CreateTable(
                name: "TblProduct",
                schema: "pro",
                columns: table => new
                {
                    ProductID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strProductName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    strDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    deciPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    decStockQuantity = table.Column<decimal>(type: "decimal(18,2)", nullable: true, defaultValue: 0m),
                    intItemCategoryId = table.Column<int>(type: "int", nullable: true),
                    intItemGroupId = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    strProductCode = table.Column<string>(type: "nchar(10)", fixedLength: true, maxLength: 10, nullable: true),
                    intItemMasterId = table.Column<int>(type: "int", nullable: true),
                    intProcurmentForOrTypeId = table.Column<int>(type: "int", nullable: true),
                    intProductType = table.Column<int>(type: "int", nullable: true),
                    strTechnicalSpacification = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    CreateBy = table.Column<int>(type: "int", nullable: true),
                    UpdateBy = table.Column<int>(type: "int", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__TblProdu__B40CC6ED81BE799A", x => x.ProductID);
                });

            migrationBuilder.CreateTable(
                name: "tblProductionCost",
                schema: "cst",
                columns: table => new
                {
                    intProductionCostId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intPreProductionCostID = table.Column<long>(type: "bigint", nullable: false),
                    intBookMeasurementsId = table.Column<long>(type: "bigint", nullable: false),
                    intBasicInfoId = table.Column<long>(type: "bigint", nullable: false),
                    strBookCode = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    numTotalProductionCost = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: false),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: false),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__tblProdu__23253BB56E3C87E2", x => x.intProductionCostId);
                });

            migrationBuilder.CreateTable(
                name: "tblProductionCostDetails",
                schema: "cst",
                columns: table => new
                {
                    intProductionCostDetailId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intProductionCostId = table.Column<long>(type: "bigint", nullable: false),
                    strCostType = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    numFactor = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numQuantity = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numUnitCost = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numTotal = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: false),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: false),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__tblProdu__500B8AFC5FE028D6", x => x.intProductionCostDetailId);
                });

            migrationBuilder.CreateTable(
                name: "TblProducts",
                schema: "pro",
                columns: table => new
                {
                    ProductItemId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductCode = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    ItemName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    ItemMaster = table.Column<int>(type: "int", nullable: true),
                    Group = table.Column<int>(type: "int", nullable: true),
                    Category = table.Column<int>(type: "int", nullable: true),
                    RequisitionType = table.Column<int>(type: "int", nullable: true),
                    ItemType = table.Column<int>(type: "int", nullable: true),
                    PaymentType = table.Column<int>(type: "int", nullable: true),
                    Description = table.Column<string>(type: "text", nullable: true),
                    Height = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    HeightUom = table.Column<int>(type: "int", nullable: true),
                    Width = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    WidthUom = table.Column<int>(type: "int", nullable: true),
                    Length = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LengthUom = table.Column<int>(type: "int", nullable: true),
                    Weight = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    WeightUom = table.Column<int>(type: "int", nullable: true),
                    Volume = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    VolumeUom = table.Column<int>(type: "int", nullable: true),
                    Size = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    SizeUom = table.Column<int>(type: "int", nullable: true),
                    Unit = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Surface = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    WorkingHour = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Origin = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Brand = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Model = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Uom = table.Column<int>(type: "int", nullable: true),
                    DetailFeature = table.Column<string>(type: "text", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    CreateBy = table.Column<int>(type: "int", nullable: true),
                    UpdateBy = table.Column<int>(type: "int", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblProductItem_1", x => x.ProductItemId);
                });

            migrationBuilder.CreateTable(
                name: "tblProject",
                schema: "rnd",
                columns: table => new
                {
                    intProjectId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strProjectNameEnglish = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    strProjectNameBangla = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    strYearlyProjectId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    dteTentativeStartDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    dteRndDeliveryDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    dteCndDeliveryDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    dteProductionDeliveryDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    dteTentativeEndDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    intProjectSeriesId = table.Column<long>(type: "bigint", nullable: false),
                    intFinancialYearId = table.Column<long>(type: "bigint", nullable: false),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isStatus = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    strComment = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblProject", x => x.intProjectId);
                });

            migrationBuilder.CreateTable(
                name: "tblProjectLog",
                schema: "rnd",
                columns: table => new
                {
                    intProjectLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intProjectId = table.Column<long>(type: "bigint", nullable: false),
                    strProjectNameEnglish = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    strProjectNameBangla = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    strYearlyProjectId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    dteTentativeStartDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    dteRndDeliveryDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    dteCndDeliveryDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    dteProductionDeliveryDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    dteTentativeEndDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    intFinancialYearId = table.Column<long>(type: "bigint", nullable: false),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isStatus = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    strComment = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblProjectLog", x => x.intProjectLogId);
                });

            migrationBuilder.CreateTable(
                name: "tblProjectSeries",
                schema: "rnd",
                columns: table => new
                {
                    intProjectSeriesId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strProjectSeriesName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblProjectSeries", x => x.intProjectSeriesId);
                });

            migrationBuilder.CreateTable(
                name: "tblProjectSeriesLog",
                schema: "rnd",
                columns: table => new
                {
                    intProjectSeriesLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intProjectSeriesId = table.Column<long>(type: "bigint", nullable: false),
                    strProjectSeriesName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblProjectSeriesLog", x => x.intProjectSeriesLogId);
                });

            migrationBuilder.CreateTable(
                name: "tblPublisher",
                schema: "rnd",
                columns: table => new
                {
                    intPublisherId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strPublisherName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    intCountryId = table.Column<long>(type: "bigint", nullable: true),
                    intBookSourceId = table.Column<long>(type: "bigint", nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__tblPubli__74DCB65FED353D4C", x => x.intPublisherId);
                });

            migrationBuilder.CreateTable(
                name: "tblPublisherLog",
                schema: "rnd",
                columns: table => new
                {
                    intPublisherLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intPublisherId = table.Column<long>(type: "bigint", nullable: false),
                    strPublisherName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    intCountryId = table.Column<long>(type: "bigint", nullable: true),
                    intBookSourceId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblPublisherLog", x => x.intPublisherLogId);
                });

            migrationBuilder.CreateTable(
                name: "TblPurchaseOrder",
                schema: "pro",
                columns: table => new
                {
                    IntId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RequsitionID = table.Column<int>(type: "int", nullable: true),
                    CSId = table.Column<int>(type: "int", nullable: true),
                    CSCode = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    POCode = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    strVendorCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    intBusinessType = table.Column<int>(type: "int", nullable: true),
                    strVendorName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    decUnitRate = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    decTotalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    decAdditionalCost = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    decDiscount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    decVat = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    decVatAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    decNetPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    intPaymentMode = table.Column<int>(type: "int", nullable: true),
                    DeliveryDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    strNote = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreateBy = table.Column<int>(type: "int", nullable: true),
                    UpdateBy = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    UpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Purchase__9E5447B6776F4DCF", x => x.IntId);
                });

            migrationBuilder.CreateTable(
                name: "TblQualityAssurance",
                schema: "pro",
                columns: table => new
                {
                    QAId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RFQId = table.Column<int>(type: "int", nullable: true),
                    CSId = table.Column<int>(type: "int", nullable: true),
                    POId = table.Column<int>(type: "int", nullable: true),
                    QAStatus = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    Comments = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    Createby = table.Column<int>(type: "int", nullable: true),
                    UpdateBy = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    PRId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblQualityAssurance", x => x.QAId);
                });

            migrationBuilder.CreateTable(
                name: "tblReportingTo",
                columns: table => new
                {
                    intReportingToId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intUserId = table.Column<long>(type: "bigint", nullable: false),
                    strUserFullName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: false),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblReportingTo", x => x.intReportingToId);
                });

            migrationBuilder.CreateTable(
                name: "tblReportingToLog",
                columns: table => new
                {
                    intReportingToLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intReportingToId = table.Column<long>(type: "bigint", nullable: false),
                    intUserId = table.Column<long>(type: "bigint", nullable: false),
                    strUserFullName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: false),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblReportingToLog", x => x.intReportingToLogId);
                });

            migrationBuilder.CreateTable(
                name: "TblRequestForQuotation",
                schema: "pro",
                columns: table => new
                {
                    RFQId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strRFQCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    intRequisitionId = table.Column<int>(type: "int", nullable: true),
                    intProcurrerId = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    intCreatedBy = table.Column<int>(type: "int", nullable: true),
                    intUpdatedBy = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__RequestF__AA29BE8CAEBDCA08", x => x.RFQId);
                });

            migrationBuilder.CreateTable(
                name: "TblRequestForQuotationVendorList",
                schema: "pro",
                columns: table => new
                {
                    RfqVendorId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VendorName = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    RFQId = table.Column<int>(type: "int", nullable: true),
                    strRFQCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    intRequisitionId = table.Column<int>(type: "int", nullable: true),
                    intVendorId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    intCreatedBy = table.Column<int>(type: "int", nullable: true),
                    intUpdatedBy = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblRequestForQuotationVendorList", x => x.RfqVendorId);
                });

            migrationBuilder.CreateTable(
                name: "TblRequests",
                schema: "pro",
                columns: table => new
                {
                    intRequestID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intFunctionID = table.Column<long>(type: "bigint", nullable: false),
                    strRequestName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    intCurrentStepNumber = table.Column<long>(type: "bigint", nullable: false),
                    intNextStepNumber = table.Column<long>(type: "bigint", nullable: false),
                    IsApproved = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    UpdatedAtDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreateBy = table.Column<long>(type: "bigint", nullable: false),
                    UpdateBy = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblRequests", x => x.intRequestID);
                });

            migrationBuilder.CreateTable(
                name: "TblRequisition",
                schema: "pro",
                columns: table => new
                {
                    intRequisitionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strRequisitionCode = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    IsCS = table.Column<bool>(type: "bit", nullable: true),
                    intProductId = table.Column<int>(type: "int", nullable: true),
                    intBusinessUnitId = table.Column<int>(type: "int", nullable: true),
                    intRequesitionTypeOrForId = table.Column<int>(type: "int", nullable: true),
                    intItemMaster = table.Column<int>(type: "int", nullable: true),
                    intItemGroup = table.Column<int>(type: "int", nullable: true),
                    intItemCategoryId = table.Column<int>(type: "int", nullable: true),
                    decCurrentStock = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    RequesitionQnty = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ExpectedDeliveryDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    intStoreNameId = table.Column<int>(type: "int", nullable: true),
                    strDeliveryAt = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    CreateBy = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdateBy = table.Column<int>(type: "int", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsNewProduct = table.Column<bool>(type: "bit", nullable: true),
                    IsExist = table.Column<bool>(type: "bit", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    StrPurposeReasone = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblRequisition", x => x.intRequisitionId);
                });

            migrationBuilder.CreateTable(
                name: "TblRequisitionApproved",
                schema: "pro",
                columns: table => new
                {
                    intRequisitionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strRequisitionCode = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    intProductId = table.Column<int>(type: "int", nullable: true),
                    intBusinessUnitId = table.Column<int>(type: "int", nullable: true),
                    intRequesitionTypeOrForId = table.Column<int>(type: "int", nullable: true),
                    intItemMaster = table.Column<int>(type: "int", nullable: true),
                    intItemGroup = table.Column<int>(type: "int", nullable: true),
                    intItemCategoryId = table.Column<int>(type: "int", nullable: true),
                    decCurrentStock = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    RequesitionQnty = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ExpectedDeliveryDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    intStoreNameId = table.Column<int>(type: "int", nullable: true),
                    DeliveryAt = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    CreateBy = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdateBy = table.Column<int>(type: "int", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsNewProduct = table.Column<bool>(type: "bit", nullable: true),
                    IsExist = table.Column<bool>(type: "bit", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    strPurposeReasone = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    IsCSRequired = table.Column<bool>(type: "bit", nullable: true),
                    IsRFQCompleted = table.Column<bool>(type: "bit", nullable: true),
                    IsCSCompleted = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblRequisitionApproved", x => x.intRequisitionId);
                });

            migrationBuilder.CreateTable(
                name: "TblRequisitionFlowInstance",
                schema: "pro",
                columns: table => new
                {
                    intFlowInstanceId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strRequsitionCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intFlowHeaderId = table.Column<long>(type: "bigint", nullable: false),
                    intCurrentStepId = table.Column<long>(type: "bigint", nullable: false),
                    strStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: false),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: false),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    IsCancel = table.Column<bool>(type: "bit", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsComplete = table.Column<bool>(type: "bit", nullable: true),
                    intRequsitionBufferId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblRequisitionFlowInstance", x => x.intFlowInstanceId);
                });

            migrationBuilder.CreateTable(
                name: "TblRequsitionFlowInstanceHistory",
                schema: "pro",
                columns: table => new
                {
                    intFlowInstanceHistoryId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intFlowInstanceId = table.Column<long>(type: "bigint", nullable: false),
                    strRequsitionCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intFlowStepId = table.Column<long>(type: "bigint", nullable: false),
                    strAction = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    strActionType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    strComments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: false),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    IsCancel = table.Column<bool>(type: "bit", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    strNextAction = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__TblRequs__2B13EF619178FA7D", x => x.intFlowInstanceHistoryId);
                });

            migrationBuilder.CreateTable(
                name: "tblRnDSection",
                schema: "rnd",
                columns: table => new
                {
                    intRnDSectionId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strRnDSectionName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    intSectionId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblRnDSection_1", x => x.intRnDSectionId);
                });

            migrationBuilder.CreateTable(
                name: "tblRnDSectionLog",
                schema: "rnd",
                columns: table => new
                {
                    intRnDSectionLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intRnDSectionId = table.Column<long>(type: "bigint", nullable: false),
                    strRnDSectionName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    intSectionId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblRnDSectionLog", x => x.intRnDSectionLogId);
                });

            migrationBuilder.CreateTable(
                name: "tblRoleHeader",
                columns: table => new
                {
                    intRoleHeaderId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strRoleName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    strRoleDescription = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblRoleHeader", x => x.intRoleHeaderId);
                });

            migrationBuilder.CreateTable(
                name: "tblRoleHeaderLog",
                columns: table => new
                {
                    intRoleHeaderLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intRoleHeaderId = table.Column<long>(type: "bigint", nullable: false),
                    strRoleName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    strRoleDescription = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblRoleHeaderLog", x => x.intRoleHeaderLogId);
                });

            migrationBuilder.CreateTable(
                name: "tblRoleRow",
                columns: table => new
                {
                    intRoleRowId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intRoleHeaderId = table.Column<long>(type: "bigint", nullable: false),
                    intNavigationItemId = table.Column<long>(type: "bigint", nullable: false),
                    isCreate = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
                    isRead = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
                    isUpdate = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
                    isDelete = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
                    isStatus = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: false),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblRoleRow", x => x.intRoleRowId);
                });

            migrationBuilder.CreateTable(
                name: "tblRoleRowLog",
                columns: table => new
                {
                    intRoleRowLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intRoleRowId = table.Column<long>(type: "bigint", nullable: false),
                    intRoleHeaderId = table.Column<long>(type: "bigint", nullable: false),
                    intNavigationItemId = table.Column<long>(type: "bigint", nullable: false),
                    isCreate = table.Column<bool>(type: "bit", nullable: true),
                    isRead = table.Column<bool>(type: "bit", nullable: true),
                    isUpdate = table.Column<bool>(type: "bit", nullable: true),
                    isDelete = table.Column<bool>(type: "bit", nullable: true),
                    isStatus = table.Column<bool>(type: "bit", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: false),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    isActive = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblRoleRowLog", x => x.intRoleRowLogId);
                });

            migrationBuilder.CreateTable(
                name: "tblSection",
                columns: table => new
                {
                    intSectionId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strSectionName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intDepartmentId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblSection", x => x.intSectionId);
                });

            migrationBuilder.CreateTable(
                name: "tblSectionLog",
                columns: table => new
                {
                    intSectionLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intSectionId = table.Column<long>(type: "bigint", nullable: false),
                    strSectionName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intDepartmentId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblSectionLog", x => x.intSectionLogId);
                });

            migrationBuilder.CreateTable(
                name: "TblStoreGodownFlowInstance",
                schema: "pro",
                columns: table => new
                {
                    intFlowInstanceId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strStoreCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intFlowHeaderId = table.Column<long>(type: "bigint", nullable: false),
                    intCurrentStepId = table.Column<long>(type: "bigint", nullable: false),
                    strStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: false),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: false),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    IsCancel = table.Column<bool>(type: "bit", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsComplete = table.Column<bool>(type: "bit", nullable: true),
                    intStoreBufferId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblStoreGodownFlowInstance", x => x.intFlowInstanceId);
                });

            migrationBuilder.CreateTable(
                name: "TblStoreGodownFlowInstanceHistory",
                schema: "pro",
                columns: table => new
                {
                    intFlowInstanceHistoryId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intFlowInstanceId = table.Column<long>(type: "bigint", nullable: false),
                    strSotreCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intFlowStepId = table.Column<long>(type: "bigint", nullable: false),
                    strAction = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    strActionType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    strComments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: false),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    IsCancel = table.Column<bool>(type: "bit", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    strNextAction = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblStoreGodownFlowInstanceHistory", x => x.intFlowInstanceHistoryId);
                });

            migrationBuilder.CreateTable(
                name: "TblStoreOrGodown",
                schema: "pro",
                columns: table => new
                {
                    intStoreOrGodownId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strStoreCode = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    strStoreName = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    strStoreAddress = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    intBusinessUnit = table.Column<int>(type: "int", nullable: true),
                    strStoreType = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    intRequsitionTypeId = table.Column<int>(type: "int", nullable: true),
                    strStoreArea = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    strDescription = table.Column<string>(type: "varchar(max)", unicode: false, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    intCreateBy = table.Column<int>(type: "int", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdateBy = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CurrentStock = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ProductId = table.Column<int>(type: "int", nullable: true),
                    ProductCode = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblStoreOrGodown", x => x.intStoreOrGodownId);
                });

            migrationBuilder.CreateTable(
                name: "TblStoreOrGodownApproved",
                schema: "pro",
                columns: table => new
                {
                    intStoreOrGodownId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strStoreCode = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    strStoreName = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    strStoreAddress = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    intBusinessUnit = table.Column<int>(type: "int", nullable: true),
                    strStoreType = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    intRequsitionTypeId = table.Column<int>(type: "int", nullable: true),
                    strStoreArea = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    strDescription = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    intCreateBy = table.Column<int>(type: "int", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdateBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblStoreOrGodownApproved", x => x.intStoreOrGodownId);
                });

            migrationBuilder.CreateTable(
                name: "tblSubject",
                schema: "rnd",
                columns: table => new
                {
                    intSubjectId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strSubjectName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblSubject", x => x.intSubjectId);
                });

            migrationBuilder.CreateTable(
                name: "tblSubjectLog",
                schema: "rnd",
                columns: table => new
                {
                    intSubjectLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intSubjectId = table.Column<long>(type: "bigint", nullable: false),
                    strSubjectName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblSubjectLog", x => x.intSubjectLogId);
                });

            migrationBuilder.CreateTable(
                name: "tblSubSection",
                columns: table => new
                {
                    intSubSectionId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strSubSectionName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intSectionId = table.Column<long>(type: "bigint", nullable: true),
                    intDepartmentId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: false),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblSubSection", x => x.intSubSectionId);
                });

            migrationBuilder.CreateTable(
                name: "tblSubSectionLog",
                columns: table => new
                {
                    intSubSectionLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intSubSectionId = table.Column<long>(type: "bigint", nullable: false),
                    strSubSectionName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intSectionId = table.Column<long>(type: "bigint", nullable: true),
                    intDepartmentId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: false),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    isActive = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblSubSectionLog", x => x.intSubSectionLogId);
                });

            migrationBuilder.CreateTable(
                name: "tblSubTaskProgressReport",
                schema: "rnd",
                columns: table => new
                {
                    intSubTaskProgressId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intBookPlanRowSubTaskId = table.Column<long>(type: "bigint", nullable: false),
                    intBookPlanHeaderId = table.Column<long>(type: "bigint", nullable: false),
                    intBookPlanTaskId = table.Column<long>(type: "bigint", nullable: false),
                    intBookPlanSubTaskId = table.Column<long>(type: "bigint", nullable: false),
                    strBookCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intSubTaskAssigneeUserId = table.Column<long>(type: "bigint", nullable: false),
                    dteStartTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: false),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: false),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())"),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblSubTaskProgressReport", x => x.intSubTaskProgressId);
                });

            migrationBuilder.CreateTable(
                name: "tblSystemRoleName",
                columns: table => new
                {
                    intSysRoleId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strSystemRoleName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblSystemRoleName", x => x.intSysRoleId);
                });

            migrationBuilder.CreateTable(
                name: "tblSystemUserRolePermission",
                columns: table => new
                {
                    intSystemUserRolePermissionId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intUserId = table.Column<long>(type: "bigint", nullable: false),
                    intSysRoleId = table.Column<long>(type: "bigint", nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblSystemUserRolePermission", x => x.intSystemUserRolePermissionId);
                });

            migrationBuilder.CreateTable(
                name: "TblUnitOfMeasurement",
                schema: "pro",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Abbreviation = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    CreateBy = table.Column<int>(type: "int", nullable: true),
                    UpdateBy = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    UpdateDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    IsActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__UnitOfMe__3214EC0733718F36", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblUserActivityLogs",
                columns: table => new
                {
                    intUserActivityLogsId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    strUserEmail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    strPath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    strMethod = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    strRequestBody = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    strResponseBody = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    intStatusCode = table.Column<long>(type: "bigint", nullable: false),
                    dteTimestamp = table.Column<DateTime>(type: "datetime2", nullable: false),
                    strIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblUserActivityLogs", x => x.intUserActivityLogsId);
                });

            migrationBuilder.CreateTable(
                name: "tblUserBankInfo",
                columns: table => new
                {
                    intUserBankId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intUserId = table.Column<long>(type: "bigint", nullable: false),
                    strBankAccountName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    strBankAccountNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intBankId = table.Column<long>(type: "bigint", nullable: false),
                    strBranchName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    strAccountMobileNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: false),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblUserBankInfo", x => x.intUserBankId);
                });

            migrationBuilder.CreateTable(
                name: "tblUserBankInfoLog",
                columns: table => new
                {
                    intUserBankLogId = table.Column<long>(type: "bigint", nullable: false),
                    intUserBankId = table.Column<long>(type: "bigint", nullable: false),
                    intUserId = table.Column<long>(type: "bigint", nullable: false),
                    strBankAccountName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    strBankAccountNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intBankId = table.Column<long>(type: "bigint", nullable: false),
                    strBranchName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    strAccountMobileNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: false),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblUserBankInfoLog", x => x.intUserBankLogId);
                });

            migrationBuilder.CreateTable(
                name: "tblUserGroupHeader",
                columns: table => new
                {
                    intUserGroupHeaderId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strUserGroupName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    isStatus = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: false),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    strGroupDescription = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    strGroupCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    strGroupType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblUserGroupHeader", x => x.intUserGroupHeaderId);
                });

            migrationBuilder.CreateTable(
                name: "tblUserGroupHeaderLog",
                columns: table => new
                {
                    intUserGroupHeaderLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intUserGroupHeaderId = table.Column<long>(type: "bigint", nullable: false),
                    strUserGroupName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    isStatus = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true),
                    strGroupDescription = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    strGroupCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    strGroupType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblUserGroupHeaderLog", x => x.intUserGroupHeaderLogId);
                });

            migrationBuilder.CreateTable(
                name: "tblUserGroupRow",
                columns: table => new
                {
                    intUserGroupRowId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intUserGroupHeaderId = table.Column<long>(type: "bigint", nullable: false),
                    intUserId = table.Column<long>(type: "bigint", nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: false),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    isStatus = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    IsGroupLeader = table.Column<bool>(type: "bit", nullable: true, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblUserGroupRow", x => x.intUserGroupRowId);
                });

            migrationBuilder.CreateTable(
                name: "tblUserGroupRowLog",
                columns: table => new
                {
                    intUserGroupRowLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intUserGroupRowId = table.Column<long>(type: "bigint", nullable: false),
                    intUserGroupHeaderId = table.Column<long>(type: "bigint", nullable: false),
                    intUserId = table.Column<long>(type: "bigint", nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    isStatus = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    IsGroupLeader = table.Column<bool>(type: "bit", nullable: true, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblUserGroupRowLog", x => x.intUserGroupRowLogId);
                });

            migrationBuilder.CreateTable(
                name: "tblUserInfo",
                columns: table => new
                {
                    intUserId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strUserName = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    strUserFullName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    strUserEmail = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    strUserPassword = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    strPhotoPath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    strEmployeeId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    strUserMobileNo = table.Column<string>(type: "nvarchar(11)", maxLength: 11, nullable: false),
                    intNatureOfEmploymentId = table.Column<long>(type: "bigint", nullable: true),
                    intUserPositionId = table.Column<long>(type: "bigint", nullable: true),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: false),
                    intUserDivisionId = table.Column<long>(type: "bigint", nullable: true),
                    intUserRoleId = table.Column<long>(type: "bigint", nullable: true),
                    intDesignationId = table.Column<long>(type: "bigint", nullable: true),
                    intDepartmentId = table.Column<long>(type: "bigint", nullable: true),
                    intSectionId = table.Column<long>(type: "bigint", nullable: true),
                    intSubSectionId = table.Column<long>(type: "bigint", nullable: true),
                    intReportingToId = table.Column<long>(type: "bigint", nullable: true),
                    strGender = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    strPresentAddress = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    dteDOB = table.Column<DateTime>(type: "datetime", nullable: true),
                    dteDateOfJoining = table.Column<DateTime>(type: "datetime", nullable: true),
                    isStatus = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblUserInfo", x => x.intUserId);
                });

            migrationBuilder.CreateTable(
                name: "tblUserInfoLog",
                columns: table => new
                {
                    intUserLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intUserId = table.Column<long>(type: "bigint", nullable: false),
                    strUserName = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    strUserFullName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    strUserEmail = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    strUserPassword = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    strPhotoPath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    strEmployeeId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    strUserMobileNo = table.Column<string>(type: "nvarchar(11)", maxLength: 11, nullable: true),
                    intNatureOfEmploymentId = table.Column<long>(type: "bigint", nullable: true),
                    intUserPositionId = table.Column<long>(type: "bigint", nullable: true),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: true),
                    intUserDivisionId = table.Column<long>(type: "bigint", nullable: true),
                    intUserRoleId = table.Column<long>(type: "bigint", nullable: true),
                    intDesignationId = table.Column<long>(type: "bigint", nullable: true),
                    intDepartmentId = table.Column<long>(type: "bigint", nullable: true),
                    intSectionId = table.Column<long>(type: "bigint", nullable: true),
                    intSubSectionId = table.Column<long>(type: "bigint", nullable: true),
                    intReportingToId = table.Column<long>(type: "bigint", nullable: true),
                    strGender = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    strPresentAddress = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    dteDOB = table.Column<DateTime>(type: "datetime", nullable: true),
                    dteDateOfJoining = table.Column<DateTime>(type: "datetime", nullable: true),
                    isStatus = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblUserInfoLog", x => x.intUserLogId);
                });

            migrationBuilder.CreateTable(
                name: "tblUserLogs",
                columns: table => new
                {
                    intLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intUserId = table.Column<long>(type: "bigint", nullable: true),
                    strMessage = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    strJsonPayload = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    strActionType = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__tblUserL__A6C74794ABE87C80", x => x.intLogId);
                });

            migrationBuilder.CreateTable(
                name: "tblUserMenuPermission",
                columns: table => new
                {
                    intUserMenuPermissionId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intUserId = table.Column<long>(type: "bigint", nullable: false),
                    intNavigationItemId = table.Column<long>(type: "bigint", nullable: false),
                    isCreate = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
                    isRead = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
                    isUpdate = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
                    isDelete = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
                    isStatus = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: false),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblUserMenuPermission", x => x.intUserMenuPermissionId);
                });

            migrationBuilder.CreateTable(
                name: "tblUserToken",
                columns: table => new
                {
                    intUserTokenId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strJwtToken = table.Column<string>(name: "strJwtToken ", type: "nvarchar(500)", maxLength: 500, nullable: true),
                    intUserId = table.Column<long>(type: "bigint", nullable: true),
                    dteExpirationTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    dteCurrentTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    StrDeviceId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    strIpAddress = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblUserToken", x => x.intUserTokenId);
                });

            migrationBuilder.CreateTable(
                name: "TblVendorFlowInstance",
                schema: "pro",
                columns: table => new
                {
                    intFlowInstanceId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strVendorCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intFlowHeaderId = table.Column<long>(type: "bigint", nullable: false),
                    intCurrentStepId = table.Column<long>(type: "bigint", nullable: false),
                    strStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: false),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: false),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    IsCancel = table.Column<bool>(type: "bit", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsComplete = table.Column<bool>(type: "bit", nullable: true),
                    intVendorBufferId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblVendorFlowInstance", x => x.intFlowInstanceId);
                });

            migrationBuilder.CreateTable(
                name: "TblVendorFlowInstanceHistory",
                schema: "pro",
                columns: table => new
                {
                    intFlowInstanceHistoryId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intFlowInstanceId = table.Column<long>(type: "bigint", nullable: false),
                    strVendorCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intFlowStepId = table.Column<long>(type: "bigint", nullable: false),
                    strAction = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    strActionType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    strComments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: false),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    IsCancel = table.Column<bool>(type: "bit", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    strNextAction = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__TblVendo__2B13EF6106DB36B0", x => x.intFlowInstanceHistoryId);
                });

            migrationBuilder.CreateTable(
                name: "TblVendorSupItemMaster",
                schema: "pro",
                columns: table => new
                {
                    intVendorItemMasterId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strVendorSuplierCode = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    ItemMasterId = table.Column<int>(type: "int", nullable: true),
                    strVendorItemMasterName = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    CreateBy = table.Column<int>(type: "int", nullable: true),
                    UpdateBy = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    UpdateDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    IsActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__TblVendo__7D6994397F5EB262", x => x.intVendorItemMasterId);
                });

            migrationBuilder.CreateTable(
                name: "TblVendorSupplier",
                schema: "pro",
                columns: table => new
                {
                    intId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IsVendor = table.Column<bool>(type: "bit", nullable: true),
                    IsSupplier = table.Column<bool>(type: "bit", nullable: true),
                    intBusinessUnit = table.Column<int>(type: "int", nullable: true),
                    strBusinessName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    strVendorCode = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    intBusinessType = table.Column<int>(type: "int", nullable: true),
                    intMarketPlace = table.Column<int>(type: "int", nullable: true),
                    strAddress = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    strPhoneNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    strEmail = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    strBankDetail = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    strTaxInfo = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    strVatInfo = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    strServiceLength = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    strContractOrAgreementNo = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    strTradeLicence = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    intProcurementFor = table.Column<int>(type: "int", nullable: true),
                    strBusiOwnerName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    strBusiOwnerPhoneNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    strBusiOwnerEmail = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    CreateBy = table.Column<int>(type: "int", nullable: true),
                    UpdateBy = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__TblVendo__3214EC0716531AD7", x => x.intId);
                });

            migrationBuilder.CreateTable(
                name: "TblVendorSupplierFile",
                schema: "pro",
                columns: table => new
                {
                    intFileId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strVendorCode = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    strFilePath = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    strFileName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    CreateBy = table.Column<int>(type: "int", nullable: true),
                    UpdateBy = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__TblVendo__6F0F98BF8535A0CC", x => x.intFileId);
                });

            migrationBuilder.CreateTable(
                name: "TblVendSupplItemCetagory",
                schema: "pro",
                columns: table => new
                {
                    intVendorItemCategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strVendorSuplierCode = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    intItemCategoryID = table.Column<int>(type: "int", nullable: true),
                    strVendorItemCategoryName = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    CreateBy = table.Column<int>(type: "int", nullable: true),
                    UpdateBy = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    UpdateDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    IsActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__TblVendS__FF759C343198D4F9", x => x.intVendorItemCategoryId);
                });

            migrationBuilder.CreateTable(
                name: "TblVendSupplItemGroup",
                schema: "pro",
                columns: table => new
                {
                    intVendorItemGroupId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strVendorSuplierCode = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    intItemGroupID = table.Column<int>(type: "int", nullable: true),
                    strVendorItemGroupName = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    CreateBy = table.Column<int>(type: "int", nullable: true),
                    UpdateBy = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    UpdateDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    IsActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__TblVendS__F8BF734F1A621682", x => x.intVendorItemGroupId);
                });

            migrationBuilder.CreateTable(
                name: "TblVendSuppProduct",
                schema: "pro",
                columns: table => new
                {
                    intVendorProductId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strVendorSuplierCode = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    intProductID = table.Column<int>(type: "int", nullable: true),
                    strVendorProductName = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    CreateBy = table.Column<int>(type: "int", nullable: true),
                    UpdateBy = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    UpdateDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    IsActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__TblVendS__ABB411634C3BD44A", x => x.intVendorProductId);
                });

            migrationBuilder.CreateTable(
                name: "tblVolume",
                schema: "rnd",
                columns: table => new
                {
                    intVolumeId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strVolumeName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    strVolumeCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblVolume", x => x.intVolumeId);
                });

            migrationBuilder.CreateTable(
                name: "tblVolumeLog",
                schema: "rnd",
                columns: table => new
                {
                    intVolumeLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intVolumeId = table.Column<long>(type: "bigint", nullable: false),
                    strVolumeName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    strVolumeCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblVoumeLog", x => x.intVolumeLogId);
                });

            migrationBuilder.CreateTable(
                name: "tblWorkOrderSubTask",
                schema: "rnd",
                columns: table => new
                {
                    intWorkOrderSubTaskId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strWorkOrderNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intBookPlanHeaderId = table.Column<long>(type: "bigint", nullable: true),
                    intBookPlanRowId = table.Column<long>(type: "bigint", nullable: true),
                    intBookPlanTaskId = table.Column<long>(type: "bigint", nullable: true),
                    intBookPlanSubTaskId = table.Column<long>(type: "bigint", nullable: true),
                    strBookCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IntSubTaskAssigneeUserId = table.Column<long>(type: "bigint", nullable: true),
                    numReceivedAmount = table.Column<decimal>(type: "numeric(18,6)", nullable: true),
                    numAssignAmount = table.Column<decimal>(type: "numeric(18,6)", nullable: true),
                    intBookPlanUnitId = table.Column<long>(type: "bigint", nullable: false),
                    dteSubTaskStartTime = table.Column<DateTime>(type: "datetime", nullable: false),
                    dteSubTaskEndTime = table.Column<DateTime>(type: "datetime", nullable: false),
                    strCurrentStatus = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    isDone = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
                    isPause = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
                    isAccept = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    isStatus = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    isBillGenerate = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
                    strComment = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblWorkOrderSubTask", x => x.intWorkOrderSubTaskId);
                });

            migrationBuilder.CreateTable(
                name: "tblWorkOrderSubTaskLog",
                schema: "rnd",
                columns: table => new
                {
                    intWorkOrderSubTaskLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intWorkOrderSubTaskId = table.Column<long>(type: "bigint", nullable: false),
                    strWorkOrderNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    intBookPlanHeaderId = table.Column<long>(type: "bigint", nullable: true),
                    intBookPlanRowId = table.Column<long>(type: "bigint", nullable: true),
                    intBookPlanTaskId = table.Column<long>(type: "bigint", nullable: true),
                    intBookPlanSubTaskId = table.Column<long>(type: "bigint", nullable: true),
                    strBookCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IntSubTaskAssigneeUserId = table.Column<long>(type: "bigint", nullable: true),
                    numAssignAmount = table.Column<decimal>(type: "numeric(18,6)", nullable: true),
                    numReceivedAmount = table.Column<decimal>(type: "numeric(18,6)", nullable: true),
                    intBookPlanUnitId = table.Column<long>(type: "bigint", nullable: true),
                    strCurrentStatus = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    strActionType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    strPauseReason = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    isDone = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
                    isPause = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
                    isAccept = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    isStatus = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    isBillGenerate = table.Column<bool>(type: "bit", nullable: true, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblWorkOrderSubTaskLog", x => x.intWorkOrderSubTaskLogId);
                });

            migrationBuilder.CreateTable(
                name: "tblWriterBillGeneration",
                schema: "rnd",
                columns: table => new
                {
                    intWriterBillGenerationId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strWriterBillGenerationNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    strBookCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    strWorkOrderNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    numAcceptedWork = table.Column<decimal>(type: "numeric(18,6)", nullable: true),
                    numBillAmountMin = table.Column<decimal>(type: "numeric(18,6)", nullable: true),
                    numBillAmountMax = table.Column<decimal>(type: "numeric(18,6)", nullable: true),
                    numAdvisedAmount = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    strComment = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    intWriterUserId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblWriterBillGeneration", x => x.intWriterBillGenerationId);
                });

            migrationBuilder.CreateTable(
                name: "tblWriterBillGenerationLog",
                schema: "rnd",
                columns: table => new
                {
                    intWriterBillGenerationLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intWriterBillGenerationId = table.Column<long>(type: "bigint", nullable: false),
                    strWriterBillGenerationNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    strBookCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    strWorkOrderNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    numAcceptedWork = table.Column<decimal>(type: "numeric(18,6)", nullable: true),
                    numBillAmountMin = table.Column<decimal>(type: "numeric(18,6)", nullable: true),
                    numBillAmountMax = table.Column<decimal>(type: "numeric(18,6)", nullable: true),
                    numAdvisedAmount = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    strComment = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    intWriterUserId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblWriterBillGenerationLog", x => x.intWriterBillGenerationLogId);
                });

            migrationBuilder.CreateTable(
                name: "tblWriterPaymentFlow",
                schema: "rnd",
                columns: table => new
                {
                    intWriterPaymentFlowId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strWriterPaymentRequestNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intWriterUserId = table.Column<long>(type: "bigint", nullable: false),
                    strBookCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    intFlowHeaderId = table.Column<long>(type: "bigint", nullable: false),
                    intCurrentStepId = table.Column<long>(type: "bigint", nullable: false),
                    strStatus = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    numProposedAmount = table.Column<decimal>(type: "numeric(18,6)", nullable: true),
                    numApprovedAmount = table.Column<decimal>(type: "numeric(18,6)", nullable: true),
                    intUserBankId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: false),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsCancel = table.Column<bool>(type: "bit", nullable: false),
                    IsComplete = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    strComment = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    intSubjectId = table.Column<long>(type: "bigint", nullable: true),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__tblWrite__002449BF46ADD577", x => x.intWriterPaymentFlowId);
                });

            migrationBuilder.CreateTable(
                name: "tblWriterPaymentFlowHistory",
                schema: "rnd",
                columns: table => new
                {
                    intWriterPaymentFlowHistoryId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intWriterPaymentFlowId = table.Column<long>(type: "bigint", nullable: false),
                    intFlowStepId = table.Column<long>(type: "bigint", nullable: false),
                    strAction = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    strNextAction = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    strActionType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    strComment = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: false),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsCancel = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__tblWrite__E533DC464E752D4E", x => x.intWriterPaymentFlowHistoryId);
                });

            migrationBuilder.CreateTable(
                name: "tblWriterTransaction",
                schema: "rnd",
                columns: table => new
                {
                    intWriterTransactionId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strWriterTransactionNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intWriterId = table.Column<long>(type: "bigint", nullable: false),
                    strWriterBillNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    strTransactionType = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    numBillAmount = table.Column<decimal>(type: "numeric(18,6)", nullable: true, defaultValue: 0m),
                    numPaymentAmount = table.Column<decimal>(type: "numeric(18,6)", nullable: true, defaultValue: 0m),
                    dteTransactionDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    strDescription = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: false),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__tblWrite__BC86242716376E5A", x => x.intWriterTransactionId);
                });

            migrationBuilder.CreateTable(
                name: "tblWriterTransactionLog",
                schema: "rnd",
                columns: table => new
                {
                    intWriterTransactionLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intWriterTransactionId = table.Column<long>(type: "bigint", nullable: false),
                    strWriterTransactionNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    intWriterId = table.Column<long>(type: "bigint", nullable: false),
                    strWriterBillNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    strTransactionType = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    numBillAmount = table.Column<decimal>(type: "numeric(18,6)", nullable: true),
                    numPaymentAmount = table.Column<decimal>(type: "numeric(18,6)", nullable: true),
                    dteTransactionDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    strDescription = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: false),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblWriterTransactionLog", x => x.intWriterTransactionLogId);
                });

            migrationBuilder.CreateTable(
                name: "tblWriterTransactionSummary",
                schema: "rnd",
                columns: table => new
                {
                    intWriterId = table.Column<long>(type: "bigint", nullable: false),
                    dteMonthYear = table.Column<DateOnly>(type: "date", nullable: false),
                    numTotalBalance = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numTotalGeneratedBalance = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    numTotalPaymentAmount = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())"),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    numLastPaymentAmount = table.Column<decimal>(type: "numeric(18,6)", nullable: true, defaultValue: 0m),
                    dteLastPaymentDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__tblWrite__A3A57F0323E9A651", x => new { x.intWriterId, x.dteMonthYear });
                });

            migrationBuilder.CreateTable(
                name: "tblYear",
                schema: "rnd",
                columns: table => new
                {
                    intYearId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    strYearNameEnglish = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    strYearNameBangla = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblYear", x => x.intYearId);
                });

            migrationBuilder.CreateTable(
                name: "tblYearLog",
                schema: "rnd",
                columns: table => new
                {
                    intYearLogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    intYearId = table.Column<long>(type: "bigint", nullable: false),
                    strYearNameEnglish = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    strYearNameBangla = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    intBusinessUnitId = table.Column<long>(type: "bigint", nullable: true),
                    intUpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    intCreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    dteUpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    dteCreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblYearLog", x => x.intYearLogId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblBookInfoBuffer_BookCategoryId",
                schema: "rnd",
                table: "tblBookInfoBuffer",
                column: "intBookCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_tblBookInfoBuffer_BookCode",
                schema: "rnd",
                table: "tblBookInfoBuffer",
                column: "strBookCode");

            migrationBuilder.CreateIndex(
                name: "IX_tblBookInfoBuffer_BusinessUnitId",
                schema: "rnd",
                table: "tblBookInfoBuffer",
                column: "intBusinessUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_tblBookInfoBuffer_MainBookCode",
                schema: "rnd",
                table: "tblBookInfoBuffer",
                column: "strMainBookCode");

            migrationBuilder.CreateIndex(
                name: "IX_tblBookInfoBuffer_SubjectId",
                schema: "rnd",
                table: "tblBookInfoBuffer",
                column: "intSubjectId");

            migrationBuilder.CreateIndex(
                name: "UQ__tblGloba__337DE361405E8E37",
                table: "tblGlobalSettings",
                column: "strSettingkey",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblAdjustmentFlow",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblAdjustmentFlowHistory",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblAdjustmentValue",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblAgreementDetailsRow",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblAgreementHeader",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblAgreementUserRow",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblApiHit");

            migrationBuilder.DropTable(
                name: "TblApprovedVendorSuppliers",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "tblBankInfo");

            migrationBuilder.DropTable(
                name: "tblBankInfoLog");

            migrationBuilder.DropTable(
                name: "tblBasicInfo",
                schema: "cst");

            migrationBuilder.DropTable(
                name: "TblBillFlowInstance",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "TblBillFlowInstanceHistory",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "tblBillGenerationFlow",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblBillGenerationFlowHistory",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "TblBillPaymentRequest",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "TblBillPaymentRequestApproved",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "tblBonusCategory",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblBonusCategoryLog",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblBookBindingType",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblBookBindingTypeLog",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblBookCategory",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblBookCategoryLog",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblBookClass",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblBookClassLog",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblBookCover",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblBookCoverLog",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblBookGroup",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblBookGroupCode",
                schema: "cst");

            migrationBuilder.DropTable(
                name: "tblBookGroupLog",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblBookInfo",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblBookInfoBuffer",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblBookMeasurements",
                schema: "cst");

            migrationBuilder.DropTable(
                name: "tblBookMode",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblBookModeLog",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblBookOption",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblBookOptionLog",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblBookPageInfo",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblBookPlanHeader",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblBookPlanHeaderLog",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblBookPlanRow",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblBookPlanRowLog",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblBookPlanRowSubTask",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblBookPlanRowSubTaskLog",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblBookPlanSubTask",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblBookPlanSubTaskLog",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblBookPlanTask",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblBookPlanTaskLog",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblBookPlanUnit",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblBookPlanUnitLog",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblBookSettings",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblBookSettingsLog",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblBookSize",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblBookSizeLog",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblBookSource",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblBookType",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblBookTypeLog",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "TblBusinessTypes",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "tblBusinessUnit");

            migrationBuilder.DropTable(
                name: "tblBusinessUnitLog");

            migrationBuilder.DropTable(
                name: "TblComparativeStatementFiles",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "TblComparativeStatements",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "TblComparativeStatementsApproved",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "TblComparativeStatementsMasterInfo",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "TblContactPerson",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "tblCostingAttribute",
                schema: "cst");

            migrationBuilder.DropTable(
                name: "tblCostingBasicInfo",
                schema: "cst");

            migrationBuilder.DropTable(
                name: "tblCostingForma",
                schema: "cst");

            migrationBuilder.DropTable(
                name: "tblCostingInner",
                schema: "cst");

            migrationBuilder.DropTable(
                name: "tblCostingPhaseTracking",
                schema: "cst");

            migrationBuilder.DropTable(
                name: "tblCostingPostani",
                schema: "cst");

            migrationBuilder.DropTable(
                name: "tblCountry",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "TblCSFlowInstance",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "TblCSFlowInstanceHistory",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "tblDepartment");

            migrationBuilder.DropTable(
                name: "tblDepartmentLog");

            migrationBuilder.DropTable(
                name: "tblDesignation");

            migrationBuilder.DropTable(
                name: "tblDesignationLog");

            migrationBuilder.DropTable(
                name: "tblDeviceLock");

            migrationBuilder.DropTable(
                name: "tblDivision");

            migrationBuilder.DropTable(
                name: "tblDivisionLog");

            migrationBuilder.DropTable(
                name: "tblFinancialYear",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblFinancialYearLog",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblFlowHeader");

            migrationBuilder.DropTable(
                name: "tblFlowInstance",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblFlowInstanceHistory",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblFlowStatus");

            migrationBuilder.DropTable(
                name: "tblFlowStepsListRow");

            migrationBuilder.DropTable(
                name: "tblFlowStepsRowRelation");

            migrationBuilder.DropTable(
                name: "tblFlowUserStepsRow");

            migrationBuilder.DropTable(
                name: "TblFunctions",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "tblGlobalSettings");

            migrationBuilder.DropTable(
                name: "TblGoodsReciveNumber",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "TblGoodsReciveNumberToBillApproved",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "TblItemCategory",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "TblItemGroup",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "TblItemMaster",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "tblJobExecutionLog");

            migrationBuilder.DropTable(
                name: "TblMarketplace",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "tblMatterArchive",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblMatterArchiveLog",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblMenuGroupRow");

            migrationBuilder.DropTable(
                name: "tblMenuGroupRowLog");

            migrationBuilder.DropTable(
                name: "tblMenuShortcut");

            migrationBuilder.DropTable(
                name: "tblNatureOfEmployment");

            migrationBuilder.DropTable(
                name: "tblNatureOfEmploymentLog");

            migrationBuilder.DropTable(
                name: "tblNavigationItem");

            migrationBuilder.DropTable(
                name: "tblNavigationItemLog");

            migrationBuilder.DropTable(
                name: "tblNotifications");

            migrationBuilder.DropTable(
                name: "tblNotificationsGroups");

            migrationBuilder.DropTable(
                name: "tblNotificationsUserGroup");

            migrationBuilder.DropTable(
                name: "tblOpExMargin",
                schema: "cst");

            migrationBuilder.DropTable(
                name: "tblPaper",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblPaperGSM",
                schema: "cst");

            migrationBuilder.DropTable(
                name: "tblPaperLog",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblPaperSize",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblPaperSizeLog",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblPart",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblPartLog",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblPastingFormaInfo",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblPastingInnerInfo",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblPastingOrder",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblPastingPostaniInfo",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblPauseReason",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblPauseReasonLog",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "TblPaymentRequistFlowInstance",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "TblPaymentRequistFlowInstanceHistory",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "TblPOFiles",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "tblPosition");

            migrationBuilder.DropTable(
                name: "tblPositionLog");

            migrationBuilder.DropTable(
                name: "TblPOVendorTermsAndConditions",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "tblPreProductionCost",
                schema: "cst");

            migrationBuilder.DropTable(
                name: "TblProcurementBillGenerate",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "TblProcurementBillGenerateApproved",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "TblProcurementType",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "TblProduct",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "tblProductionCost",
                schema: "cst");

            migrationBuilder.DropTable(
                name: "tblProductionCostDetails",
                schema: "cst");

            migrationBuilder.DropTable(
                name: "TblProducts",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "tblProject",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblProjectLog",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblProjectSeries",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblProjectSeriesLog",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblPublisher",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblPublisherLog",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "TblPurchaseOrder",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "TblQualityAssurance",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "tblReportingTo");

            migrationBuilder.DropTable(
                name: "tblReportingToLog");

            migrationBuilder.DropTable(
                name: "TblRequestForQuotation",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "TblRequestForQuotationVendorList",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "TblRequests",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "TblRequisition",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "TblRequisitionApproved",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "TblRequisitionFlowInstance",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "TblRequsitionFlowInstanceHistory",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "tblRnDSection",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblRnDSectionLog",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblRoleHeader");

            migrationBuilder.DropTable(
                name: "tblRoleHeaderLog");

            migrationBuilder.DropTable(
                name: "tblRoleRow");

            migrationBuilder.DropTable(
                name: "tblRoleRowLog");

            migrationBuilder.DropTable(
                name: "tblSection");

            migrationBuilder.DropTable(
                name: "tblSectionLog");

            migrationBuilder.DropTable(
                name: "TblStoreGodownFlowInstance",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "TblStoreGodownFlowInstanceHistory",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "TblStoreOrGodown",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "TblStoreOrGodownApproved",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "tblSubject",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblSubjectLog",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblSubSection");

            migrationBuilder.DropTable(
                name: "tblSubSectionLog");

            migrationBuilder.DropTable(
                name: "tblSubTaskProgressReport",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblSystemRoleName");

            migrationBuilder.DropTable(
                name: "tblSystemUserRolePermission");

            migrationBuilder.DropTable(
                name: "TblUnitOfMeasurement",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "tblUserActivityLogs");

            migrationBuilder.DropTable(
                name: "tblUserBankInfo");

            migrationBuilder.DropTable(
                name: "tblUserBankInfoLog");

            migrationBuilder.DropTable(
                name: "tblUserGroupHeader");

            migrationBuilder.DropTable(
                name: "tblUserGroupHeaderLog");

            migrationBuilder.DropTable(
                name: "tblUserGroupRow");

            migrationBuilder.DropTable(
                name: "tblUserGroupRowLog");

            migrationBuilder.DropTable(
                name: "tblUserInfo");

            migrationBuilder.DropTable(
                name: "tblUserInfoLog");

            migrationBuilder.DropTable(
                name: "tblUserLogs");

            migrationBuilder.DropTable(
                name: "tblUserMenuPermission");

            migrationBuilder.DropTable(
                name: "tblUserToken");

            migrationBuilder.DropTable(
                name: "TblVendorFlowInstance",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "TblVendorFlowInstanceHistory",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "TblVendorSupItemMaster",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "TblVendorSupplier",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "TblVendorSupplierFile",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "TblVendSupplItemCetagory",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "TblVendSupplItemGroup",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "TblVendSuppProduct",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "tblVolume",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblVolumeLog",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblWorkOrderSubTask",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblWorkOrderSubTaskLog",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblWriterBillGeneration",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblWriterBillGenerationLog",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblWriterPaymentFlow",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblWriterPaymentFlowHistory",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblWriterTransaction",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblWriterTransactionLog",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblWriterTransactionSummary",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblYear",
                schema: "rnd");

            migrationBuilder.DropTable(
                name: "tblYearLog",
                schema: "rnd");
        }
    }
}
