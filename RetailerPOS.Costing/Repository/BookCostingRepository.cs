using AFP.DATA.DbContexts;
using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.Costing;
using AFP.DTOS.DTOs.DTOs.RnDDtos.PastingOrderDto;
using AFP.Fusion.Costing.Interface;
using AFP.Fusion.User.Interface.RND;
using Microsoft.EntityFrameworkCore;
using static AFP.DTOS.DTOs.Costing.tblOpExMarginsDto;
using static AFP.DTOS.DTOs.Costing.tblProductionCostDto;

namespace AFP.Fusion.Costing.Repository
{
    public class BookCostingRepository : IBookCostingRepository
    {
        private ALFGRPDB _dbContext;
        private readonly IBookRepository _book = default!;
        public BookCostingRepository(ALFGRPDB dbContext, IBookRepository bookRepository)
        {
            _dbContext = dbContext;
            _book = bookRepository;
        }

        public async Task<MessageResponseModel> GetStartCostingBookInfo(string bookCode)
        {
            try
            {
                var bookInfo = await _dbContext.TblBookInfo.FirstOrDefaultAsync(x => x.StrBookCode == bookCode && x.IsActive == true);
                if (bookInfo == null)
                {
                    return new MessageResponseModel { message = "Book not found", success = false };
                }

                var BookDetails = await _book.GetFinalBookInfoByCode(bookCode);
                if (BookDetails == null || !BookDetails.Any())
                {
                    return new MessageResponseModel { message = "Book details not found", success = false };
                }


                if (bookInfo.IsGroupBook == true)
                {
                    // Group book handling
                    var groupBookCosting = await (from bg in _dbContext.TblBookGroupCode
                                                  join po in _dbContext.TblPastingOrder on bg.StrBookCode equals po.StrBookCode
                                                  join pii in _dbContext.TblPastingInnerInfo on po.IntPastingInnerInfoId equals pii.IntPastingInnerInfoId
                                                  join pfi in _dbContext.TblPastingFormaInfo on po.IntPastingFormaInfoId equals pfi.IntPastingFormaInfoId
                                                  join ppi in _dbContext.TblPastingPostaniInfo on po.IntPastingPostaniInfoId equals ppi.IntPastingPostaniInfoId
                                                  where bg.StrBookGroupCode == bookCode && bg.IsActive == true
                                                        && po.IsActive == true && pii.IsActive == true
                                                        && pfi.IsActive == true && ppi.IsActive == true
                                                  group new { pii, pfi, ppi } by bg.StrBookGroupCode into g
                                                  select new tblGetCostingFirstPhaseDto
                                                  {
                                                      BookCode = g.Key,
                                                      InnerInfo = new tblInnerInfoDto
                                                      {
                                                          InnerBlackColor = g.Sum(x => x.pii.NumBlackColor),
                                                          InnerOneColor = g.Sum(x => x.pii.NumOneColor),
                                                          InnerTwoColor = g.Sum(x => x.pii.NumTwoColor),
                                                          InnerThreeColor = g.Sum(x => x.pii.NumThreeColor),
                                                          InnerFourColor = g.Sum(x => x.pii.NumFourColor),
                                                          InnerTotalColor = g.Sum(x => x.pii.NumTotalColor)
                                                      },
                                                      FormaInfo = new tblFormaInfoDto
                                                      {
                                                          FormaBlackColor = g.Sum(x => x.pfi.NumBlackColor),
                                                          FormaOneColor = g.Sum(x => x.pfi.NumOneColor),
                                                          FormaTwoColor = g.Sum(x => x.pfi.NumTwoColor),
                                                          FormaThreeColor = g.Sum(x => x.pfi.NumThreeColor),
                                                          FormaFourColor = g.Sum(x => x.pfi.NumFourColor),
                                                          FormaTotalColor = g.Sum(x => x.pfi.NumTotalColor)
                                                      },
                                                      PostaniInfo = new tblPostaniInfoDto
                                                      {
                                                          PostaniBlackColor = g.Sum(x => x.ppi.NumBlackColor),
                                                          PostaniOneColor = g.Sum(x => x.ppi.NumOneColor),
                                                          PostaniTwoColor = g.Sum(x => x.ppi.NumTwoColor),
                                                          PostaniThreeColor = g.Sum(x => x.ppi.NumThreeColor),
                                                          PostaniFourColor = g.Sum(x => x.ppi.NumFourColor),
                                                          PostaniTotalColor = g.Sum(x => x.ppi.NumTotalColor)
                                                      }
                                                  }).FirstOrDefaultAsync();



                    if (groupBookCosting == null)
                    {
                        return new MessageResponseModel { message = "Group book costing not found", success = false };
                    }

                    return new MessageResponseModel
                    {
                        //message = "Group book costing retrieved successfully",
                        success = true,
                        statuscode = 200,
                        data = new { CostingData = groupBookCosting, BookDetail = BookDetails }

                    };
                }
                else
                {
                    // Single (non-group) book handling
                    var singleBookCosting = await (from po in _dbContext.TblPastingOrder
                                                   join pii in _dbContext.TblPastingInnerInfo on po.IntPastingInnerInfoId equals pii.IntPastingInnerInfoId
                                                   join pfi in _dbContext.TblPastingFormaInfo on po.IntPastingFormaInfoId equals pfi.IntPastingFormaInfoId
                                                   join ppi in _dbContext.TblPastingPostaniInfo on po.IntPastingPostaniInfoId equals ppi.IntPastingPostaniInfoId
                                                   where po.StrBookCode == bookCode && po.IsActive == true
                                                         && pii.IsActive == true && pfi.IsActive == true && ppi.IsActive == true
                                                   select new tblGetCostingFirstPhaseDto
                                                   {
                                                       BookCode = po.StrBookCode,
                                                       InnerInfo = new tblInnerInfoDto
                                                       {
                                                           InnerBlackColor = pii.NumBlackColor,
                                                           InnerOneColor = pii.NumOneColor,
                                                           InnerTwoColor = pii.NumTwoColor,
                                                           InnerThreeColor = pii.NumThreeColor,
                                                           InnerFourColor = pii.NumFourColor,
                                                           InnerTotalColor = pii.NumTotalColor
                                                       },
                                                       FormaInfo = new tblFormaInfoDto
                                                       {
                                                           FormaBlackColor = pfi.NumBlackColor,
                                                           FormaOneColor = pfi.NumOneColor,
                                                           FormaTwoColor = pfi.NumTwoColor,
                                                           FormaThreeColor = pfi.NumThreeColor,
                                                           FormaFourColor = pfi.NumFourColor,
                                                           FormaTotalColor = pfi.NumTotalColor
                                                       },
                                                       PostaniInfo = new tblPostaniInfoDto
                                                       {
                                                           PostaniBlackColor = ppi.NumBlackColor,
                                                           PostaniOneColor = ppi.NumOneColor,
                                                           PostaniTwoColor = ppi.NumTwoColor,
                                                           PostaniThreeColor = ppi.NumThreeColor,
                                                           PostaniFourColor = ppi.NumFourColor,
                                                           PostaniTotalColor = ppi.NumTotalColor
                                                       }
                                                   }).FirstOrDefaultAsync();


                    if (singleBookCosting == null)
                    {
                        return new MessageResponseModel { message = "Single book costing not found", success = false };
                    }

                    return new MessageResponseModel
                    {
                        success = true,
                        statuscode = 200,
                        data = new { CostingData = singleBookCosting, BookDetail = BookDetails }
                    };
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<MessageResponseModel> CreateBookCosting(tblBookCostingDataDto costingData)
        {
            try
            {
                return costingData.CurrentTab.ToLower() switch
                {
                    "basicinfo" => await HandleFirstPhaseCosting(costingData),   // First Phase
                    "bookmeasurements" => await HandleSecondPhaseCosting(costingData),  // Second Phase
                    "preproductioncost" => await HandleThirdPhaseCosting(costingData),   // Third Phase
                    "productioncost" => await HandleFourthPhaseCosting(costingData),  // Fourth Phase
                    "opexmargins" => await HandleFifthPhaseCosting(costingData),   // Fifth Phase
                    _ => new MessageResponseModel { message = "Invalid Tab", success = false }
                };

            }
            catch (Exception)
            {
                throw;
            }
        }
        private async Task<MessageResponseModel> HandleFirstPhaseCosting(tblBookCostingDataDto costingData)
        {
            TblBasicInfo? basicInfo;

            if (costingData.BasicInfo.BasicInfoId == 0) // Insert new record if BasicInfoId is 0
            {
                var bookInfo = await _dbContext.TblBookInfo.FirstOrDefaultAsync(x => x.StrBookCode == costingData.BookCode && x.IsActive == true);
                if (bookInfo == null)
                {
                    return new MessageResponseModel { message = "Book not found", success = false };
                }

                // Update book info that costing has started
                bookInfo.IsStartCosting = true;
                _dbContext.TblBookInfo.Update(bookInfo);



                basicInfo = new TblBasicInfo
                {
                    StrBookcode = costingData.BookCode,
                    IntQuantity = costingData.BasicInfo.BookQuantity,
                    NumFormaBlackColor = costingData.BasicInfo.CostingForma.BlackColor,
                    NumFormaOneColor = costingData.BasicInfo.CostingForma.OneColor,
                    NumFormaTwoColor = costingData.BasicInfo.CostingForma.TwoColor,
                    NumFormaThreeColor = costingData.BasicInfo.CostingForma.ThreeColor,
                    NumFormaFourColor = costingData.BasicInfo.CostingForma.FourColor,
                    NumFormaTotalColor = costingData.BasicInfo.CostingForma.TotalColor,
                    NumInnerBlackColor = costingData.BasicInfo.CostingInner.BlackColor,
                    NumInnerOneColor = costingData.BasicInfo.CostingInner.OneColor,
                    NumInnerTwoColor = costingData.BasicInfo.CostingInner.TwoColor,
                    NumInnerThreeColor = costingData.BasicInfo.CostingInner.ThreeColor,
                    NumInnerFourColor = costingData.BasicInfo.CostingInner.FourColor,
                    NumInnerTotalColor = costingData.BasicInfo.CostingInner.TotalColor,
                    NumPostaniBlackColor = costingData.BasicInfo.CostingPostani.BlackColor,
                    NumPostaniOneColor = costingData.BasicInfo.CostingPostani.OneColor,
                    NumPostaniTwoColor = costingData.BasicInfo.CostingPostani.TwoColor,
                    NumPostaniThreeColor = costingData.BasicInfo.CostingPostani.ThreeColor,
                    NumPostaniFourColor = costingData.BasicInfo.CostingPostani.FourColor,
                    NumPostaniTotalColor = costingData.BasicInfo.CostingPostani.TotalColor,
                    PaperWastage = costingData.BasicInfo.PaperWastage,
                    SalesReturn = costingData.BasicInfo.SalesReturn,
                    TotalForma = costingData.BasicInfo.TotalForma,
                    IntUpdatedBy = costingData.UpdatedBy,
                    IntCreatedBy = costingData.UpdatedBy,
                    DteUpdatedDate = DateTime.Now,
                    DteCreatedDate = DateTime.Now,
                    IsActive = true
                };

                _dbContext.TblBasicInfo.Add(basicInfo);

                await AddCostingPhaseTracking(costingData.BookCode, costingData.CurrentTab, costingData.NextTab, costingData.UpdatedBy);
            }
            else // Update existing record if BasicInfoId is greater than 0
            {
                basicInfo = await _dbContext.TblBasicInfo.FirstOrDefaultAsync(x => x.IntBasicInfoId == costingData.BasicInfo.BasicInfoId);
                if (basicInfo == null)
                {
                    return new MessageResponseModel { message = "Basic Info not found for updating", success = false };
                }

                basicInfo.IntQuantity = costingData.BasicInfo.BookQuantity;
                basicInfo.NumFormaBlackColor = costingData.BasicInfo.CostingForma.BlackColor;
                basicInfo.NumFormaOneColor = costingData.BasicInfo.CostingForma.OneColor;
                basicInfo.NumFormaTwoColor = costingData.BasicInfo.CostingForma.TwoColor;
                basicInfo.NumFormaThreeColor = costingData.BasicInfo.CostingForma.ThreeColor;
                basicInfo.NumFormaFourColor = costingData.BasicInfo.CostingForma.FourColor;
                basicInfo.NumFormaTotalColor = costingData.BasicInfo.CostingForma.TotalColor;
                basicInfo.NumInnerBlackColor = costingData.BasicInfo.CostingInner.BlackColor;
                basicInfo.NumInnerOneColor = costingData.BasicInfo.CostingInner.OneColor;
                basicInfo.NumInnerTwoColor = costingData.BasicInfo.CostingInner.TwoColor;
                basicInfo.NumInnerThreeColor = costingData.BasicInfo.CostingInner.ThreeColor;
                basicInfo.NumInnerFourColor = costingData.BasicInfo.CostingInner.FourColor;
                basicInfo.NumInnerTotalColor = costingData.BasicInfo.CostingInner.TotalColor;
                basicInfo.NumPostaniBlackColor = costingData.BasicInfo.CostingPostani.BlackColor;
                basicInfo.NumPostaniOneColor = costingData.BasicInfo.CostingPostani.OneColor;
                basicInfo.NumPostaniTwoColor = costingData.BasicInfo.CostingPostani.TwoColor;
                basicInfo.NumPostaniThreeColor = costingData.BasicInfo.CostingPostani.ThreeColor;
                basicInfo.NumPostaniFourColor = costingData.BasicInfo.CostingPostani.FourColor;
                basicInfo.NumPostaniTotalColor = costingData.BasicInfo.CostingPostani.TotalColor;
                basicInfo.PaperWastage = costingData.BasicInfo.PaperWastage;
                basicInfo.SalesReturn = costingData.BasicInfo.SalesReturn;
                basicInfo.TotalForma = costingData.BasicInfo.TotalForma;
                basicInfo.IntUpdatedBy = costingData.UpdatedBy;
                basicInfo.DteUpdatedDate = DateTime.Now;

                _dbContext.TblBasicInfo.Update(basicInfo);
            }

            await _dbContext.SaveChangesAsync();

            return new MessageResponseModel
            {
                message = costingData.BasicInfo.BasicInfoId == 0 ? "Book costing first phase created successfully" : "Book costing first phase updated successfully",
                success = true,
                statuscode = 201
            };
        }
        private async Task<MessageResponseModel> HandleSecondPhaseCosting(tblBookCostingDataDto costingData)
        {
            // Retrieve the basic info related to the book
            var bookBasicInfo = await _dbContext.TblBasicInfo
                .FirstOrDefaultAsync(x => x.StrBookcode == costingData.BookCode && x.IsActive == true);

            if (bookBasicInfo == null)
            {
                return new MessageResponseModel { message = "Basic info not found", success = false };
            }

            // Check if the measurement record exists or needs to be created
            var bookMeasurement = await _dbContext.TblBookMeasurements
                .FirstOrDefaultAsync(x => x.StrBookCode == costingData.BookCode && x.IsActive == true);

            if (costingData.BookMeasurement.BookMeasurementsId == 0 || bookMeasurement == null)
            {

                // Create new measurement record
                bookMeasurement = new TblBookMeasurements
                {
                    IntBasicInfoId = bookBasicInfo.IntBasicInfoId,
                    StrBookCode = costingData.BookCode,
                    IntPaperCategoryId = costingData.BookMeasurement.PaperMeasurements.PaperCategoryId,
                    IntPaperTypeId = costingData.BookMeasurement.PaperMeasurements.PaperTypeId,
                    IntPaperSizeId = costingData.BookMeasurement.PaperMeasurements.PaperSizeId,
                    IntPaperGsmid = costingData.BookMeasurement.PaperMeasurements.PaperGSMId,
                    IntPaperSettingsId = costingData.BookMeasurement.PaperMeasurements.SettingsId,
                    IntInnerCategoryId = costingData.BookMeasurement.InnerMeasurements.InnerCategoryId,
                    IntInnerTypeId = costingData.BookMeasurement.InnerMeasurements.InnerTypeId,
                    IntInnerSizeId = costingData.BookMeasurement.InnerMeasurements.InnerSizeId,
                    IntInnerGsmid = costingData.BookMeasurement.InnerMeasurements.InnerGSMId,
                    IntInnerSettingsId = costingData.BookMeasurement.InnerMeasurements.SettingsId,
                    IntPostaniCategoryId = costingData.BookMeasurement.PostaniMeasurements.PostaniCategoryId,
                    IntPostaniTypeId = costingData.BookMeasurement.PostaniMeasurements.PostaniTypeId,
                    IntPostaniSizeId = costingData.BookMeasurement.PostaniMeasurements.PostaniSizeId,
                    IntPostaniGsmid = costingData.BookMeasurement.PostaniMeasurements.PostaniGSMId,
                    IntPostaniSettingsId = costingData.BookMeasurement.PostaniMeasurements.SettingsId,
                    IntCoverCategoryId = costingData.BookMeasurement.CoverMeasurements.CoverCategoryId,
                    IntCoverTypeId = costingData.BookMeasurement.CoverMeasurements.CoverTypeId,
                    IntCoverSizeId = costingData.BookMeasurement.CoverMeasurements.CoverSizeId,
                    IntCoverGsmid = costingData.BookMeasurement.CoverMeasurements.CoverGSMId,
                    IntCoverSettingsId = costingData.BookMeasurement.CoverMeasurements.SettingsId,
                    IntCoverBindingTypeId = costingData.BookMeasurement.CoverMeasurements.BindingTypeId,
                    IntUpdatedBy = costingData.UpdatedBy,
                    IntCreatedBy = costingData.UpdatedBy,
                    DteUpdatedDate = DateTime.Now,
                    DteCreatedDate = DateTime.Now,
                    IsActive = true
                };

                _dbContext.TblBookMeasurements.Add(bookMeasurement);
                await AddCostingPhaseTracking(costingData.BookCode, costingData.CurrentTab, costingData.NextTab, costingData.UpdatedBy);
            }
            else
            {
                // Update existing measurement record
                bookMeasurement.IntPaperCategoryId = costingData.BookMeasurement.PaperMeasurements.PaperCategoryId;
                bookMeasurement.IntPaperTypeId = costingData.BookMeasurement.PaperMeasurements.PaperTypeId;
                bookMeasurement.IntPaperSizeId = costingData.BookMeasurement.PaperMeasurements.PaperSizeId;
                bookMeasurement.IntPaperGsmid = costingData.BookMeasurement.PaperMeasurements.PaperGSMId;
                bookMeasurement.IntPaperSettingsId = costingData.BookMeasurement.PaperMeasurements.SettingsId;
                bookMeasurement.IntInnerCategoryId = costingData.BookMeasurement.InnerMeasurements.InnerCategoryId;
                bookMeasurement.IntInnerTypeId = costingData.BookMeasurement.InnerMeasurements.InnerTypeId;
                bookMeasurement.IntInnerSizeId = costingData.BookMeasurement.InnerMeasurements.InnerSizeId;
                bookMeasurement.IntInnerGsmid = costingData.BookMeasurement.InnerMeasurements.InnerGSMId;
                bookMeasurement.IntInnerSettingsId = costingData.BookMeasurement.InnerMeasurements.SettingsId;
                bookMeasurement.IntPostaniCategoryId = costingData.BookMeasurement.PostaniMeasurements.PostaniCategoryId;
                bookMeasurement.IntPostaniTypeId = costingData.BookMeasurement.PostaniMeasurements.PostaniTypeId;
                bookMeasurement.IntPostaniSizeId = costingData.BookMeasurement.PostaniMeasurements.PostaniSizeId;
                bookMeasurement.IntPostaniGsmid = costingData.BookMeasurement.PostaniMeasurements.PostaniGSMId;
                bookMeasurement.IntPostaniSettingsId = costingData.BookMeasurement.PostaniMeasurements.SettingsId;
                bookMeasurement.IntCoverCategoryId = costingData.BookMeasurement.CoverMeasurements.CoverCategoryId;
                bookMeasurement.IntCoverTypeId = costingData.BookMeasurement.CoverMeasurements.CoverTypeId;
                bookMeasurement.IntCoverSizeId = costingData.BookMeasurement.CoverMeasurements.CoverSizeId;
                bookMeasurement.IntCoverGsmid = costingData.BookMeasurement.CoverMeasurements.CoverGSMId;
                bookMeasurement.IntCoverSettingsId = costingData.BookMeasurement.CoverMeasurements.SettingsId;
                bookMeasurement.IntCoverBindingTypeId = costingData.BookMeasurement.CoverMeasurements.BindingTypeId;
                bookMeasurement.IntUpdatedBy = costingData.UpdatedBy;
                bookMeasurement.DteUpdatedDate = DateTime.Now;

                _dbContext.TblBookMeasurements.Update(bookMeasurement);
            }

            await _dbContext.SaveChangesAsync();

            return new MessageResponseModel { message = "Second phase costing completed", success = true, statuscode = 200 };

        }
        private async Task<MessageResponseModel> HandleThirdPhaseCosting(tblBookCostingDataDto costingData)
        {
            var bookMeasurement = await _dbContext.TblBookMeasurements
                .FirstOrDefaultAsync(x => x.StrBookCode == costingData.BookCode && x.IsActive == true);

            if (bookMeasurement == null)
            {
                return new MessageResponseModel { message = "Book measurement not found", success = false };
            }

            var preProductionCost = await _dbContext.TblPreProductionCost
                .FirstOrDefaultAsync(x => x.StrBookCode == costingData.BookCode && x.IsActive == true);

            if (preProductionCost == null)
            {
                // INSERT new record
                preProductionCost = new TblPreProductionCost
                {
                    StrBookCode = costingData.BookCode,
                    IntBookMeasurementsId = bookMeasurement.IntBookMeasurementsId,
                    IntBasicInfoId = bookMeasurement.IntBasicInfoId,
                    NumWritingQuantity = costingData.PreProductionCost.Writing.Quantity,
                    NumWritingUnitCost = costingData.PreProductionCost.Writing.UnitCost,
                    NumWritingTotal = costingData.PreProductionCost.Writing.Total,
                    NumEditingQuantity = costingData.PreProductionCost.Editing.Quantity,
                    NumEditingUnitCost = costingData.PreProductionCost.Editing.UnitCost,
                    NumEditingTotal = costingData.PreProductionCost.Editing.Total,
                    NumProofReadingQuantity = costingData.PreProductionCost.ProofReading.Quantity,
                    NumProofReadingUnitCost = costingData.PreProductionCost.ProofReading.UnitCost,
                    NumProofReadingTotal = costingData.PreProductionCost.ProofReading.Total,
                    NumComputerPhotocopyQuantity = costingData.PreProductionCost.ComputerPhotocopy.Quantity,
                    NumComputerPhotocopyUnitCost = costingData.PreProductionCost.ComputerPhotocopy.UnitCost,
                    NumComputerPhotocopyTotal = costingData.PreProductionCost.ComputerPhotocopy.Total,
                    NumLetterSettingQuantity = costingData.PreProductionCost.LetterSetting.Quantity,
                    NumLetterSettingUnitCost = costingData.PreProductionCost.LetterSetting.UnitCost,
                    NumLetterSettingTotal = costingData.PreProductionCost.LetterSetting.Total,
                    NumInnerDesignQuantity = costingData.PreProductionCost.InnerDesign.Quantity,
                    NumInnerDesignUnitCost = costingData.PreProductionCost.InnerDesign.UnitCost,
                    NumInnerDesignTotal = costingData.PreProductionCost.InnerDesign.Total,
                    NumPastingQuantity = costingData.PreProductionCost.Pasting.Quantity,
                    NumPastingUnitCost = costingData.PreProductionCost.Pasting.UnitCost,
                    NumPastingTotal = costingData.PreProductionCost.Pasting.Total,
                    NumDesigningCoverQuantity = costingData.PreProductionCost.DesigningCover.Quantity,
                    NumDesigningCoverUnitCost = costingData.PreProductionCost.DesigningCover.UnitCost,
                    NumDesigningCoverTotal = costingData.PreProductionCost.DesigningCover.Total,
                    NumRnDoverheadQuantity = costingData.PreProductionCost.RnDOverhead.Quantity,
                    NumRnDoverheadUnitCost = costingData.PreProductionCost.RnDOverhead.UnitCost,
                    NumRnDoverheadTotal = costingData.PreProductionCost.RnDOverhead.Total,
                    NumPreProductionTotalCost = (decimal)costingData.PreProductionCost.PreProductionTotalCost,
                    IntUpdatedBy = costingData.UpdatedBy,
                    IntCreatedBy = costingData.UpdatedBy,
                    DteUpdatedDate = DateTime.Now,
                    DteCreatedDate = DateTime.Now,
                    IsActive = true
                };

                _dbContext.TblPreProductionCost.Add(preProductionCost);
                // Insert a tracking entry
                await AddCostingPhaseTracking(costingData.BookCode, costingData.CurrentTab, costingData.NextTab, costingData.UpdatedBy);
            }
            else
            {
                // UPDATE existing record
                preProductionCost.NumWritingQuantity = costingData.PreProductionCost.Writing.Quantity;
                preProductionCost.NumWritingUnitCost = costingData.PreProductionCost.Writing.UnitCost;
                preProductionCost.NumWritingTotal = costingData.PreProductionCost.Writing.Total;
                preProductionCost.NumEditingQuantity = costingData.PreProductionCost.Editing.Quantity;
                preProductionCost.NumEditingUnitCost = costingData.PreProductionCost.Editing.UnitCost;
                preProductionCost.NumEditingTotal = costingData.PreProductionCost.Editing.Total;
                preProductionCost.NumProofReadingQuantity = costingData.PreProductionCost.ProofReading.Quantity;
                preProductionCost.NumProofReadingUnitCost = costingData.PreProductionCost.ProofReading.UnitCost;
                preProductionCost.NumProofReadingTotal = costingData.PreProductionCost.ProofReading.Total;
                preProductionCost.NumComputerPhotocopyQuantity = costingData.PreProductionCost.ComputerPhotocopy.Quantity;
                preProductionCost.NumComputerPhotocopyUnitCost = costingData.PreProductionCost.ComputerPhotocopy.UnitCost;
                preProductionCost.NumComputerPhotocopyTotal = costingData.PreProductionCost.ComputerPhotocopy.Total;
                preProductionCost.NumLetterSettingQuantity = costingData.PreProductionCost.LetterSetting.Quantity;
                preProductionCost.NumLetterSettingUnitCost = costingData.PreProductionCost.LetterSetting.UnitCost;
                preProductionCost.NumLetterSettingTotal = costingData.PreProductionCost.LetterSetting.Total;
                preProductionCost.NumInnerDesignQuantity = costingData.PreProductionCost.InnerDesign.Quantity;
                preProductionCost.NumInnerDesignUnitCost = costingData.PreProductionCost.InnerDesign.UnitCost;
                preProductionCost.NumInnerDesignTotal = costingData.PreProductionCost.InnerDesign.Total;
                preProductionCost.NumPastingQuantity = costingData.PreProductionCost.Pasting.Quantity;
                preProductionCost.NumPastingUnitCost = costingData.PreProductionCost.Pasting.UnitCost;
                preProductionCost.NumPastingTotal = costingData.PreProductionCost.Pasting.Total;
                preProductionCost.NumDesigningCoverQuantity = costingData.PreProductionCost.DesigningCover.Quantity;
                preProductionCost.NumDesigningCoverUnitCost = costingData.PreProductionCost.DesigningCover.UnitCost;
                preProductionCost.NumDesigningCoverTotal = costingData.PreProductionCost.DesigningCover.Total;
                preProductionCost.NumRnDoverheadQuantity = costingData.PreProductionCost.RnDOverhead.Quantity;
                preProductionCost.NumRnDoverheadUnitCost = costingData.PreProductionCost.RnDOverhead.UnitCost;
                preProductionCost.NumRnDoverheadTotal = costingData.PreProductionCost.RnDOverhead.Total;
                preProductionCost.NumPreProductionTotalCost = (decimal)costingData.PreProductionCost.PreProductionTotalCost;
                preProductionCost.IntUpdatedBy = costingData.UpdatedBy;
                preProductionCost.DteUpdatedDate = DateTime.UtcNow;
            }

            await _dbContext.SaveChangesAsync();



            return new MessageResponseModel { message = "Third phase costing completed", success = true, statuscode = 200 };
        }
        private async Task<MessageResponseModel> HandleFourthPhaseCosting(tblBookCostingDataDto costingData)
        {
            using var transaction = await _dbContext.Database.BeginTransactionAsync();
            try
            {
                // Step 1: Check if Production Cost exists
                var existingProductionCost = await _dbContext.TblProductionCost
                    .FirstOrDefaultAsync(x => x.StrBookCode == costingData.BookCode && x.IsActive == true);

                long productionCostId;

                if (existingProductionCost == null)
                {
                    var preProductionCost = await _dbContext.TblPreProductionCost.FirstOrDefaultAsync(x => x.StrBookCode == costingData.BookCode && x.IsActive == true);

                    // Insert new Production Cost record
                    var newProductionCost = new TblProductionCost
                    {
                        IntPreProductionCostId = preProductionCost.IntPreProductionCostId,
                        IntBookMeasurementsId = preProductionCost.IntBookMeasurementsId,
                        IntBasicInfoId = preProductionCost.IntBasicInfoId,
                        StrBookCode = costingData.BookCode,
                        NumTotalProductionCost = (decimal)costingData.ProductionCost.TotalProductionCost,
                        IntCreatedBy = costingData.UpdatedBy,
                        DteCreatedDate = DateTime.UtcNow,
                        IsActive = true
                    };

                    await _dbContext.TblProductionCost.AddAsync(newProductionCost);
                    await _dbContext.SaveChangesAsync();

                    productionCostId = newProductionCost.IntProductionCostId;

                    // Insert a tracking entry
                    await AddCostingPhaseTracking(costingData.BookCode, costingData.CurrentTab, costingData.NextTab, costingData.UpdatedBy);
                }
                else
                {
                    // Update existing Production Cost
                    existingProductionCost.NumTotalProductionCost = (decimal)costingData.ProductionCost.TotalProductionCost;
                    existingProductionCost.IntUpdatedBy = costingData.UpdatedBy;
                    existingProductionCost.DteUpdatedDate = DateTime.UtcNow;

                    _dbContext.TblProductionCost.Update(existingProductionCost);
                    await _dbContext.SaveChangesAsync();

                    productionCostId = existingProductionCost.IntProductionCostId;
                }

                // Step 2: Delete existing cost details to avoid duplicates
                var existingDetails = _dbContext.TblProductionCostDetails
                    .Where(x => x.IntProductionCostId == productionCostId);
                _dbContext.TblProductionCostDetails.RemoveRange(existingDetails);
                await _dbContext.SaveChangesAsync();

                // Step 3: Insert new Production Cost Details
                var productionCostDetails = new List<TblProductionCostDetails>();

                void AddCostDetails(string costType, tblProductionCostDto.ProductionCostItem item)
                {
                    if (item != null)
                    {
                        productionCostDetails.Add(new TblProductionCostDetails
                        {
                            IntProductionCostId = productionCostId,
                            StrCostType = costType,
                            NumFactor = item.Factor,
                            NumQuantity = item.Quantity,
                            NumUnitCost = item.UnitCost,
                            NumTotal = item.Total,
                            IntCreatedBy = costingData.UpdatedBy,
                            DteCreatedDate = DateTime.UtcNow,
                            IsActive = true
                        });
                    }
                }

                // Add plate costs
                AddCostDetails("PlateForFormaBlack", costingData.ProductionCost.Plates.PlateForFormaBlack);
                AddCostDetails("PlateProcessingBlack", costingData.ProductionCost.Plates.PlateProcessingBlack);
                AddCostDetails("PlateForForma4Color", costingData.ProductionCost.Plates.PlateForForma4Color);
                AddCostDetails("PlateProcessing4Color", costingData.ProductionCost.Plates.PlateProcessing4Color);
                AddCostDetails("CoverPlate", costingData.ProductionCost.Plates.CoverPlate);
                AddCostDetails("CoverPlateProcessing", costingData.ProductionCost.Plates.CoverPlateProcessing);
                AddCostDetails("InnerPlate4Color", costingData.ProductionCost.Plates.InnerPlate4Color);
                AddCostDetails("InnerPlateProcessing4Color", costingData.ProductionCost.Plates.InnerPlateProcessing4Color);
                AddCostDetails("InnerPlate1Color", costingData.ProductionCost.Plates.InnerPlate1Color);
                AddCostDetails("InnerPlateProcessing1Color", costingData.ProductionCost.Plates.InnerPlateProcessing1Color);

                // Add paper costs
                AddCostDetails("PaperForFormaMainContent", costingData.ProductionCost.Papers.PaperForFormaMainContent);
                AddCostDetails("PaperForFormaCarrying", costingData.ProductionCost.Papers.PaperForFormaCarrying);
                AddCostDetails("CoverPaper", costingData.ProductionCost.Papers.CoverPaper);
                AddCostDetails("CoverPaperCarrying", costingData.ProductionCost.Papers.CoverPaperCarrying);
                AddCostDetails("InnerPaper", costingData.ProductionCost.Papers.InnerPaper);
                AddCostDetails("InnerPaperCarrying", costingData.ProductionCost.Papers.InnerPaperCarrying);
                AddCostDetails("PostaniPaper", costingData.ProductionCost.Papers.PostaniPaper);
                AddCostDetails("PostaniPaperCarrying", costingData.ProductionCost.Papers.PostaniPaperCarrying);
                AddCostDetails("MainForma4ColorPaper", costingData.ProductionCost.Papers.MainForma4ColorPaper);
                AddCostDetails("MainForma4ColorPaperCarrying", costingData.ProductionCost.Papers.MainForma4ColorPaperCarrying);

                // Add printing costs
                AddCostDetails("PrintingOfFormaBlack", costingData.ProductionCost.Printing.PrintingOfFormaBlack);
                AddCostDetails("PrintingOfForma4Color", costingData.ProductionCost.Printing.PrintingOfForma4Color);
                AddCostDetails("PrintingOfInner1Color", costingData.ProductionCost.Printing.PrintingOfInner1Color);
                AddCostDetails("PrintingOfInner4Color", costingData.ProductionCost.Printing.PrintingOfInner4Color);
                AddCostDetails("PrintingOfCover4Color", costingData.ProductionCost.Printing.PrintingOfCover4Color);

                // Add post-printing costs
                AddCostDetails("LaminationOfCover", costingData.ProductionCost.PostPrinting.LaminationOfCover);
                AddCostDetails("NumberingOfCover", costingData.ProductionCost.PostPrinting.NumberingOfCover);
                AddCostDetails("CreasingOfCover", costingData.ProductionCost.PostPrinting.CreasingOfCover);
                AddCostDetails("CoverCarrying", costingData.ProductionCost.PostPrinting.CoverCarrying);
                AddCostDetails("Binding", costingData.ProductionCost.PostPrinting.Binding);
                AddCostDetails("FinishedBooksCarrying", costingData.ProductionCost.PostPrinting.FinishedBooksCarrying);
                AddCostDetails("ProductionOverhead", costingData.ProductionCost.PostPrinting.ProductionOverhead);

                // Save all cost details
                await _dbContext.TblProductionCostDetails.AddRangeAsync(productionCostDetails);
                await _dbContext.SaveChangesAsync();

                // Commit transaction
                await transaction.CommitAsync();

                return new MessageResponseModel
                {
                    message = "Production cost saved successfully",
                    success = true,
                    statuscode = 200
                };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new MessageResponseModel
                {
                    message = $"Error: {ex.Message}",
                    success = false,
                    statuscode = 500
                };
            }
        }
        private async Task<MessageResponseModel> HandleFifthPhaseCosting(tblBookCostingDataDto costingData)
        {
            if (costingData == null || string.IsNullOrEmpty(costingData.BookCode))
            {
                return new MessageResponseModel { message = "Invalid input data", success = false, statuscode = 400 };
            }

            // Check if the record exists for the given book code
            var existingOpExMargin = await _dbContext.TblOpExMargin
                .FirstOrDefaultAsync(x => x.StrBookCode == costingData.BookCode && x.IsActive == true);

            if (existingOpExMargin != null)
            {
                // Update existing record
                existingOpExMargin.NumTotalCost = costingData.OpExMargins.TotalCost;
                existingOpExMargin.NumQuantityAfterProductionLoss = costingData.OpExMargins.QuantityAfterProductionLoss;
                existingOpExMargin.NumProductionCostPerUnit = costingData.OpExMargins.ProductionCostPerUnit;
                existingOpExMargin.NumFinalSellingPrice = costingData.OpExMargins.FinalSellingPrice;
                existingOpExMargin.NumOpExAdExpFactor = costingData.OpExMargins.OperationalExpenses.OpExAdExp.Factor;
                existingOpExMargin.NumOpExAdExpTotal = costingData.OpExMargins.OperationalExpenses.OpExAdExp.Total;
                existingOpExMargin.NumMarketingDepartmentOverheadFactor = costingData.OpExMargins.OperationalExpenses.MarketingDepartmentOverhead.Factor;
                existingOpExMargin.NumMarketingDepartmentOverheadTotal = costingData.OpExMargins.OperationalExpenses.MarketingDepartmentOverhead.Total;
                existingOpExMargin.NumSalesCommissionFactor = costingData.OpExMargins.OperationalExpenses.SalesCommission.Factor;
                existingOpExMargin.NumSalesCommissionTotal = costingData.OpExMargins.OperationalExpenses.SalesCommission.Total;
                existingOpExMargin.NumIdevelopmentProgramCostFactor = costingData.OpExMargins.OperationalExpenses.IDevelopmentProgramCost.Factor;
                existingOpExMargin.NumIdevelopmentProgramCostTotal = costingData.OpExMargins.OperationalExpenses.IDevelopmentProgramCost.Total;
                existingOpExMargin.NumCashBackCommissionFactor = costingData.OpExMargins.OperationalExpenses.CashBackCommission.Factor;
                existingOpExMargin.NumCashBackCommissionTotal = costingData.OpExMargins.OperationalExpenses.CashBackCommission.Total;
                existingOpExMargin.NumProfitMarginFactor = costingData.OpExMargins.OperationalExpenses.ProfitMargin.Factor;
                existingOpExMargin.NumProfitMarginTotal = costingData.OpExMargins.OperationalExpenses.ProfitMargin.Total;
                existingOpExMargin.NumReturnAdjustmentCostFactor = costingData.OpExMargins.OperationalExpenses.ReturnAdjustmentCost.Factor;
                existingOpExMargin.NumReturnAdjustmentCostTotal = costingData.OpExMargins.OperationalExpenses.ReturnAdjustmentCost.Total;
                existingOpExMargin.NumPriceWithoutConsideringReturn = costingData.OpExMargins.OperationalExpenses.PriceWithoutConsideringReturn;
                existingOpExMargin.NumOpExSubTotal = costingData.OpExMargins.OperationalExpenses.OpExSubTotal;
                existingOpExMargin.DteUpdatedDate = DateTime.Now;
                existingOpExMargin.IntUpdatedBy = costingData.UpdatedBy;

                _dbContext.TblOpExMargin.Update(existingOpExMargin);
            }
            else
            {
                var existingProductionCost = await _dbContext.TblProductionCost.FirstOrDefaultAsync(x => x.StrBookCode == costingData.BookCode && x.IsActive == true);

                if (existingProductionCost == null)
                {
                    return new MessageResponseModel { message = "Production cost not found", success = false };
                }
                // Insert new record
                var newOpExMargin = new TblOpExMargin
                {
                    IntProductionCostId = existingProductionCost.IntProductionCostId,
                    IntPreProductionCostId = existingProductionCost.IntPreProductionCostId,
                    IntBookMeasurementsId = existingProductionCost.IntBookMeasurementsId,
                    IntBasicInfoId = existingProductionCost.IntBasicInfoId,
                    StrBookCode = costingData.BookCode,
                    NumTotalCost = costingData.OpExMargins.TotalCost,
                    NumQuantityAfterProductionLoss = costingData.OpExMargins.QuantityAfterProductionLoss,
                    NumProductionCostPerUnit = costingData.OpExMargins.ProductionCostPerUnit,
                    NumFinalSellingPrice = costingData.OpExMargins.FinalSellingPrice,
                    NumOpExAdExpFactor = costingData.OpExMargins.OperationalExpenses.OpExAdExp.Factor,
                    NumOpExAdExpTotal = costingData.OpExMargins.OperationalExpenses.OpExAdExp.Total,
                    NumMarketingDepartmentOverheadFactor = costingData.OpExMargins.OperationalExpenses.MarketingDepartmentOverhead.Factor,
                    NumMarketingDepartmentOverheadTotal = costingData.OpExMargins.OperationalExpenses.MarketingDepartmentOverhead.Total,
                    NumSalesCommissionFactor = costingData.OpExMargins.OperationalExpenses.SalesCommission.Factor,
                    NumSalesCommissionTotal = costingData.OpExMargins.OperationalExpenses.SalesCommission.Total,
                    NumIdevelopmentProgramCostFactor = costingData.OpExMargins.OperationalExpenses.IDevelopmentProgramCost.Factor,
                    NumIdevelopmentProgramCostTotal = costingData.OpExMargins.OperationalExpenses.IDevelopmentProgramCost.Total,
                    NumCashBackCommissionFactor = costingData.OpExMargins.OperationalExpenses.CashBackCommission.Factor,
                    NumCashBackCommissionTotal = costingData.OpExMargins.OperationalExpenses.CashBackCommission.Total,
                    NumProfitMarginFactor = costingData.OpExMargins.OperationalExpenses.ProfitMargin.Factor,
                    NumProfitMarginTotal = costingData.OpExMargins.OperationalExpenses.ProfitMargin.Total,
                    NumReturnAdjustmentCostFactor = costingData.OpExMargins.OperationalExpenses.ReturnAdjustmentCost.Factor,
                    NumReturnAdjustmentCostTotal = costingData.OpExMargins.OperationalExpenses.ReturnAdjustmentCost.Total,
                    NumPriceWithoutConsideringReturn = costingData.OpExMargins.OperationalExpenses.PriceWithoutConsideringReturn,
                    NumOpExSubTotal = costingData.OpExMargins.OperationalExpenses.OpExSubTotal,
                    IntUpdatedBy = costingData.UpdatedBy,
                    IntCreatedBy = costingData.UpdatedBy,
                    DteUpdatedDate = DateTime.Now,
                    DteCreatedDate = DateTime.Now,
                    IsActive = true
                };

                await _dbContext.TblOpExMargin.AddAsync(newOpExMargin);
            }

            await _dbContext.SaveChangesAsync();

            return new MessageResponseModel
            {
                message = existingOpExMargin != null ? "Operational expense margin updated successfully" : "Operational expense margin added successfully",
                success = true,
                statuscode = 200
            };
        }
        private async Task AddCostingPhaseTracking(string bookCode, string currentTab, string nextTab, long userId)
        {
            var bookTrack = new TblCostingPhaseTracking
            {
                StrBookCode = bookCode,
                StrCurrentTab = currentTab,
                StrNextTab = nextTab,
                IntUpdatedBy = userId,
                IntCreatedBy = userId,
                DteUpdatedDate = DateTime.Now,
                DteCreatedDate = DateTime.Now,
                IsActive = true
            };

            await _dbContext.TblCostingPhaseTracking.AddAsync(bookTrack);
        }

        public async Task<MessageResponseModel> GetBookCosting(string bookCode, string currentTab)
        {
            try
            {
                object responseData = currentTab.ToLower() switch
                {
                    "basicinfo" => await GetBasicInfo(bookCode, currentTab),
                    "bookmeasurements" => await GetBookMeasurements(bookCode),
                    "preproductioncost" => await GetPreProductionCost(bookCode),
                    "productioncost" => await GetProductionCost(bookCode),
                    "opexmargins" => await GetOpExMargins(bookCode),
                    _ => null
                };

                // If responseData is null, return an error response immediately
                //if (responseData == null)
                //{
                //    return new MessageResponseModel
                //    {
                //        message = "Invalid or No Data Found",
                //        success = false,
                //        statuscode = 404
                //    };
                //}

                // Fetch book details only if responseData is valid
                var BookDetails = await _book.GetFinalBookInfoByCode(bookCode);

                if (BookDetails == null || !BookDetails.Any())
                {
                    return new MessageResponseModel
                    {
                        message = "Book details not found",
                        success = false,
                        statuscode = 404
                    };
                }

                return new MessageResponseModel
                {
                    message = "Book costing details retrieved successfully",
                    success = true,
                    statuscode = 200,
                    data = new { Result = responseData, BookDetail = BookDetails }
                };
            }
            catch (Exception ex)
            {
                return new MessageResponseModel { message = $"Error: {ex.Message}", success = false, statuscode = 500 };
            }
        }

        private async Task<object> GetBasicInfo(string bookCode, string currentTab)
        {
            var basicInfo = await _dbContext.TblBasicInfo
                .Where(x => x.StrBookcode == bookCode && x.IsActive == true)
                .FirstOrDefaultAsync();

            if (basicInfo != null)
            {
                return new tblCostingBasicInfoDto
                {
                    BasicInfoId = basicInfo.IntBasicInfoId,
                    BasicInfoTab = currentTab,
                    BookQuantity = basicInfo.IntQuantity,
                    PaperWastage = (long)basicInfo.PaperWastage,
                    SalesReturn = (long)basicInfo.SalesReturn,
                    TotalForma = (decimal)basicInfo.TotalForma,
                    CostingForma = new tblCostingFormaDto
                    {
                        BlackColor = basicInfo.NumFormaBlackColor ?? 0,
                        OneColor = basicInfo.NumFormaOneColor ?? 0,
                        TwoColor = basicInfo.NumFormaTwoColor ?? 0,
                        ThreeColor = basicInfo.NumFormaThreeColor ?? 0,
                        FourColor = basicInfo.NumFormaFourColor ?? 0,
                        TotalColor = basicInfo.NumFormaTotalColor ?? 0
                    },
                    CostingInner = new tblCostingInnerDto
                    {
                        BlackColor = basicInfo.NumInnerBlackColor ?? 0,
                        OneColor = basicInfo.NumInnerOneColor ?? 0,
                        TwoColor = basicInfo.NumInnerTwoColor ?? 0,
                        ThreeColor = basicInfo.NumInnerThreeColor ?? 0,
                        FourColor = basicInfo.NumInnerFourColor ?? 0,
                        TotalColor = basicInfo.NumInnerTotalColor ?? 0
                    },
                    CostingPostani = new tblCostingPostaniDto
                    {
                        BlackColor = basicInfo.NumPostaniBlackColor ?? 0,
                        OneColor = basicInfo.NumPostaniOneColor ?? 0,
                        TwoColor = basicInfo.NumPostaniTwoColor ?? 0,
                        ThreeColor = basicInfo.NumPostaniThreeColor ?? 0,
                        FourColor = basicInfo.NumPostaniFourColor ?? 0,
                        TotalColor = basicInfo.NumPostaniTotalColor ?? 0
                    }
                };
            }
            else
            {
                var bookInfo = await _dbContext.TblBookInfo.FirstOrDefaultAsync(x => x.StrBookCode == bookCode && x.IsActive == true);
                if (bookInfo == null)
                {
                    return new MessageResponseModel { message = "Book not found", success = false };
                }

                if (bookInfo.IsGroupBook == true)
                {
                    // Group book handling
                    var groupBookCosting = await (from bg in _dbContext.TblBookGroupCode
                                                  join po in _dbContext.TblPastingOrder on bg.StrBookCode equals po.StrBookCode
                                                  join pii in _dbContext.TblPastingInnerInfo on po.IntPastingInnerInfoId equals pii.IntPastingInnerInfoId
                                                  join pfi in _dbContext.TblPastingFormaInfo on po.IntPastingFormaInfoId equals pfi.IntPastingFormaInfoId
                                                  join ppi in _dbContext.TblPastingPostaniInfo on po.IntPastingPostaniInfoId equals ppi.IntPastingPostaniInfoId
                                                  where bg.StrBookGroupCode == bookCode && bg.IsActive == true
                                                        && po.IsActive == true && pii.IsActive == true
                                                        && pfi.IsActive == true && ppi.IsActive == true
                                                  group new { pii, pfi, ppi } by bg.StrBookGroupCode into g
                                                  select new tblCostingBasicInfoDto
                                                  {

                                                      CostingInner = new tblCostingInnerDto
                                                      {
                                                          BlackColor = g.Sum(x => x.pii.NumBlackColor),
                                                          OneColor = g.Sum(x => x.pii.NumOneColor),
                                                          TwoColor = g.Sum(x => x.pii.NumTwoColor),
                                                          ThreeColor = g.Sum(x => x.pii.NumThreeColor),
                                                          FourColor = g.Sum(x => x.pii.NumFourColor),
                                                          TotalColor = g.Sum(x => x.pii.NumTotalColor)
                                                      },
                                                      CostingForma = new tblCostingFormaDto
                                                      {
                                                          BlackColor = g.Sum(x => x.pfi.NumBlackColor),
                                                          OneColor = g.Sum(x => x.pfi.NumOneColor),
                                                          TwoColor = g.Sum(x => x.pfi.NumTwoColor),
                                                          ThreeColor = g.Sum(x => x.pfi.NumThreeColor),
                                                          FourColor = g.Sum(x => x.pfi.NumFourColor),
                                                          TotalColor = g.Sum(x => x.pfi.NumTotalColor)
                                                      },
                                                      CostingPostani = new tblCostingPostaniDto
                                                      {
                                                          BlackColor = g.Sum(x => x.ppi.NumBlackColor),
                                                          OneColor = g.Sum(x => x.ppi.NumOneColor),
                                                          TwoColor = g.Sum(x => x.ppi.NumTwoColor),
                                                          ThreeColor = g.Sum(x => x.ppi.NumThreeColor),
                                                          FourColor = g.Sum(x => x.ppi.NumFourColor),
                                                          TotalColor = g.Sum(x => x.ppi.NumTotalColor)
                                                      }
                                                  }).FirstOrDefaultAsync();



                    if (groupBookCosting == null)
                    {
                        return new MessageResponseModel { message = "Group book costing not found", success = false };
                    }
                    return groupBookCosting;
                }
                else
                {
                    // Single (non-group) book handling
                    var singleBookCosting = await (from po in _dbContext.TblPastingOrder
                                                   join pii in _dbContext.TblPastingInnerInfo on po.IntPastingInnerInfoId equals pii.IntPastingInnerInfoId
                                                   join pfi in _dbContext.TblPastingFormaInfo on po.IntPastingFormaInfoId equals pfi.IntPastingFormaInfoId
                                                   join ppi in _dbContext.TblPastingPostaniInfo on po.IntPastingPostaniInfoId equals ppi.IntPastingPostaniInfoId
                                                   where po.StrBookCode == bookCode && po.IsActive == true
                                                         && pii.IsActive == true && pfi.IsActive == true && ppi.IsActive == true
                                                   select new tblCostingBasicInfoDto
                                                   {
                                                       
                                                       CostingInner = new tblCostingInnerDto
                                                       {
                                                           BlackColor = pii.NumBlackColor,
                                                           OneColor = pii.NumOneColor,
                                                           TwoColor = pii.NumTwoColor,
                                                           ThreeColor = pii.NumThreeColor,
                                                           FourColor = pii.NumFourColor,
                                                           TotalColor = pii.NumTotalColor
                                                       },
                                                       CostingForma = new tblCostingFormaDto
                                                       {
                                                           BlackColor = pfi.NumBlackColor,
                                                           OneColor = pfi.NumOneColor,
                                                           TwoColor = pfi.NumTwoColor,
                                                           ThreeColor = pfi.NumThreeColor,
                                                           FourColor = pfi.NumFourColor,
                                                           TotalColor = pfi.NumTotalColor
                                                       },
                                                       CostingPostani = new tblCostingPostaniDto
                                                       {
                                                           BlackColor = ppi.NumBlackColor,
                                                           OneColor = ppi.NumOneColor,
                                                           TwoColor = ppi.NumTwoColor,
                                                           ThreeColor = ppi.NumThreeColor,
                                                           FourColor = ppi.NumFourColor,
                                                           TotalColor = ppi.NumTotalColor
                                                       }
                                                   }).FirstOrDefaultAsync();


                    if (singleBookCosting == null)
                    {
                        return new MessageResponseModel { message = "Single book costing not found", success = false };
                    }

                    return singleBookCosting;
                }

            }
        }
        private async Task<object> GetBookMeasurements(string bookCode)
        {
            var bookMeasurements = await _dbContext.TblBookMeasurements
                .Where(x => x.StrBookCode == bookCode && x.IsActive == true)
                .FirstOrDefaultAsync();

            if (bookMeasurements != null)
            {
                return new tblBookMeasurementDto
                {
                    BookMeasurementsId = bookMeasurements.IntBookMeasurementsId,
                    PaperMeasurements = new tblBookMeasurementDto.tblPaperMeasurementsDto
                    {
                        PaperCategoryId = bookMeasurements.IntPaperCategoryId,
                        PaperTypeId = bookMeasurements.IntPaperTypeId,
                        PaperSizeId = bookMeasurements.IntPaperSizeId,
                        PaperGSMId = bookMeasurements.IntPaperGsmid,
                        SettingsId = bookMeasurements.IntPaperSettingsId
                    },
                    InnerMeasurements = new tblBookMeasurementDto.tblInnerMeasurementsDto
                    {
                        InnerCategoryId = bookMeasurements.IntInnerCategoryId,
                        InnerTypeId = bookMeasurements.IntInnerTypeId,
                        InnerSizeId = bookMeasurements.IntInnerSizeId,
                        InnerGSMId = bookMeasurements.IntInnerGsmid,
                        SettingsId = bookMeasurements.IntInnerSettingsId
                    },
                    PostaniMeasurements = new tblBookMeasurementDto.tblPostaniMeasurementsDto
                    {
                        PostaniCategoryId = bookMeasurements.IntPostaniCategoryId,
                        PostaniTypeId = bookMeasurements.IntPostaniTypeId,
                        PostaniSizeId = bookMeasurements.IntPostaniSizeId,
                        PostaniGSMId = bookMeasurements.IntPostaniGsmid,
                        SettingsId = bookMeasurements.IntPostaniSettingsId
                    },
                    CoverMeasurements = new tblBookMeasurementDto.tblCoverMeasurementsDto
                    {
                        CoverCategoryId = bookMeasurements.IntCoverCategoryId,
                        CoverTypeId = bookMeasurements.IntCoverTypeId,
                        CoverSizeId = bookMeasurements.IntCoverSizeId,
                        CoverGSMId = bookMeasurements.IntCoverGsmid,
                        SettingsId = bookMeasurements.IntCoverSettingsId,
                        BindingTypeId = bookMeasurements.IntCoverBindingTypeId
                    }
                };
            }
            else
            {
                return new tblBookMeasurementDto();

            }
                
        }
        private async Task<object> GetPreProductionCost(string bookCode)
        {
            var preProductionCost = await _dbContext.TblPreProductionCost
                .Where(x => x.StrBookCode == bookCode && x.IsActive == true)
                .FirstOrDefaultAsync();

            // Fetch Basic Info for runtime calculation
            var basicInfo = await _dbContext.TblBasicInfo
                .Where(x => x.StrBookcode == bookCode && x.IsActive == true)
                .Select(x => new { x.IntQuantity, x.TotalForma })
                .FirstOrDefaultAsync();

            decimal rndOverheadQuantity = (decimal)((basicInfo != null) ? (basicInfo.IntQuantity * basicInfo.TotalForma) : 0);

            decimal rndOverheadTotal = 0m;

            if (preProductionCost == null)
            {
                rndOverheadTotal = rndOverheadQuantity * 1;
            }
            else
            {
                rndOverheadTotal = rndOverheadQuantity * preProductionCost.NumRnDoverheadUnitCost;
            }

            if (preProductionCost != null)
            {
                // Create DTO instances
                var writing = new tblPreProductionCostDto.PreProductionCostItem
                {
                    Quantity = preProductionCost.NumWritingQuantity,
                    UnitCost = preProductionCost.NumWritingUnitCost,
                    Total = preProductionCost.NumWritingTotal
                };

                var editing = new tblPreProductionCostDto.PreProductionCostItem
                {
                    Quantity = preProductionCost.NumEditingQuantity,
                    UnitCost = preProductionCost.NumEditingUnitCost,
                    Total = preProductionCost.NumEditingTotal
                };

                var proofReading = new tblPreProductionCostDto.PreProductionCostItem
                {
                    Quantity = preProductionCost.NumProofReadingQuantity,
                    UnitCost = preProductionCost.NumProofReadingUnitCost,
                    Total = preProductionCost.NumProofReadingTotal
                };

                var computerPhotocopy = new tblPreProductionCostDto.PreProductionCostItem
                {
                    Quantity = preProductionCost.NumComputerPhotocopyQuantity,
                    UnitCost = preProductionCost.NumComputerPhotocopyUnitCost,
                    Total = preProductionCost.NumComputerPhotocopyTotal
                };

                var letterSetting = new tblPreProductionCostDto.PreProductionCostItem
                {
                    Quantity = preProductionCost.NumLetterSettingQuantity,
                    UnitCost = preProductionCost.NumLetterSettingUnitCost,
                    Total = preProductionCost.NumLetterSettingTotal
                };

                var innerDesign = new tblPreProductionCostDto.PreProductionCostItem
                {
                    Quantity = preProductionCost.NumInnerDesignQuantity,
                    UnitCost = preProductionCost.NumInnerDesignUnitCost,
                    Total = preProductionCost.NumInnerDesignTotal
                };

                var pasting = new tblPreProductionCostDto.PreProductionCostItem
                {
                    Quantity = preProductionCost.NumPastingQuantity,
                    UnitCost = preProductionCost.NumPastingUnitCost,
                    Total = preProductionCost.NumPastingTotal
                };

                var designingCover = new tblPreProductionCostDto.PreProductionCostItem
                {
                    Quantity = preProductionCost.NumDesigningCoverQuantity,
                    UnitCost = preProductionCost.NumDesigningCoverUnitCost,
                    Total = preProductionCost.NumDesigningCoverTotal
                };

                var rndOverhead = new tblPreProductionCostDto.PreProductionCostItem
                {
                    Quantity = rndOverheadQuantity,  // Runtime calculation
                    UnitCost = preProductionCost.NumRnDoverheadUnitCost,
                    Total = rndOverheadTotal
                };

                // Calculate PreProductionTotalCost dynamically (sum of all total values)
                decimal preProductionTotalCost = (decimal)(writing.Total + editing.Total + proofReading.Total +
                                                 computerPhotocopy.Total + letterSetting.Total +
                                                 innerDesign.Total + pasting.Total + designingCover.Total +
                                                 rndOverhead.Total);

                return new tblPreProductionCostDto
                {
                    PreProductionCostId = preProductionCost.IntPreProductionCostId,
                    Writing = writing,
                    Editing = editing,
                    ProofReading = proofReading,
                    ComputerPhotocopy = computerPhotocopy,
                    LetterSetting = letterSetting,
                    InnerDesign = innerDesign,
                    Pasting = pasting,
                    DesigningCover = designingCover,
                    RnDOverhead = rndOverhead,
                    PreProductionTotalCost = preProductionTotalCost
                };
            }
            else
            {
                var rndOverhead = new tblPreProductionCostDto.PreProductionCostItem
                {
                    Quantity = rndOverheadQuantity
                };

                return new tblPreProductionCostDto
                {
                    PreProductionCostId = 0,
                    RnDOverhead = rndOverhead,
                };

            }
        }
        private async Task<object> GetProductionCost(string bookCode)
        {
            var productionCost = await _dbContext.TblProductionCost.Where(x => x.StrBookCode == bookCode && x.IsActive == true).FirstOrDefaultAsync();

            if (productionCost != null)
            {
                var costDetails = await _dbContext.TblProductionCostDetails
                    .Where(x => x.IntProductionCostId == productionCost.IntProductionCostId && x.IsActive == true)
                    .ToListAsync();

                var productionCostDto = new tblProductionCostDto
                {
                    TotalProductionCost = productionCost.NumTotalProductionCost
                };

                // Helper function to map details
                ProductionCostItem GetCostItem(string costType) =>
                    costDetails.FirstOrDefault(x => x.StrCostType == costType) != null
                        ? new ProductionCostItem
                        {
                            Factor = costDetails.FirstOrDefault(x => x.StrCostType == costType).NumFactor,
                            Quantity = costDetails.FirstOrDefault(x => x.StrCostType == costType).NumQuantity, // Ensure default value
                            UnitCost = costDetails.FirstOrDefault(x => x.StrCostType == costType).NumUnitCost,
                            Total = costDetails.FirstOrDefault(x => x.StrCostType == costType).NumTotal
                        }
                        : new ProductionCostItem();

                // Assigning cost items
                productionCostDto.Plates = new PlateCosts
                {
                    PlateForFormaBlack = GetCostItem("PlateForFormaBlack"),
                    PlateProcessingBlack = GetCostItem("PlateProcessingBlack"),
                    PlateForForma4Color = GetCostItem("PlateForForma4Color"),
                    PlateProcessing4Color = GetCostItem("PlateProcessing4Color"),
                    CoverPlate = GetCostItem("CoverPlate"),
                    CoverPlateProcessing = GetCostItem("CoverPlateProcessing"),
                    InnerPlate4Color = GetCostItem("InnerPlate4Color"),
                    InnerPlateProcessing4Color = GetCostItem("InnerPlateProcessing4Color"),
                    InnerPlate1Color = GetCostItem("InnerPlate1Color"),
                    InnerPlateProcessing1Color = GetCostItem("InnerPlateProcessing1Color")
                };

                productionCostDto.Papers = new PaperCosts
                {
                    PaperForFormaMainContent = GetCostItem("PaperForFormaMainContent"),
                    PaperForFormaCarrying = GetCostItem("PaperForFormaCarrying"),
                    CoverPaper = GetCostItem("CoverPaper"),
                    CoverPaperCarrying = GetCostItem("CoverPaperCarrying"),
                    InnerPaper = GetCostItem("InnerPaper"),
                    InnerPaperCarrying = GetCostItem("InnerPaperCarrying"),
                    PostaniPaper = GetCostItem("PostaniPaper"),
                    PostaniPaperCarrying = GetCostItem("PostaniPaperCarrying"),
                    MainForma4ColorPaper = GetCostItem("MainForma4ColorPaper"),
                    MainForma4ColorPaperCarrying = GetCostItem("MainForma4ColorPaperCarrying")
                };

                productionCostDto.Printing = new PrintingProcesses
                {
                    PrintingOfFormaBlack = GetCostItem("PrintingOfFormaBlack"),
                    PrintingOfForma4Color = GetCostItem("PrintingOfForma4Color"),
                    PrintingOfInner1Color = GetCostItem("PrintingOfInner1Color"),
                    PrintingOfInner4Color = GetCostItem("PrintingOfInner4Color"),
                    PrintingOfCover4Color = GetCostItem("PrintingOfCover4Color")
                };

                productionCostDto.PostPrinting = new PostPrintingProcesses
                {
                    LaminationOfCover = GetCostItem("LaminationOfCover"),
                    NumberingOfCover = GetCostItem("NumberingOfCover"),
                    CreasingOfCover = GetCostItem("CreasingOfCover"),
                    CoverCarrying = GetCostItem("CoverCarrying"),
                    Binding = GetCostItem("Binding"),
                    FinishedBooksCarrying = GetCostItem("FinishedBooksCarrying"),
                    ProductionOverhead = GetCostItem("ProductionOverhead")
                };

                return productionCostDto;
            }
            else
            {
                if (string.IsNullOrEmpty(bookCode)) return null;

                var basicInfo = await _dbContext.TblBasicInfo
                    .Where(x => x.StrBookcode == bookCode && x.IsActive == true)
                    .FirstOrDefaultAsync();

                if (basicInfo == null) return null;

                var bookMeasurement = await (from bm in _dbContext.TblBookMeasurements
                                             join bc in _dbContext.TblBookCover on bm.IntCoverTypeId equals bc.IntBookCoverId
                                             join bs in _dbContext.TblBookSettings on bm.IntCoverSettingsId equals bs.IntBookSettingsId
                                             where bm.StrBookCode == bookCode && bm.IsActive == true
                                             select new { bm, bc, bs }).FirstOrDefaultAsync();

                if (bookMeasurement == null) return null;

                decimal rndOverheadQuantity = (decimal)((basicInfo != null) ? (basicInfo.IntQuantity * basicInfo.TotalForma) : 0);

                var PlateForFormaBlack = basicInfo.NumFormaTotalColor;

                decimal PaperForFormaMainContent = 0;

                if (basicInfo.PaperWastage > 0)
                {
                    decimal paperWastageDecimal = (decimal)(basicInfo.PaperWastage/100);

                    PaperForFormaMainContent = (decimal)(basicInfo.IntQuantity *
                                                 (basicInfo.NumFormaTotalColor + basicInfo.NumPostaniTotalColor) *
                                                 (1 + paperWastageDecimal) / 1000);
                }
                else
                {
                    PaperForFormaMainContent = (decimal)(basicInfo.IntQuantity *
                                               ((basicInfo.NumFormaTotalColor) + (basicInfo.NumPostaniTotalColor)) / 1000);
                }

                var PrintingOfFormaBlack = basicInfo.IntQuantity*basicInfo.NumFormaTotalColor/1000;
                var Binding = (basicInfo.IntQuantity / 1000) * basicInfo.TotalForma;

                decimal bookSettingValue = decimal.TryParse(bookMeasurement.bs.StrBookSettingsName, out var tempValue) ? tempValue : 0m;
                var coverPaper = basicInfo.IntQuantity/bookMeasurement.bc.IntUomconvertion/bookSettingValue;

                // **Build DTO with calculated values**
                var productionCostDto = new tblProductionCostDto
                {
                    TotalProductionCost = 0, // No actual cost available
                    Plates = new PlateCosts
                    {
                        PlateForFormaBlack = new ProductionCostItem { Quantity = (decimal)PlateForFormaBlack },
                        PlateProcessingBlack = new ProductionCostItem { Quantity = (decimal)PlateForFormaBlack },

                    },
                    Papers = new PaperCosts
                    {
                        PaperForFormaMainContent = new ProductionCostItem { Quantity = PaperForFormaMainContent },
                        PaperForFormaCarrying = new ProductionCostItem { Quantity = PaperForFormaMainContent },
                        CoverPaper = new ProductionCostItem { Quantity = (decimal)coverPaper },
                        CoverPaperCarrying = new ProductionCostItem { Quantity = (decimal)coverPaper },
                    },
                    Printing = new PrintingProcesses
                    {
                        PrintingOfFormaBlack = new ProductionCostItem { Quantity = (decimal)PrintingOfFormaBlack }
                    },
                    PostPrinting = new PostPrintingProcesses
                    {
                        Binding = new ProductionCostItem { Quantity = (decimal)Binding },
                        ProductionOverhead = new ProductionCostItem { Quantity = rndOverheadQuantity }
                    }
                };

                return productionCostDto;
            }
        }
        private async Task<object> GetOpExMargins(string bookCode)
        {
            var opExMargin = await _dbContext.TblOpExMargin
                .Where(x => x.StrBookCode == bookCode && x.IsActive == true)
                .FirstOrDefaultAsync();

            if (opExMargin != null)
            {
                return new tblOpExMarginsDto
                {
                    OpExMarginId = opExMargin.IntOpExMarginId,
                    TotalCost = opExMargin.NumTotalCost,
                    QuantityAfterProductionLoss = opExMargin.NumQuantityAfterProductionLoss,
                    ProductionCostPerUnit = opExMargin.NumProductionCostPerUnit,
                    FinalSellingPrice = opExMargin.NumFinalSellingPrice,
                    OperationalExpenses = new tblOpExMarginsDto.OpExCosts
                    {
                        OpExAdExp = new tblOpExMarginsDto.CostItem
                        {
                            Factor = opExMargin.NumOpExAdExpFactor,
                            Total = opExMargin.NumOpExAdExpTotal
                        },
                        MarketingDepartmentOverhead = new tblOpExMarginsDto.CostItem
                        {
                            Factor = opExMargin.NumMarketingDepartmentOverheadFactor,
                            Total = opExMargin.NumMarketingDepartmentOverheadTotal
                        },
                        SalesCommission = new tblOpExMarginsDto.CostItem
                        {
                            Factor = opExMargin.NumSalesCommissionFactor,
                            Total = opExMargin.NumSalesCommissionTotal
                        },
                        IDevelopmentProgramCost = new tblOpExMarginsDto.CostItem
                        {
                            Factor = opExMargin.NumIdevelopmentProgramCostFactor,
                            Total = opExMargin.NumIdevelopmentProgramCostTotal
                        },
                        CashBackCommission = new tblOpExMarginsDto.CostItem
                        {
                            Factor = opExMargin.NumCashBackCommissionFactor,
                            Total = opExMargin.NumCashBackCommissionTotal
                        },
                        ProfitMargin = new tblOpExMarginsDto.CostItem
                        {
                            Factor = opExMargin.NumProfitMarginFactor,
                            Total = opExMargin.NumProfitMarginTotal
                        },
                        ReturnAdjustmentCost = new tblOpExMarginsDto.CostItem
                        {
                            Factor = opExMargin.NumReturnAdjustmentCostFactor,
                            Total = opExMargin.NumReturnAdjustmentCostTotal
                        },
                        PriceWithoutConsideringReturn = opExMargin.NumPriceWithoutConsideringReturn,
                        OpExSubTotal = opExMargin.NumOpExSubTotal
                    }
                };
            }
            else
            {
                var basicInfo = await _dbContext.TblBasicInfo.Where(x => x.StrBookcode == bookCode && x.IsActive == true).FirstOrDefaultAsync();

                decimal rndOverheadQuantity = (decimal)((basicInfo != null) ? (basicInfo.IntQuantity * basicInfo.TotalForma) : 0);

                decimal rndOverheadTotal = 0m;

                var preProductionCost = await _dbContext.TblPreProductionCost.Where(x => x.StrBookCode == bookCode && x.IsActive == true).FirstOrDefaultAsync();

                if (preProductionCost == null)
                {
                    rndOverheadTotal = rndOverheadQuantity * 1;
                }
                else
                {
                    rndOverheadTotal = rndOverheadQuantity * preProductionCost.NumRnDoverheadUnitCost;
                }
                // Calculate PreProductionTotalCost dynamically (sum of all total values)
                decimal preProductionTotalCost = (decimal)(preProductionCost.NumWritingTotal + preProductionCost.NumEditingTotal + preProductionCost.NumProofReadingTotal +
                                                 preProductionCost.NumComputerPhotocopyTotal + preProductionCost.NumLetterSettingTotal +
                                                 preProductionCost.NumInnerDesignTotal + preProductionCost.NumPastingTotal + preProductionCost.NumDesigningCoverTotal + rndOverheadTotal);



                var productionCost = await _dbContext.TblProductionCost
                    .Where(x => x.StrBookCode == bookCode && x.IsActive == true)
                    .FirstOrDefaultAsync();

                decimal productionTotalCost = 0;

                if (productionCost != null)
                {
                    var costDetails = await _dbContext.TblProductionCostDetails
                        .Where(x => x.IntProductionCostId == productionCost.IntProductionCostId && x.IsActive == true)
                        .ToListAsync();

                    productionTotalCost = costDetails.Sum(x => x.NumTotal);

                }

                decimal TotalCostOpex = preProductionTotalCost + productionTotalCost;

                decimal QuantityAfterProduction = (decimal)(basicInfo.IntQuantity * 0.99);

                decimal costPerUnit = TotalCostOpex / QuantityAfterProduction;

                decimal ProductionCost = productionTotalCost / QuantityAfterProduction;

                decimal ReturnAdjustmentCostFactor = (decimal)(QuantityAfterProduction - QuantityAfterProduction * (1 - (basicInfo.SalesReturn/100)));

                return new tblOpExMarginsDto
                {
                    OpExMarginId = 0,
                    TotalCost = TotalCostOpex,
                    QuantityAfterProductionLoss = QuantityAfterProduction,
                    ProductionCostPerUnit = ProductionCost,
                    OperationalExpenses = new OpExCosts
                    {
                        ReturnAdjustmentCost = new CostItem
                        {
                            Factor = ReturnAdjustmentCostFactor
                        }
                    }
                };
            }
        }
        public async Task<List<tblReadyForCostingBookDto>> GetCostingBookList(string? bookCode)
        {
            try
            {
                var result = await (from b in _dbContext.TblBookInfo
                                    join bu in _dbContext.TblBusinessUnit on b.IntBusinessUnitId equals bu.IntBusinessUnitId into buGroup
                                    from bu in buGroup.DefaultIfEmpty()
                                    join bm in _dbContext.TblBookMode on b.IntBookModeId equals bm.IntBookModeId into bmGroup
                                    from bm in bmGroup.DefaultIfEmpty()
                                    join ps in _dbContext.TblProjectSeries on b.IntProjectSeriesId equals ps.IntProjectSeriesId into psGroup
                                    from ps in psGroup.DefaultIfEmpty()
                                    join bc in _dbContext.TblBookClass on b.IntBookClassId equals bc.IntBookClassId into bcGroup
                                    from bc in bcGroup.DefaultIfEmpty()
                                    join bcat in _dbContext.TblBookCategory on b.IntBookCategoryId equals bcat.IntBookCategoryId into bcatGroup
                                    from bcat in bcatGroup.DefaultIfEmpty()
                                    join bt in _dbContext.TblBookType on b.IntBookTypeId equals bt.IntBookTypeId into btGroup
                                    from bt in btGroup.DefaultIfEmpty()
                                    join e in _dbContext.TblYear on b.IntEditionYearId equals e.IntYearId into eGroup
                                    from e in eGroup.DefaultIfEmpty()
                                    join ey in _dbContext.TblYear on b.IntExamYearId equals ey.IntYearId into eyGroup
                                    from ey in eyGroup.DefaultIfEmpty()
                                    join s in _dbContext.TblSubject on b.IntSubjectId equals s.IntSubjectId into sGroup
                                    from s in sGroup.DefaultIfEmpty()
                                    join p in _dbContext.TblPaper on b.IntPaperId equals p.IntPaperId into pGroup
                                    from p in pGroup.DefaultIfEmpty()
                                    join part in _dbContext.TblPart on b.IntPartId equals part.IntPartId into partGroup
                                    from part in partGroup.DefaultIfEmpty()
                                    join v in _dbContext.TblVolume on b.IntVolumeId equals v.IntVolumeId into vGroup
                                    from v in vGroup.DefaultIfEmpty()
                                    join o in _dbContext.TblBookOption on b.IntBookOptionId equals o.IntBookOptionId into oGroup
                                    from o in oGroup.DefaultIfEmpty()
                                    join rnd in _dbContext.TblRnDsection on b.IntRnDsectionId equals rnd.IntRnDsectionId into rndGroup
                                    from rnd in rndGroup.DefaultIfEmpty()
                                    join bs in _dbContext.TblBookGroup on b.IntBookGroupId equals bs.IntBookGroupId into bsGroup
                                    from bs in bsGroup.DefaultIfEmpty()
                                    join pro in _dbContext.TblProject on b.IntSubProjectId equals pro.IntProjectId into proGroup
                                    from pro in proGroup.DefaultIfEmpty()
                                    join bonus in _dbContext.TblBonusCategory on b.IntBonusCategoryId equals bonus.IntBonusCategoryId into bonusGroup
                                    from bonus in bonusGroup.DefaultIfEmpty()
                                    where b.IsPasting == true && b.IsSingleCosting == true && b.IsStartCosting == true
                                    && (string.IsNullOrEmpty(bookCode) || b.StrBookCode.ToLower().Trim() == bookCode.ToLower().Trim())
                                    orderby b.IntBookId descending
                                    select new tblReadyForCostingBookDto
                                    {
                                        BookId = b.IntBookId,
                                        BookNameEnglish = b.StrBookNameEnglish,
                                        BookNameBangla = b.StrBookNameBangla,
                                        BookCode = b.StrBookCode,
                                        MainBookCode = b.StrMainBookCode,
                                        OldBookCode = b.StrOldBookCode,
                                        BusinessUnitName = bu.StrCompanyName,
                                        BookOptionName = o.StrEditionTypeName,
                                        BookModeName = bm.StrBookModeName,
                                        RnDsectionName = rnd.StrRnDsectionName,
                                        ProjectSeriesName = ps.StrProjectSeriesName ?? "N/A",
                                        SubProjectNameEnglish = pro.StrProjectNameEnglish ?? "N/A",
                                        SubProjectNameBangla = pro.StrProjectNameBangla ?? "N/A",
                                        PrintColor = b.IntPrintColor,
                                        EditionVersion = b.IntEditionVersion == 0 ? null : b.IntEditionVersion,
                                        BookGroupName = bs.StrBookGroupName,
                                        BookClassName = bc.StrBookClassName,
                                        BookCategoryName = bcat.StrBookCategoryName,
                                        BookTypeName = bt.StrBookTypeName,
                                        Edition = e.StrYearNameEnglish,
                                        ExamYear = ey.StrYearNameEnglish,
                                        SubjectName = s.StrSubjectName,
                                        PaperName = p.StrPaperName,
                                        PartName = part.StrPartName,
                                        VolumeName = v.StrVolumeName,
                                        BonusCategoryName = bonus.StrBonusCategoryName,
                                        BookSourceId = b.IntBookSourceId,
                                        CountryId = b.IntCountryId,
                                        PublisherId = b.IntPublisherId,
                                        IsGroupBook = b.IsGroupBook,
                                        IsInGroupBook = b.IsInGroupBook,
                                        CurrentTab = _dbContext.TblCostingPhaseTracking.Where(t => t.StrBookCode == b.StrBookCode).OrderByDescending(t => t.IntPhaseTrackingId).Select(s => s.StrCurrentTab).FirstOrDefault() ?? "",
                                        NextTab = _dbContext.TblCostingPhaseTracking.Where(t => t.StrBookCode == b.StrBookCode).OrderByDescending(t => t.IntPhaseTrackingId).Select(s => s.StrNextTab).FirstOrDefault() ?? ""
                                    }).AsNoTracking().ToListAsync();

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
