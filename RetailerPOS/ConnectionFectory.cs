using System.Diagnostics;

namespace ALF_Fusion
{
    public class ConnectionFectory
    {
       public static void Connection()
        {
            // Build configuration to read appsettings.json
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            var configuration = builder.Build();
            var connectionString = configuration.GetConnectionString("Production");

            // Define the scaffold command
            string scaffoldCommand = $@"scaffold-DbContext ""{connectionString}""Microsoft.EntityFrameworkCore.SqlServer -OutputDir ""DbContexts/Models"" -ContextDir ""DbContexts"" -Context ""ALFGRPDB"" -t dbo.tblBusinessUnit,dbo.tblBusinessUnitLog,dbo.tblUserToken,dbo.tblDeviceLock,dbo.tblUserLogs,dbo.tblJobExecutionLog,dbo.tblGlobalSettings,dbo.tblUserInfo,dbo.tblUserInfoLog,dbo.tblSystemRoleName,dbo.tblSystemUserRolePermission,dbo.tblUserBankInfo,dbo.tblUserBankInfoLog,dbo.tblBankInfo,dbo.tblBankInfoLog,dbo.tblNatureOfEmployment,dbo.tblNatureOfEmploymentLog,dbo.tblPosition,dbo.tblPositionLog,dbo.tblDivision,dbo.tblDivisionLog,dbo.tblDesignation,dbo.tblDesignationLog,dbo.tblDepartment,dbo.tblDepartmentLog,dbo.tblSection,dbo.tblSectionLog,dbo.tblSubSection,dbo.tblSubSectionLog,dbo.tblReportingTo,dbo.tblReportingToLog,tblApiHit,dbo.tblNotifications,dbo.tblNotificationsGroups,dbo.tblNotificationsUserGroup,dbo.tblNavigationItem,dbo.tblNavigationItemLog,dbo.tblRoleHeader,dbo.tblRoleHeaderLog,dbo.tblRoleRow,dbo.tblRoleRowLog,dbo.tblUserGroupHeader,dbo.tblUserGroupHeaderLog,dbo.tblUserGroupRow,dbo.tblUserGroupRowLog,dbo.tblMenuGroupRow,dbo.tblMenuGroupRowLog,dbo.tblUserMenuPermission,dbo.tblUserMenuPermission,dbo.tblMenuShortcut,dbo.tblUserActivityLogs,dbo.tblFlowStatus,dbo.tblFlowHeader,dbo.tblFlowStepsListRow,dbo.tblFlowUserStepsRow,dbo.tblFlowStepsRowRelation,rnd.tblFlowInstance,rnd.tblFlowInstanceHistory,rnd.tblBonusCategory,rnd.tblBonusCategoryLog,rnd.tblBookCategory,rnd.tblBookCategoryLog,rnd.tblBookClass,rnd.tblBookClassLog,rnd.tblBookGroup,rnd.tblBookGroupLog,rnd.tblBookMode,rnd.tblBookModeLog,rnd.tblBookType,rnd.tblBookTypeLog,rnd.tblBookOption,rnd.tblBookOptionLog,rnd.tblPaper,rnd.tblPaperLog,rnd.tblPart,rnd.tblPartLog,rnd.tblProjectSeries,rnd.tblProjectSeriesLog,rnd.tblRnDSection,rnd.tblRnDSectionLog,rnd.tblSubject,rnd.tblSubjectLog,rnd.tblVolume,rnd.tblVolumeLog,rnd.tblYear,rnd.tblYearLog,rnd.tblBookInfo,rnd.tblBookSource,rnd.tblBookInfoBuffer,rnd.tblFinancialYear,rnd.tblFinancialYearLog,rnd.tblProject,rnd.tblProjectLog,rnd.tblCountry,rnd.tblPublisher,rnd.tblPublisherLog,rnd.tblBookSize,rnd.tblBookSizeLog,rnd.tblPaperSize,rnd.tblPaperSizelog,rnd.tblBookPlanTask,rnd.tblBookPlanTaskLog,rnd.tblBookPlanSubTask,rnd.tblBookPlanSubTaskLog,rnd.tblBookPlanHeader,rnd.tblBookPlanHeaderLog,rnd.tblBookPlanRow,rnd.tblBookPlanRowLog,rnd.tblBookPlanRowSubTask,rnd.tblBookPlanRowSubTaskLog,rnd.tblBookPlanUnit,rnd.tblBookPlanUnitLog,rnd.tblPauseReason,rnd.tblPauseReasonLog,rnd.tblAgreementHeader,rnd.tblAgreementUserRow,rnd.tblAgreementDetailsRow,rnd.tblWorkOrderSubTask,rnd.tblWorkOrderSubTaskLog,rnd.tblBookCover,rnd.tblBookCoverLog,rnd.tblBookBindingType,rnd.tblBookBindingTypeLog,rnd.tblBookSettings,rnd.tblBookSettingsLog,rnd.tblPastingOrder,rnd.tblBookPageInfo,rnd.tblPastingInnerInfo,rnd.tblPastingFormaInfo,rnd.tblPastingPostaniInfo,rnd.tblWriterBillGeneration,rnd.tblWriterBillGenerationLog,rnd.tblWriterTransaction,rnd.tblWriterTransactionLog,rnd.tblWriterPaymentFlow,rnd.tblWriterPaymentFlowHistory,rnd.tblWriterTransactionSummary,rnd.tblMatterArchive,rnd.tblMatterArchiveLog,rnd.tblSubTaskProgressReport,rnd.tblAdjustmentFlow,rnd.tblAdjustmentFlowHistory,rnd.tblAdjustmentValue, pro.TblContactPerson, pro.TblVendorSupplier, pro.TblApprovalFlow, pro.TblFunctions,pro.TblRequests, pro.TblVendorSupplierFile,pro.TblBusinessTypes,pro.TblMarketplace,pro.TblProcurementType,pro.TblItemGroup,pro.TblItemCategory,pro.TblProduct, pro.TblVendorSupItemMaster,pro.TblVendSupplItemGroup,pro.TblVendSupplItemCetagory,pro.TblVendSuppProduct , pro.TblApprovedVendorSuppliers, pro.TblVendorFlowInstanceHistory ,pro.TblVendorFlowInstance,pro.GetVendorStatusDetails,pro.TblProductItem,pro.TblRequisition,pro.TblRequisitionFlowInstance,pro.TblRequsitionFlowInstanceHistory,pro.TblRequisitionApproved,pro.TblStoreOrGodown -f -NoPluralize";

            Console.WriteLine("Running scaffold command:");
            Console.WriteLine(scaffoldCommand);

            // Execute the command
            ExecuteCommand(scaffoldCommand);
        }

       public static void ExecuteCommand(string command)
        {
            var processInfo = new ProcessStartInfo("cmd.exe", "/c " + command)
            {
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var process = Process.Start(processInfo);
            process.WaitForExit();

            // Output scaffold results
            Console.WriteLine(process.StandardOutput.ReadToEnd());
        }
    }
}
