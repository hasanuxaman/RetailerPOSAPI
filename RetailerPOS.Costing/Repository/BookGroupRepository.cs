using AFP.DATA.DbContexts;
using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.Costing;
using AFP.DTOS.DTOs.RnDDtos;
using AFP.Fusion.Costing.Interface;
using AFP.Fusion.User.Interface.RND;
using Microsoft.EntityFrameworkCore;

namespace AFP.Fusion.Costing.Repository
{
    public class BookGroupRepository : IBookGroupRepository
    {
        private ALFGRPDB _dbContext;
        private static IBookRepository _book = default!;
        public BookGroupRepository(ALFGRPDB dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<List<tblReadyForCostingBookDto>> GetReadyForCostingBook(string? bookCode)
        {
            try
            {
                List<tblReadyForCostingBookDto> costingBook = new List<tblReadyForCostingBookDto>();

                costingBook = await (from b in _dbContext.TblBookInfo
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
                                     where (string.IsNullOrEmpty(bookCode) || b.StrBookCode.ToLower().Trim() == bookCode.ToLower().Trim())
                                     && b.IsPasting == true && b.IsSingleCosting == true && b.IsStartCosting == false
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
                                         ProjectSeriesName = ps.StrProjectSeriesName,
                                         SubProjectNameEnglish = pro.StrProjectNameEnglish,
                                         SubProjectNameBangla = pro.StrProjectNameBangla,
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
                                     }).AsNoTracking().ToListAsync();

                return costingBook;

            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<MessageResponseModel> CreateCostingBookGroup(tblBookGroupDto bookGroupDto)
        {
            try
            {
                var bookCodes = bookGroupDto.GroupBookCodes.Select(g => g.BookCode).ToList();
                var baseBookCode = bookGroupDto.GroupBookCodes.Where(g => g.IsMainBookCode == true).Select(g => g.BookCode).FirstOrDefault();

                if (string.IsNullOrEmpty(baseBookCode))
                {
                    return new MessageResponseModel
                    {
                        message = "Main Book Code Required",
                        success = false,
                        statuscode = 500
                    };
                }

                var checkGroupBookSBU = await _dbContext.TblBookInfo.Where(b => bookCodes.Contains(b.StrBookCode) && b.IsActive == true).ToListAsync();

                bool allSameBusinessUnit = checkGroupBookSBU
                  .Select(b => b.IntBusinessUnitId)
                  .Distinct()
                  .Count() == 1;

                if (allSameBusinessUnit)
                {
                    var checkExist = checkGroupBookSBU.FirstOrDefault(x => x.StrBookCode.ToLower().Trim() == baseBookCode.ToLower().Trim() && x.IsActive == true);

                    if (checkExist == null)
                    {
                        return new MessageResponseModel
                        {
                            message = "Book Code Already Exist",
                            success = false,
                            statuscode = 500
                        };
                    }

                    if (bookGroupDto.IsGroupCostingOnly)
                    {
                        await _dbContext.TblBookInfo.Where(x => bookCodes.Contains(x.StrBookCode)).ExecuteUpdateAsync(setters => setters.SetProperty(x => x.IsSingleCosting, false).SetProperty(x => x.IsInGroupBook, true).SetProperty(x => x.IsGroupBook, false));
                    }
                    else
                    {
                        await _dbContext.TblBookInfo.Where(x => bookCodes.Contains(x.StrBookCode)).ExecuteUpdateAsync(setters => setters.SetProperty(x => x.IsSingleCosting, true).SetProperty(x => x.IsInGroupBook, true).SetProperty(x => x.IsGroupBook, false));
                    }

                    var newBookCode = new TblBookInfo
                    {
                        StrBookNameEnglish = checkExist.StrBookNameEnglish,
                        StrBookNameBangla = checkExist.StrBookNameBangla,
                        StrBookCode = bookGroupDto.GroupCode,
                        StrMainBookCode = checkExist.StrMainBookCode,
                        StrOldBookCode = checkExist.StrOldBookCode,
                        IntBusinessUnitId = checkExist.IntBusinessUnitId,
                        IntBookOptionId = checkExist.IntBookOptionId,
                        IntBookModeId = checkExist.IntBookModeId,
                        IntRnDsectionId = checkExist.IntRnDsectionId,
                        IntProjectSeriesId = checkExist.IntProjectSeriesId,
                        IntSubProjectId = checkExist.IntSubProjectId,
                        IntBookCategoryId = checkExist.IntBookCategoryId,
                        IntBookClassId = checkExist.IntBookClassId,
                        IntBookTypeId = checkExist.IntBookTypeId,
                        IntBookGroupId = checkExist.IntBookGroupId,
                        IntPrintColor = checkExist.IntPrintColor,
                        IntEditionVersion = checkExist.IntEditionVersion,
                        IntEditionYearId = checkExist.IntEditionYearId,
                        IntExamYearId = checkExist.IntExamYearId,
                        IntSubjectId = checkExist.IntSubjectId,
                        IntPaperId = checkExist.IntPaperId,
                        IntVolumeId = checkExist.IntVolumeId,
                        IntPartId = checkExist.IntPartId,
                        IntBookSourceId = checkExist.IntBookSourceId,
                        IntBonusCategoryId = checkExist.IntBonusCategoryId,
                        IntUpdatedBy = checkExist.IntUpdatedBy,
                        IntCreatedBy = checkExist.IntCreatedBy,
                        DteUpdatedDate = DateTime.Now,
                        DteCreatedDate = DateTime.Now,
                        IntPublisherId = checkExist.IntPublisherId,
                        IntCountryId = checkExist.IntCountryId,
                        IsStatus = true,
                        IsActive = true,
                        IsPasting = true,
                        IsProduction = true,
                        IsGroupBook = true,
                        IsStartCosting = false,
                        IsSingleCosting = bookGroupDto.IsGroupCostingOnly,
                        IsInGroupBook = false,
                    };

                    _dbContext.TblBookInfo.Add(newBookCode);
                    await _dbContext.SaveChangesAsync();

                    var bookGroupExist = await _dbContext.TblBookGroupCode.AnyAsync(x => x.StrBookGroupCode.ToLower().Trim() == bookGroupDto.GroupCode.ToLower().Trim());

                    if (!bookGroupExist)
                    {
                        var newBookGroup = bookGroupDto.GroupBookCodes.Select(book => new TblBookGroupCode
                        {
                            StrBookGroupCode = newBookCode.StrBookCode,
                            StrBookCode = book.BookCode,
                            IntUpdatedBy = bookGroupDto.UpdatedBy,
                            IntCreatedBy = bookGroupDto.UpdatedBy,
                            DteUpdatedDate = DateTime.Now,
                            DteCreatedDate = DateTime.Now,
                            IsActive = true
                        }).ToList();

                        _dbContext.TblBookGroupCode.AddRange(newBookGroup);
                        await _dbContext.SaveChangesAsync();

                        return new MessageResponseModel
                        {
                            message = "Book Group Code Created Successfully",
                            success = true,
                            statuscode = 201
                        };


                    }
                    return new MessageResponseModel
                    {
                        message = "Book Group Code Already Exist",
                        success = false,
                        statuscode = 500
                    };
                }
                else
                {
                    return new MessageResponseModel
                    {
                        message = "All Book Codes Must Be Same Business Unit",
                        success = false,
                        statuscode = 500
                    };
                }
               
            }
            catch (Exception)
            {
                throw;
            }
        }

    }
}


