namespace AFP.DTOS.DTOs.Costing
{
    public class tblBookCostingDataDto
    {
        public string CurrentTab { get; set; } = string.Empty!;
        public string NextTab {  get; set; }= string.Empty!;
        public string BookCode { get; set; } = string.Empty!;
        public long UpdatedBy { get; set; }
        public tblCostingBasicInfoDto? BasicInfo { get; set; }
        public tblBookMeasurementDto? BookMeasurement { get; set; }
        public tblPreProductionCostDto? PreProductionCost { get; set; }
        public tblProductionCostDto? ProductionCost { get; set; }
        public tblOpExMarginsDto? OpExMargins { get; set; }
    }

    #region CostingBasicInfo
    public class tblCostingBasicInfoDto
    {
        public long BasicInfoId { get; set; }
        public string? BasicInfoTab { get; set; }
        public long BookQuantity { get; set; }
        public tblCostingFormaDto CostingForma { get; set; } = new tblCostingFormaDto();
        public tblCostingInnerDto CostingInner { get; set; } = new tblCostingInnerDto();
        public tblCostingPostaniDto CostingPostani { get; set; } = new tblCostingPostaniDto();
        public long PaperWastage { get; set; }
        public long SalesReturn { get; set; }
        public decimal TotalForma { get; set; }
    }

    public class tblCostingFormaDto
    {
        public decimal BlackColor { get; set; }
        public decimal OneColor { get; set; }
        public decimal TwoColor { get; set; }
        public decimal ThreeColor { get; set; }
        public decimal FourColor { get; set; }
        public decimal TotalColor { get; set; }
    }
    public class tblCostingInnerDto
    {
        public decimal BlackColor { get; set; }
        public decimal OneColor { get; set; }
        public decimal TwoColor { get; set; }
        public decimal ThreeColor { get; set; }
        public decimal FourColor { get; set; }
        public decimal TotalColor { get; set; }
    }
    public class tblCostingPostaniDto
    {
        public decimal BlackColor { get; set; }
        public decimal OneColor { get; set; }
        public decimal TwoColor { get; set; }
        public decimal ThreeColor { get; set; }
        public decimal FourColor { get; set; }
        public decimal TotalColor { get; set; }
    }
    #endregion

    #region BookMeasurement
    public class tblBookMeasurementDto
    {
        public long BookMeasurementsId { get; set; }
        public string? MeasurementTab { get; set; }
        public tblPaperMeasurementsDto PaperMeasurements { get; set; } = new tblPaperMeasurementsDto();
        public tblInnerMeasurementsDto InnerMeasurements { get; set; } = new tblInnerMeasurementsDto();
        public tblPostaniMeasurementsDto PostaniMeasurements { get; set; } = new tblPostaniMeasurementsDto();
        public tblCoverMeasurementsDto CoverMeasurements { get; set; } = new tblCoverMeasurementsDto();
        public class tblPaperMeasurementsDto
        {
            public long PaperCategoryId { get; set; }
            public long PaperTypeId { get; set; }
            public string? PaperType { get; set; }
            public long PaperSizeId { get; set; }
            public string? PaperSize { get; set; }
            public long PaperGSMId { get; set; }
            public long? PaperGSM { get; set; }
            public long SettingsId { get; set; }
            public string? Settings { get; set; }
        }

        public class tblInnerMeasurementsDto
        {
            public long InnerCategoryId { get; set; }
            public long InnerTypeId { get; set; }
            public string? InnerType { get; set; }
            public long InnerSizeId { get; set; }
            public string? InnerSize { get; set; }
            public long InnerGSMId { get; set; }
            public long InnerGSM { get; set; }
            public long SettingsId { get; set; }
            public string? Settings { get; set; }
        }

        public class tblPostaniMeasurementsDto
        {
            public long PostaniCategoryId { get; set; }
            public long PostaniTypeId { get; set; }
            public string? PostaniType { get; set; }
            public long PostaniSizeId { get; set; }
            public string? PostaniSize { get; set; }
            public long PostaniGSMId { get; set; }
            public long PostaniGSM { get; set; }
            public long SettingsId { get; set; }
            public string? Settings { get; set; }
        }

        public class tblCoverMeasurementsDto
        {
            public long CoverCategoryId { get; set; }
            public long CoverTypeId { get; set; }
            public string? CoverType { get; set; }
            public long CoverSizeId { get; set; }
            public string? CoverSize { get; set; }
            public long CoverGSMId { get; set; }
            public long CoverGSM { get; set; }
            public long SettingsId { get; set; }
            public string? Settings { get; set; }
            public long BindingTypeId { get; set; }
            public string? BindingType { get; set; }
        }
    }
    public class tblPaperMeasurementsDto
    {
        public string PaperType { get; set; }
        public string PaperSize { get; set; }
        public int PaperGSM { get; set; }
        public string Settings { get; set; }
    }

    public class tblInnerMeasurementsDto
    {
        public string InnerType { get; set; }
        public string InnerSize { get; set; }
        public int InnerGSM { get; set; }
        public string Settings { get; set; }
    }

    public class tblPostaniMeasurementsDto
    {
        public string PostaniType { get; set; }
        public string PostaniSize { get; set; }
        public int PostaniGSM { get; set; }
        public string Settings { get; set; }
    }

    public class tblCoverMeasurementsDto
    {
        public string CoverType { get; set; }
        public string CoverSize { get; set; }
        public int CoverGSM { get; set; }
        public string Settings { get; set; }
        public string BindingType { get; set; }
    }
    #endregion

    #region PreProductionCost
    public class tblPreProductionCostDto
    {
        public long PreProductionCostId { get; set; }
        public string? PreProductionTab { get; set; }
        public PreProductionCostItem? Writing { get; set; }
        public PreProductionCostItem? Editing { get; set; }
        public PreProductionCostItem? ProofReading { get; set; }
        public PreProductionCostItem? ComputerPhotocopy { get; set; }
        public PreProductionCostItem? LetterSetting { get; set; }
        public PreProductionCostItem? InnerDesign { get; set; }
        public PreProductionCostItem? Pasting { get; set; }
        public PreProductionCostItem? DesigningCover { get; set; }
        public PreProductionCostItem? RnDOverhead { get; set; }
        public decimal? PreProductionTotalCost { get; set; }
        public class PreProductionCostItem
        {
            public decimal Quantity { get; set; }
            public decimal UnitCost { get; set; }
            public decimal Total { get; set; }
        }
    }
    #endregion

    #region ProductionCost

    public class tblProductionCostDto
    {
        public long? ProductionCostId { get; set; }
        public PlateCosts? Plates { get; set; }
        public PaperCosts? Papers { get; set; }
        public PrintingProcesses? Printing { get; set; }
        public PostPrintingProcesses? PostPrinting { get; set; }
        public decimal? TotalProductionCost { get; set; }

        // Reusable cost item structure
        public class ProductionCostItem
        {
            public decimal Factor { get; set; }
            public decimal Quantity { get; set; }
            public decimal UnitCost { get; set; }
            public decimal Total { get; set; }
        }

        // Plate-related costs
        public class PlateCosts
        {
            public ProductionCostItem? PlateForFormaBlack { get; set; }
            public ProductionCostItem? PlateProcessingBlack { get; set; }
            public ProductionCostItem? PlateForForma4Color { get; set; }
            public ProductionCostItem? PlateProcessing4Color { get; set; } 
            public ProductionCostItem? CoverPlate { get; set; } 
            public ProductionCostItem? CoverPlateProcessing { get; set; }
            public ProductionCostItem? InnerPlate4Color { get; set; }
            public ProductionCostItem? InnerPlateProcessing4Color { get; set; }
            public ProductionCostItem? InnerPlate1Color { get; set; }
            public ProductionCostItem? InnerPlateProcessing1Color { get; set; }
        }

        // Paper-related costs
        public class PaperCosts
        {
            public ProductionCostItem? PaperForFormaMainContent { get; set; }
            public ProductionCostItem? PaperForFormaCarrying { get; set; }
            public ProductionCostItem? CoverPaper { get; set; }
            public ProductionCostItem? CoverPaperCarrying { get; set; }
            public ProductionCostItem? InnerPaper { get; set; }
            public ProductionCostItem? InnerPaperCarrying { get; set; }
            public ProductionCostItem? PostaniPaper { get; set; }
            public ProductionCostItem? PostaniPaperCarrying { get; set; }
            public ProductionCostItem? MainForma4ColorPaper { get; set; }
            public ProductionCostItem? MainForma4ColorPaperCarrying { get; set; }
        }

        // Printing processes
        public class PrintingProcesses
        {
            public ProductionCostItem? PrintingOfFormaBlack { get; set; }
            public ProductionCostItem? PrintingOfForma4Color { get; set; }
            public ProductionCostItem? PrintingOfInner1Color { get; set; }
            public ProductionCostItem? PrintingOfInner4Color { get; set; }
            public ProductionCostItem? PrintingOfCover4Color { get; set; }
        }

        // Post-printing processes
        public class PostPrintingProcesses
        {
            public ProductionCostItem? LaminationOfCover { get; set; }
            public ProductionCostItem? NumberingOfCover { get; set; }
            public ProductionCostItem? CreasingOfCover { get; set; }
            public ProductionCostItem? CoverCarrying { get; set; }
            public ProductionCostItem? Binding { get; set; }
            public ProductionCostItem? FinishedBooksCarrying { get; set; }
            public ProductionCostItem? ProductionOverhead { get; set; }
        }
    }

    #endregion

    #region OpEx & Margins

    public class tblOpExMarginsDto
    {
        public long OpExMarginId { get; set; }
        public decimal TotalCost { get; set; }
        public decimal QuantityAfterProductionLoss { get; set; }
        public decimal ProductionCostPerUnit { get; set; }
        public OpExCosts OperationalExpenses { get; set; } = new OpExCosts();
        public decimal FinalSellingPrice { get; set; }

        // Nested class for Operational Expenses
        public class OpExCosts
        {
            public CostItem? OpExAdExp { get; set; } = new CostItem();
            public CostItem? MarketingDepartmentOverhead { get; set; } = new CostItem();
            public CostItem? SalesCommission { get; set; } = new CostItem();
            public CostItem? IDevelopmentProgramCost { get; set; } = new CostItem();
            public CostItem? CashBackCommission { get; set; } = new CostItem();
            public CostItem? ProfitMargin { get; set; } = new CostItem();
            public CostItem? ReturnAdjustmentCost { get; set; } = new CostItem();
            public decimal PriceWithoutConsideringReturn { get; set; }
            public decimal OpExSubTotal { get; set; }
        }

        // Reusable CostItem structure
        public class CostItem
        {
            public decimal Factor { get; set; }
            public decimal Total { get; set; }
        }
    }
    #endregion
}
