using AFP.DATA.DbContexts;
using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.RnDDtos;
using AFP.Fusion.RnD.Interface.IRnDRepository;
using AFP.Fusion.User.Interface.RND;
using AFP.Repository.IRepository.IUserLogRepository;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;


namespace AFP.Fusion.User.REPOSITORY.RND
{
    public class BookRepository : IBookRepository
    {
        private ALFGRPDB _dbContext;

        private readonly IBookApprovalRepository _bookInfoApprovalFlow;
        private readonly IUserLogService _userLogService;
        public BookRepository(ALFGRPDB dbContext, IBookApprovalRepository bookApprovalRepository, IUserLogService userLogService)
        {
            _dbContext = dbContext;
            _bookInfoApprovalFlow = bookApprovalRepository;
            _userLogService = userLogService;
        }

        public async Task<MessageResponseModel> AddBookInfo(tblBookInfoBufferDto infoBuffer)
        {
            using var transaction = await _dbContext.Database.BeginTransactionAsync();
            try
            {
                MessageResponseModel mes = new MessageResponseModel();
                string originalBookCode = infoBuffer.BookCode.ToLower().Trim();
                string newBookCode = originalBookCode;

                var bbExists = await _dbContext.TblBookInfoBuffer
                    .Where(n => n.StrBookCode.ToLower().Trim() == newBookCode && n.IsActive == true)
                    .FirstOrDefaultAsync();

                if (bbExists != null)
                {

                    int lastDigitIndex = newBookCode.Length - 1;

                    while (lastDigitIndex >= 1 && (!char.IsDigit(newBookCode[lastDigitIndex]) || !char.IsDigit(newBookCode[lastDigitIndex - 1])))
                    {
                        lastDigitIndex--;
                    }

                    if (lastDigitIndex >= 1) 
                    {
                        string lastTwoDigits = newBookCode.Substring(lastDigitIndex - 1, 2);
                        int lastNumber = int.Parse(lastTwoDigits);

                        lastNumber++;

                        string prefix = newBookCode.Substring(0, lastDigitIndex - 1);
                        newBookCode = prefix + lastNumber.ToString("D2"); // Ensure two-digit format (e.g., 09 -> 10)

                        bbExists = await _dbContext.TblBookInfoBuffer.Where(n => n.StrBookCode.ToLower().Trim() == newBookCode && n.IsActive == true).FirstOrDefaultAsync();

                        while (bbExists != null)
                        {
                            lastNumber++;
                            newBookCode = prefix + lastNumber.ToString("D2"); 
                            bbExists = await _dbContext.TblBookInfoBuffer.Where(n => n.StrBookCode.ToLower().Trim() == newBookCode && n.IsActive == true).FirstOrDefaultAsync();
                        }
                    }

                    return mes = new MessageResponseModel
                    {
                        success = false,
                        statuscode = 409,
                        message = $"Book Code {originalBookCode.ToUpper()} already exists.",
                        data = new
                        {
                            NewBookCode = newBookCode.ToUpper(),
                            OldBookCode = originalBookCode.ToUpper()
                        }
                    };
                }

                string finalBookCode = newBookCode.ToUpper();

                TblBookInfoBuffer b = new TblBookInfoBuffer
                {
                    StrBookNameEnglish = infoBuffer.BookNameEnglish,
                    StrBookNameBangla = infoBuffer.BookNameBangla,
                    StrBookCode = finalBookCode,
                    StrMainBookCode = infoBuffer.MainBookCode,
                    StrOldBookCode = infoBuffer.MainBookCode,
                    IntBusinessUnitId = infoBuffer.BusinessUnitId,
                    IntBookOptionId = infoBuffer.BookOptionId,
                    IntBookModeId = infoBuffer.BookModeId,
                    IntRnDsectionId = infoBuffer.RndsectionId,
                    IntProjectSeriesId = infoBuffer.ProjectSeriesId,
                    IntSubProjectId = infoBuffer.SubProjectId,
                    IntBookCategoryId = infoBuffer.BookCategoryId,
                    IntBookClassId = infoBuffer.BookClassId,
                    IntBookTypeId = infoBuffer.BookTypeId,
                    IntBookGroupId = infoBuffer.BookGroupId,
                    IntPrintColor = infoBuffer.PrintColorId,
                    IntEditionVersion = infoBuffer.EditionVersion,
                    IntEditionYearId = infoBuffer.EditionYearId,
                    IntExamYearId = infoBuffer.ExamYearId,
                    IntSubjectId = infoBuffer.SubjectId,
                    IntPaperId = infoBuffer.PaperId,
                    IntVolumeId = infoBuffer.VolumeId,
                    IntPartId = infoBuffer.PartId,
                    IntBookSourceId = infoBuffer.BookSourceId,
                    IntBonusCategoryId = infoBuffer.BonusCategoryId,
                    IntPublisherId = infoBuffer.PublisherId,
                    IntCountryId = infoBuffer.CountryId,
                    IntUpdatedBy = infoBuffer.UpdatedBy,
                    IntCreatedBy = infoBuffer.UpdatedBy,
                    DteUpdatedDate = DateTime.Now,
                    DteCreatedDate = DateTime.Now,
                    IsStatus = true,
                    IsActive = true
                };

                await _dbContext.TblBookInfoBuffer.AddAsync(b);
                await _dbContext.SaveChangesAsync();

                //IntBookOptionId=1,2,3 for all Are New Book in different Business Unit
                if (b.IntBookOptionId==1 || b.IntBookOptionId== 2 || b.IntBookOptionId == 3)
                {
                    //for new book approval flow
                    await _bookInfoApprovalFlow.CreateBookInfoApprovalFlow("f101", b);
                }
                else
                {
                    //for old book approval flow
                    await _bookInfoApprovalFlow.CreateBookInfoApprovalFlow("f107", b);
                }

                LogModel Userlog = new LogModel
                {
                    Message = $"Include new book named {b.StrBookNameEnglish}",
                    JsonPayload = JsonSerializer.Serialize(b),
                    ActionType = "Include a new book",
                    UpdatedBy = b.IntUpdatedBy
                };

                await _userLogService.CreateLog(Userlog);
                await transaction.CommitAsync();

                mes.success = true;
                mes.statuscode = 201;
                mes.message = newBookCode == originalBookCode
                    ? "Book Created Successfully."
                    : $"Book Created Successfully. New Book Code: {finalBookCode}";

                return mes;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw new Exception(ex.Message);
            }
        }
        public async Task<List<tblGetAllBookInfoDto>> GetAllBookInfo(long? businessUnitId)
        {
            try
            {
                List<tblGetAllBookInfoDto> res = new List<tblGetAllBookInfoDto>();

                res = await (from b in _dbContext.TblBookInfo
                             join bu in _dbContext.TblBusinessUnit on b.IntBusinessUnitId equals bu.IntBusinessUnitId into buGroup
                             from bu in buGroup.DefaultIfEmpty()
                             join bm in _dbContext.TblBookMode on b.IntBookModeId equals bm.IntBookModeId into bmGroup
                             from bm in bmGroup.DefaultIfEmpty()
                             join ps in _dbContext.TblProjectSeries on b.IntProjectSeriesId equals ps.IntProjectSeriesId into psGroup
                             from ps in psGroup.DefaultIfEmpty()
                             join bc in _dbContext.TblBookCategory on b.IntBookCategoryId equals bc.IntBookCategoryId into bcGroup
                             from bc in bcGroup.DefaultIfEmpty()
                             join c in _dbContext.TblBookClass on b.IntBookClassId equals c.IntBookClassId into cGroup
                             from c in cGroup.DefaultIfEmpty()
                             join bt in _dbContext.TblBookType on b.IntBookTypeId equals bt.IntBookTypeId into btGroup
                             from bt in btGroup.DefaultIfEmpty()
                             join y in _dbContext.TblYear on b.IntEditionYearId equals y.IntYearId into yGroup
                             from y in yGroup.DefaultIfEmpty()
                             join e in _dbContext.TblYear on b.IntExamYearId equals e.IntYearId into eGroup
                             from e in eGroup.DefaultIfEmpty()
                             join s in _dbContext.TblSubject on b.IntSubjectId equals s.IntSubjectId into sGroup
                             from s in sGroup.DefaultIfEmpty()
                             join p in _dbContext.TblPaper on b.IntPaperId equals p.IntPaperId into pGroup
                             from p in pGroup.DefaultIfEmpty()
                             join v in _dbContext.TblVolume on b.IntVolumeId equals v.IntVolumeId into vGroup
                             from v in vGroup.DefaultIfEmpty()
                             join bs in _dbContext.TblBookGroup on b.IntBookGroupId equals bs.IntBookGroupId into bsGroup
                             from bs in bsGroup.DefaultIfEmpty()
                             where b.IsActive == true && b.IsStatus == true &&(businessUnitId == null || b.IntBusinessUnitId == businessUnitId)
                             orderby b.IntBookId descending
                             select new tblGetAllBookInfoDto
                             {
                                 BookId = b.IntBookId,
                                 BookNameEnglish = b.StrBookNameEnglish,
                                 BookNameBangla = b.StrBookNameBangla,
                                 BookCode = b.StrBookCode,
                                 BusinessUnitId = b.IntBusinessUnitId,
                                 BusinessUnitName = bu != null ? bu.StrCompanyName : null,
                                 BookModeName = bm != null ? bm.StrBookModeName : null,
                                 ProjectSeriesName = ps != null ? ps.StrProjectSeriesName : null,
                                 BookClassName = c != null ? c.StrBookClassName : null,
                                 BookCategoryName = bc != null ? bc.StrBookCategoryName : null,
                                 BookTypeName = bt != null ? bt.StrBookTypeName : null,
                                 Edition = y != null ? y.StrYearNameEnglish : null,
                                 ExamYear = e != null ? e.StrYearNameEnglish : null,
                                 SubjectName = s != null ? s.StrSubjectName : null,
                                 PaperName = p != null ? p.StrPaperName : null,
                                 VolumeName = v != null ? v.StrVolumeName : null,
                                 BookGroupName = bs != null ? bs.StrBookGroupName : null,
                             }).AsNoTracking().ToListAsync();
                return res;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public string GenerateBookCode(tblGenerateBookCode book)
        {

            string slNo = "00";


            string bookCode = $"{book.BusinessUnitName}" +
                              $"{book.BookClassName}" +
                              $"{book.Edition}" +
                              $"{book.BookTypeName}" +
                              $"{book.BookNameEnglish}" +
                              $"{book.Paper}" +
                              $"{book.Volume}" +
                              $"{book.Part}" +
                              $"{book.BookCategoryName}" +
                              $"{book.RnDsectionName}" +
                              $"{book.PrintColor}" +
                              $"{slNo}";

            return bookCode;
        }
        public async Task<List<tblGetBookInfoDto>> GetBookInfoByCode(string bookCode)
        {
            try
            {
                List<tblGetBookInfoDto> res = new List<tblGetBookInfoDto>();

                res = await (from b in _dbContext.TblBookInfoBuffer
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
                             where b.StrBookCode.ToLower().Trim() == bookCode.ToLower().Trim() && b.IsActive == true

                             select new tblGetBookInfoDto
                             {
                                 BookId = b.IntBookBufferId,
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
                                 EditionVersion = b.IntEditionVersion==0?null: b.IntEditionVersion,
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

                             }).AsNoTracking().ToListAsync();


                return res;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<List<tblGetBookInfoDto>> GetFinalBookInfoByCode(string bookCode)
        {
            try
            {

                if (string.IsNullOrWhiteSpace(bookCode))
                {
                    return new List<tblGetBookInfoDto>();
                }
                List<tblGetBookInfoDto> res = new List<tblGetBookInfoDto>();

                res = await (from b in _dbContext.TblBookInfo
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
                             where b.StrBookCode.ToLower().Trim() == bookCode.ToLower().Trim() && b.IsActive == true

                             select new tblGetBookInfoDto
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

                             }).AsNoTracking().ToListAsync();


                return res;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<MessageResponseModel>UpdateBookInfo(tblBookInfoBufferDto updateBookInfoDto)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();


                var existingBook = await _dbContext.TblBookInfoBuffer.Where(n => n.IntBookBufferId == updateBookInfoDto.BookId && n.IsActive == true).FirstOrDefaultAsync();

              

                if (existingBook != null)
                {
                    if (existingBook.StrBookCode.Trim().ToLower() != updateBookInfoDto.BookCode.Trim().ToLower())
                    {
                        string originalBookCode = updateBookInfoDto.BookCode.ToLower().Trim();
                        string newBookCode = originalBookCode;

                        var bbExists = await _dbContext.TblBookInfoBuffer
                            .Where(n => n.StrBookCode.ToLower().Trim() == newBookCode && n.IsActive == true)
                            .FirstOrDefaultAsync();

                        if (bbExists != null)
                        {

                            int lastDigitIndex = newBookCode.Length - 1;

                            while (lastDigitIndex >= 1 && (!char.IsDigit(newBookCode[lastDigitIndex]) || !char.IsDigit(newBookCode[lastDigitIndex - 1])))
                            {
                                lastDigitIndex--;
                            }

                            if (lastDigitIndex >= 1)
                            {
                                string lastTwoDigits = newBookCode.Substring(lastDigitIndex - 1, 2);
                                int lastNumber = int.Parse(lastTwoDigits);

                                lastNumber++;

                                string prefix = newBookCode.Substring(0, lastDigitIndex - 1);
                                newBookCode = prefix + lastNumber.ToString("D2"); 

                                bbExists = await _dbContext.TblBookInfoBuffer.Where(n => n.StrBookCode.ToLower().Trim() == newBookCode && n.IsActive == true).FirstOrDefaultAsync();

                                while (bbExists != null)
                                {
                                    lastNumber++;
                                    newBookCode = prefix + lastNumber.ToString("D2");
                                    bbExists = await _dbContext.TblBookInfoBuffer.Where(n => n.StrBookCode.ToLower().Trim() == newBookCode && n.IsActive == true).FirstOrDefaultAsync();
                                }
                            }

                            return mes = new MessageResponseModel
                            {
                                success = false,
                                statuscode = 409,
                                message = $"Book Code {originalBookCode.ToUpper()} already exists.",
                                data = new
                                {
                                    NewBookCode = newBookCode.ToUpper(),
                                    OldBookCode = originalBookCode.ToUpper()
                                }
                            };
                        }

                        string finalBookCode = newBookCode.ToUpper();

                        existingBook.StrBookCode = finalBookCode;
                        //TblBookInfoApprovalFlow
                        var existingBookApproval = await _dbContext.TblFlowInstance.Where(n => n.IntBookBufferId == updateBookInfoDto.BookId && n.IsActive == true).FirstOrDefaultAsync();

                        if (existingBookApproval != null)
                        {
                            existingBookApproval.StrBookCode = finalBookCode;
                            existingBookApproval.IntUpdatedBy = updateBookInfoDto.UpdatedBy;
                            existingBookApproval.DteUpdatedDate = DateTime.Now;
                            _dbContext.TblFlowInstance.Update(existingBookApproval);
                        }
                    }

                    existingBook.StrBookNameEnglish = updateBookInfoDto.BookNameEnglish;
                    existingBook.StrBookNameBangla = updateBookInfoDto.BookNameBangla;                    
                    existingBook.StrMainBookCode = updateBookInfoDto.MainBookCode;
                    existingBook.StrOldBookCode = updateBookInfoDto.MainBookCode;                    
                    existingBook.IntBusinessUnitId = updateBookInfoDto.BusinessUnitId;
                    existingBook.IntBookOptionId = updateBookInfoDto.BookOptionId;
                    existingBook.IntBookModeId = updateBookInfoDto.BookModeId;
                    existingBook.IntRnDsectionId = updateBookInfoDto.RndsectionId;
                    existingBook.IntProjectSeriesId = updateBookInfoDto.ProjectSeriesId;
                    existingBook.IntSubProjectId = updateBookInfoDto.SubProjectId;
                    existingBook.IntBookCategoryId = updateBookInfoDto.BookCategoryId;
                    existingBook.IntBookClassId = updateBookInfoDto.BookClassId;
                    existingBook.IntBookTypeId = updateBookInfoDto.BookTypeId;
                    existingBook.IntBookGroupId = updateBookInfoDto.BookGroupId;
                    existingBook.IntPrintColor = updateBookInfoDto.PrintColorId;
                    existingBook.IntEditionVersion = updateBookInfoDto.EditionVersion;
                    existingBook.IntEditionYearId = updateBookInfoDto.EditionYearId;
                    existingBook.IntExamYearId = updateBookInfoDto.ExamYearId;
                    existingBook.IntSubjectId = updateBookInfoDto.SubjectId;
                    existingBook.IntPaperId = updateBookInfoDto.PaperId;
                    existingBook.IntVolumeId = updateBookInfoDto.VolumeId;
                    existingBook.IntPartId = updateBookInfoDto.PartId;
                    existingBook.IntBookSourceId = updateBookInfoDto.BookSourceId;
                    existingBook.IntBonusCategoryId = updateBookInfoDto.BonusCategoryId;
                    existingBook.IntPublisherId = updateBookInfoDto.PublisherId;
                    existingBook.IntCountryId = updateBookInfoDto.CountryId;
                    existingBook.IntUpdatedBy = updateBookInfoDto.UpdatedBy;
                    existingBook.DteUpdatedDate = DateTime.Now;

                    _dbContext.TblBookInfoBuffer.Update(existingBook);
                    await _dbContext.SaveChangesAsync();
                    
                    
                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = "Book Info Updated Successfully.";
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "Book Info not found.";
                }

                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<List<DropdownOptionModel>> GetBookNameByParameters(long? businessUnitId, long? bookClassId, long? bookCategoryId, long? bookTypeId, long? editionYearId, long? examYearId, long? subjectId, long? paperId, long? volumeId, long? partId, long? bookGroupId, long? bookOptionId, long? bookModeId, long? rndSectionId, long? projectSeriesId, long? subProjectId, long? printColorId, long? bonusCategoryId,string? IsPasting)
        {
            try
            {
                List<DropdownOptionModel> res = new List<DropdownOptionModel>();

                res = await (from b in _dbContext.TblBookInfo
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

                             where (b.IsActive == true && b.IsStatus == true) && (businessUnitId == null || b.IntBusinessUnitId == businessUnitId)
                             && (bookClassId == null || b.IntBookClassId == bookClassId) && (bookCategoryId == null || b.IntBookCategoryId == bookCategoryId)
                             && (bookTypeId == null || b.IntBookTypeId == bookTypeId) && (editionYearId == null || b.IntEditionYearId == editionYearId)
                             && (examYearId == null || b.IntExamYearId == examYearId) && (subjectId == null || b.IntSubjectId == subjectId) && (paperId == null || b.IntPaperId == paperId)
                             && (volumeId == null || b.IntVolumeId == volumeId) && (partId == null || b.IntPartId == partId) && (bookGroupId == null || b.IntBookGroupId == bookGroupId)
                             && (bookOptionId == null || b.IntBookOptionId == bookOptionId) && (bookModeId == null || b.IntBookModeId == bookModeId)
                             && (rndSectionId == null || b.IntRnDsectionId == rndSectionId) && (projectSeriesId == null || b.IntProjectSeriesId == projectSeriesId)
                             && (subProjectId == null || b.IntSubProjectId == subProjectId) && (printColorId == null || b.IntPrintColor == printColorId)
                             && (bonusCategoryId == null || b.IntBonusCategoryId == bonusCategoryId) 
                             && (IsPasting == null || (IsPasting == "0" && b.IsPasting == false) || (IsPasting == "1" && b.IsPasting == true))
                             orderby b.IntBookId descending
                             select new DropdownOptionModel
                             {
                                 //Book Name + Exam + Paper + Volume + Part
                                 id = b.IntBookId,
                                 label = b.StrBookNameEnglish + " | Exam:" + ey.StrYearNameEnglish + (p.StrPaperName != "N/A" ? " | " + p.StrPaperName : string.Empty)
                                        + (v.StrVolumeName != "N/A" ? " | " + v.StrVolumeName : string.Empty)+ (part.StrPartName != "N/A" ? " | " + part.StrPartName : string.Empty),
                                 code = b.StrBookCode
                             }).AsNoTracking().ToListAsync();
                return res;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<MessageResponseModel> CreateBookOption(tblBaseBookEntityDto editionType)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                bool etExists = await _dbContext.TblBookOption.AnyAsync(n => n.StrEditionTypeName.ToLower().Trim() == editionType.Name.ToLower().Trim() && n.IsActive == true && n.IntBusinessUnitId == editionType.BusinessUnitId);

                if (!etExists)
                {
                    TblBookOption e = new TblBookOption();

                    e.StrEditionTypeName = editionType.Name;
                    e.IntBusinessUnitId = editionType.BusinessUnitId;
                    e.IntUpdatedBy = editionType.UpdatedBy;
                    e.IntCreatedBy = editionType.UpdatedBy;
                    e.DteUpdatedDate = DateTime.Now;
                    e.DteCreatedDate = DateTime.Now;
                    e.IsActive = true;

                    await _dbContext.TblBookOption.AddAsync(e);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    TblBookOptionLog log = new TblBookOptionLog();
                    log.IntBookOptionId = e.IntBookOptionId;
                    log.StrEditionTypeName = e.StrEditionTypeName;
                    log.IntBusinessUnitId = e.IntBusinessUnitId;
                    log.IntUpdatedBy = e.IntUpdatedBy;
                    log.IntCreatedBy = e.IntCreatedBy;
                    log.DteUpdatedDate = e.DteUpdatedDate;
                    log.DteCreatedDate = e.DteCreatedDate;
                    log.IsActive = e.IsActive;

                    await _dbContext.TblBookOptionLog.AddAsync(log);
                    await _dbContext.SaveChangesAsync();
                    #endregion

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = "Book Option Create Successflly.";
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 409;
                    mes.message = "This Book Option has been already exist.";
                }

                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<MessageResponseModel> UpdateBookOption(tblBaseBookEntityDto editionType)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblBookOption
                                          .Where(n => n.IntBookOptionId == editionType.Id && n.IsActive == true)
                                          .FirstOrDefaultAsync();

                if (res != null)
                {
                    bool exists = await _dbContext.TblBookOption.AnyAsync(n => n.StrEditionTypeName.ToLower().Trim() == editionType.Name.ToLower().Trim()
                                                              && n.IsActive == true && n.IntBusinessUnitId == editionType.BusinessUnitId && n.IntBookOptionId != editionType.Id);

                    if (!exists)
                    {
                        res.StrEditionTypeName = editionType.Name;
                        res.IntBusinessUnitId = editionType.BusinessUnitId;
                        res.IntUpdatedBy = editionType.UpdatedBy;
                        res.DteUpdatedDate = DateTime.Now;

                        _dbContext.TblBookOption.Update(res);
                        await _dbContext.SaveChangesAsync();

                        #region Log
                        TblBookOptionLog log = new TblBookOptionLog();

                        log.IntBookOptionId = res.IntBookOptionId;
                        log.StrEditionTypeName = res.StrEditionTypeName;
                        log.IntBusinessUnitId = res.IntBusinessUnitId;
                        log.IntUpdatedBy = res.IntUpdatedBy;
                        log.IntCreatedBy = res.IntCreatedBy;
                        log.DteUpdatedDate = res.DteUpdatedDate;
                        log.DteCreatedDate = res.DteCreatedDate;
                        log.IsActive = res.IsActive;

                        await _dbContext.TblBookOptionLog.AddAsync(log);
                        await _dbContext.SaveChangesAsync();

                        #endregion

                        mes.success = true;
                        mes.statuscode = 200;
                        mes.message = "Book Option updated successfully.";
                    }
                    else
                    {
                        mes.success = false;
                        mes.statuscode = 409;
                        mes.message = "This Book Option already exists.";
                    }
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "This Book Option does not exist.";
                }

                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<MessageResponseModel> DeleteBookOption(tblBaseBookEntityDto editionType)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblBookOption.Where(n => n.IntBookOptionId == editionType.Id && n.IsActive == true).FirstOrDefaultAsync();

                if (res != null)
                {
                    res.IsActive = false;
                    res.IntUpdatedBy = editionType.UpdatedBy;
                    res.DteUpdatedDate = DateTime.Now;

                    _dbContext.TblBookOption.Update(res);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    TblBookOptionLog log = new TblBookOptionLog();

                    log.IntBookOptionId = res.IntBookOptionId;
                    log.StrEditionTypeName = res.StrEditionTypeName;
                    log.IntBusinessUnitId = res.IntBusinessUnitId;
                    log.IntUpdatedBy = res.IntUpdatedBy;
                    log.IntCreatedBy = res.IntCreatedBy;
                    log.DteUpdatedDate = res.DteUpdatedDate;
                    log.DteCreatedDate = res.DteCreatedDate;
                    log.IsActive = res.IsActive;

                    await _dbContext.TblBookOptionLog.AddAsync(log);
                    await _dbContext.SaveChangesAsync();

                    #endregion

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = "This Edition Type Deleted Successflly.";
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "This Edition Type not Deleted.";
                }
                return mes;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<List<tblBaseBookEntityDto>> GetBookOptionList()
        {
            try
            {
                List<tblBaseBookEntityDto> editionTypeList = new List<tblBaseBookEntityDto>();

                editionTypeList = await (from e in _dbContext.TblBookOption
                                         where e.IsActive == true
                                         orderby e.IntBookOptionId descending
                                         select new tblBaseBookEntityDto
                                         {
                                             Id = e.IntBookOptionId,
                                             Name = e.StrEditionTypeName,
                                             BusinessUnitId = e.IntBusinessUnitId,
                                             BusinessUnitName = _dbContext.TblBusinessUnit.Where(n => n.IntBusinessUnitId == e.IntBusinessUnitId)
                                                                                          .Select(n => n.StrCompanyName).FirstOrDefault(),
                                         }).ToListAsync();
                return editionTypeList;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<MessageResponseModel> CreateBookMode(tblBaseBookEntityDto bookMode)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                bool etExists = await _dbContext.TblBookMode.AnyAsync(n => n.StrBookModeName.ToLower().Trim() == bookMode.Name.ToLower().Trim() && n.IntBusinessUnitId == bookMode.BusinessUnitId && n.IsActive == true);

                if (!etExists)
                {
                    TblBookMode e = new TblBookMode();

                    e.StrBookModeName = bookMode.Name;
                    e.IntBusinessUnitId = bookMode.BusinessUnitId;
                    e.IntUpdatedBy = bookMode.UpdatedBy;
                    e.IntCreatedBy = bookMode.UpdatedBy;
                    e.DteUpdatedDate = DateTime.Now;
                    e.DteCreatedDate = DateTime.Now;
                    e.IsActive = true;

                    await _dbContext.TblBookMode.AddAsync(e);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    TblBookModeLog log = new TblBookModeLog();
                    log.IntBookModeId = e.IntBookModeId;
                    log.StrBookModeName = e.StrBookModeName;
                    log.IntBusinessUnitId = e.IntBusinessUnitId;
                    log.IntUpdatedBy = e.IntUpdatedBy;
                    log.IntCreatedBy = e.IntCreatedBy;
                    log.DteUpdatedDate = e.DteUpdatedDate;
                    log.DteCreatedDate = e.DteCreatedDate;
                    log.IsActive = e.IsActive;

                    await _dbContext.TblBookModeLog.AddAsync(log);
                    await _dbContext.SaveChangesAsync();
                    #endregion

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = "Book Mode Create Successflly.";
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 409;
                    mes.message = "This Book Mode has been already exist.";
                }

                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<MessageResponseModel> UpdateBookMode(tblBaseBookEntityDto bookMode)
        {

            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblBookMode
                                          .Where(n => n.IntBookModeId == bookMode.Id && n.IsActive == true)
                                          .FirstOrDefaultAsync();

                if (res != null)
                {
                    bool exists = await _dbContext.TblBookMode.AnyAsync(n => n.StrBookModeName.ToLower().Trim() == bookMode.Name.ToLower().Trim() &&
                                                             n.IntBusinessUnitId == bookMode.BusinessUnitId && n.IsActive == true && n.IntBookModeId != bookMode.Id);

                    if (!exists)
                    {
                        res.StrBookModeName = bookMode.Name;
                        res.IntBusinessUnitId = bookMode.BusinessUnitId;
                        res.IntUpdatedBy = bookMode.UpdatedBy;
                        res.DteUpdatedDate = DateTime.Now;

                        _dbContext.TblBookMode.Update(res);
                        await _dbContext.SaveChangesAsync();

                        #region Log
                        TblBookModeLog log = new TblBookModeLog();

                        log.IntBookModeId = res.IntBookModeId;
                        log.StrBookModeName = res.StrBookModeName;
                        log.IntBusinessUnitId = res.IntBusinessUnitId;
                        log.IntUpdatedBy = res.IntUpdatedBy;
                        log.IntCreatedBy = res.IntCreatedBy;
                        log.DteUpdatedDate = res.DteUpdatedDate;
                        log.DteCreatedDate = res.DteCreatedDate;
                        log.IsActive = res.IsActive;

                        await _dbContext.TblBookModeLog.AddAsync(log);
                        await _dbContext.SaveChangesAsync();

                        #endregion

                        mes.success = true;
                        mes.statuscode = 200;
                        mes.message = "Book Mode updated successfully.";
                    }
                    else
                    {
                        mes.success = false;
                        mes.statuscode = 409;
                        mes.message = "This Book Mode already exists.";
                    }
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "This Book Mode does not exist.";
                }

                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<MessageResponseModel> DeleteBookMode(tblBaseBookEntityDto bookMode)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblBookMode.Where(n => n.IntBookModeId == bookMode.Id && n.IsActive == true).FirstOrDefaultAsync();

                if (res != null)
                {
                    res.IsActive = false;
                    res.IntUpdatedBy = bookMode.UpdatedBy;
                    res.DteUpdatedDate = DateTime.Now;

                    _dbContext.TblBookMode.Update(res);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    TblBookModeLog log = new TblBookModeLog();

                    log.IntBookModeId = res.IntBookModeId;
                    log.StrBookModeName = res.StrBookModeName;
                    log.IntBusinessUnitId = res.IntBusinessUnitId;
                    log.IntUpdatedBy = res.IntUpdatedBy;
                    log.IntCreatedBy = res.IntCreatedBy;
                    log.DteUpdatedDate = res.DteUpdatedDate;
                    log.DteCreatedDate = res.DteCreatedDate;
                    log.IsActive = res.IsActive;

                    await _dbContext.TblBookModeLog.AddAsync(log);
                    await _dbContext.SaveChangesAsync();

                    #endregion

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = "This Book Mode Deleted Successflly.";
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "This Book Mode not Deleted.";
                }
                return mes;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<List<tblBaseBookEntityDto>> GetBookModeList()
        {
            try
            {
                List<tblBaseBookEntityDto> bookModeList = new List<tblBaseBookEntityDto>();

                bookModeList = await (from e in _dbContext.TblBookMode
                                      where e.IsActive == true
                                      orderby e.IntBookModeId descending
                                      select new tblBaseBookEntityDto
                                      {
                                          Id = e.IntBookModeId,
                                          Name = e.StrBookModeName,
                                          BusinessUnitId = e.IntBusinessUnitId,
                                          BusinessUnitName = _dbContext.TblBusinessUnit.Where(n => n.IntBusinessUnitId == e.IntBusinessUnitId).Select(n => n.StrCompanyName).FirstOrDefault(),
                                      }).ToListAsync();
                return bookModeList;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<MessageResponseModel> CreateRnDSection(tblBaseBookEntityDto rndSection)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                bool etExists = await _dbContext.TblRnDsection.AnyAsync(n => n.StrRnDsectionName.ToLower().Trim() == rndSection.Name.ToLower().Trim() && n.IntBusinessUnitId == rndSection.BusinessUnitId && n.IsActive == true);

                if (!etExists)
                {
                    TblRnDsection e = new TblRnDsection();

                    e.StrRnDsectionName = rndSection.Name;
                    e.IntBusinessUnitId = rndSection.BusinessUnitId;
                    e.IntUpdatedBy = rndSection.UpdatedBy;
                    e.IntCreatedBy = rndSection.UpdatedBy;
                    e.DteUpdatedDate = DateTime.Now;
                    e.DteCreatedDate = DateTime.Now;
                    e.IsActive = true;
                    e.IntSectionId = rndSection.SectionId;

                    await _dbContext.TblRnDsection.AddAsync(e);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    TblRnDsectionLog log = new TblRnDsectionLog();

                    log.IntRnDsectionId = e.IntRnDsectionId;
                    log.StrRnDsectionName = e.StrRnDsectionName;
                    log.IntBusinessUnitId = e.IntBusinessUnitId;
                    log.IntUpdatedBy = e.IntUpdatedBy;
                    log.IntCreatedBy = e.IntCreatedBy;
                    log.DteUpdatedDate = e.DteUpdatedDate;
                    log.DteCreatedDate = e.DteCreatedDate;
                    log.IsActive = e.IsActive;
                    log.IntSectionId=e.IntSectionId;

                    await _dbContext.TblRnDsectionLog.AddAsync(log);
                    await _dbContext.SaveChangesAsync();
                    #endregion

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = "RnD Section Create Successflly.";
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 409;
                    mes.message = "An RnD Section with this name already exists in the same Business Unit.";
                }
                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<MessageResponseModel> UpdateRnDSection(tblBaseBookEntityDto rndSection)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblRnDsection.Where(n => n.IntRnDsectionId == rndSection.Id && n.IsActive == true).FirstOrDefaultAsync();

                if (res != null)
                {
                    bool exists = await _dbContext.TblRnDsection.AnyAsync(n => n.StrRnDsectionName.ToLower().Trim() == rndSection.Name.ToLower().Trim()
                                                                               && n.IsActive == true && n.IntBusinessUnitId == rndSection.BusinessUnitId && n.IntRnDsectionId != rndSection.Id);

                    if (!exists)
                    {
                        res.StrRnDsectionName = rndSection.Name;
                        res.IntBusinessUnitId = rndSection.BusinessUnitId;
                        res.IntSectionId = rndSection.SectionId;
                        res.IntUpdatedBy = rndSection.UpdatedBy;
                        res.DteUpdatedDate = DateTime.Now;

                        _dbContext.TblRnDsection.Update(res);
                        await _dbContext.SaveChangesAsync();

                        #region Log
                        TblRnDsectionLog log = new TblRnDsectionLog();

                        log.IntRnDsectionId = res.IntRnDsectionId;
                        log.StrRnDsectionName = res.StrRnDsectionName;
                        log.IntBusinessUnitId = res.IntBusinessUnitId;
                        log.IntSectionId = res.IntSectionId;
                        log.IntUpdatedBy = res.IntUpdatedBy;
                        log.IntCreatedBy = res.IntCreatedBy;
                        log.DteUpdatedDate = res.DteUpdatedDate;
                        log.DteCreatedDate = res.DteCreatedDate;
                        log.IsActive = res.IsActive;

                        await _dbContext.TblRnDsectionLog.AddAsync(log);
                        await _dbContext.SaveChangesAsync();

                        #endregion

                        mes.success = true;
                        mes.statuscode = 200;
                        mes.message = "RnD Section updated successfully.";
                    }
                    else
                    {
                        mes.success = false;
                        mes.statuscode = 409;
                        mes.message = "An RnD Section with this name already exists in the same Business Unit.";
                    }
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "This RnD Section does not exist.";
                }

                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<MessageResponseModel> DeleteRnDSection(tblBaseBookEntityDto rndSection)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblRnDsection.Where(n => n.IntRnDsectionId == rndSection.Id && n.IsActive == true).FirstOrDefaultAsync();
                if (res != null)
                {
                    res.IsActive = false;
                    res.IntUpdatedBy = rndSection.UpdatedBy;
                    res.DteUpdatedDate = DateTime.Now;

                    _dbContext.TblRnDsection.Update(res);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    TblRnDsectionLog log = new TblRnDsectionLog();

                    log.IntRnDsectionId = res.IntRnDsectionId;
                    log.StrRnDsectionName = res.StrRnDsectionName;
                    log.IntBusinessUnitId = res.IntBusinessUnitId;
                    log.IntUpdatedBy = res.IntUpdatedBy;
                    log.IntCreatedBy = res.IntCreatedBy;
                    log.DteUpdatedDate = res.DteUpdatedDate;
                    log.DteCreatedDate = res.DteCreatedDate;
                    log.IsActive = res.IsActive;

                    await _dbContext.TblRnDsectionLog.AddAsync(log);
                    await _dbContext.SaveChangesAsync();

                    #endregion

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = "This RnD Section Deleted Successflly.";
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "This RnD Section not Deleted.";
                }
                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<List<tblBaseBookEntityDto>> GetRnDSectionList()
        {
            try
            {
                List<tblBaseBookEntityDto> rndSectionList = new List<tblBaseBookEntityDto>();

                rndSectionList = await (from e in _dbContext.TblRnDsection
                                        join bu in _dbContext.TblBusinessUnit on e.IntBusinessUnitId equals bu.IntBusinessUnitId into buGroup
                                        from bu in buGroup.DefaultIfEmpty()
                                        //join s in _dbContext.TblSection on e.IntSectionId equals s.IntSectionId into sGroup
                                        //from s in sGroup.DefaultIfEmpty()
                                        where e.IsActive == true && bu.IsActive == true 
                                        orderby e.IntRnDsectionId descending
                                        select new tblBaseBookEntityDto
                                        {
                                            Id = e.IntRnDsectionId,
                                            Name = e.StrRnDsectionName,
                                            BusinessUnitId = e.IntBusinessUnitId,
                                            BusinessUnitName = _dbContext.TblBusinessUnit.Where(n => n.IntBusinessUnitId == e.IntBusinessUnitId).Select(n => n.StrCompanyName).FirstOrDefault(),
                                            SectionId = e.IntSectionId,
                                            SectionName = _dbContext.TblSection.Where(n => n.IntSectionId == e.IntSectionId).Select(n => n.StrSectionName).FirstOrDefault(),
                                        }).ToListAsync();
                return rndSectionList;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<MessageResponseModel> CreateBookCategory(tblBaseBookEntityDto bookCategory)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                bool etExists = await _dbContext.TblBookCategory.AnyAsync(n => n.StrBookCategoryName.ToLower().Trim() == bookCategory.Name.ToLower().Trim() && n.IntBusinessUnitId == bookCategory.BusinessUnitId && n.IsActive == true);

                if (!etExists)
                {
                    TblBookCategory e = new TblBookCategory();

                    e.StrBookCategoryName = bookCategory.Name;
                    e.IntBusinessUnitId = bookCategory.BusinessUnitId;
                    e.IntUpdatedBy = bookCategory.UpdatedBy;
                    e.IntCreatedBy = bookCategory.UpdatedBy;
                    e.DteUpdatedDate = DateTime.Now;
                    e.DteCreatedDate = DateTime.Now;
                    e.IsActive = true;

                    await _dbContext.TblBookCategory.AddAsync(e);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    TblBookCategoryLog log = new TblBookCategoryLog();

                    log.IntBookCategoryId = e.IntBookCategoryId;
                    log.StrBookCategoryName = e.StrBookCategoryName;
                    log.IntBusinessUnitId = e.IntBusinessUnitId;
                    log.IntUpdatedBy = e.IntUpdatedBy;
                    log.IntCreatedBy = e.IntCreatedBy;
                    log.DteUpdatedDate = e.DteUpdatedDate;
                    log.DteCreatedDate = e.DteCreatedDate;
                    log.IsActive = e.IsActive;

                    await _dbContext.TblBookCategoryLog.AddAsync(log);
                    await _dbContext.SaveChangesAsync();
                    #endregion

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = "Book Category Create Successflly.";
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 409;
                    mes.message = "An Book Category with this name already exists in the same Business Unit.";
                }
                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<MessageResponseModel> UpdateBookCategory(tblBaseBookEntityDto bookCategory)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblBookCategory.Where(n => n.IntBookCategoryId == bookCategory.Id && n.IsActive == true).FirstOrDefaultAsync();

                if (res != null)
                {
                    bool exists = await _dbContext.TblBookCategory.AnyAsync(n => n.StrBookCategoryName.ToLower().Trim() == bookCategory.Name.ToLower().Trim()
                                                                                 && n.IsActive == true && n.IntBusinessUnitId == bookCategory.BusinessUnitId && n.IntBookCategoryId != bookCategory.Id);

                    if (!exists)
                    {
                        res.StrBookCategoryName = bookCategory.Name;
                        res.IntBusinessUnitId = bookCategory.BusinessUnitId;
                        res.IntUpdatedBy = bookCategory.UpdatedBy;
                        res.DteUpdatedDate = DateTime.Now;

                        _dbContext.TblBookCategory.Update(res);
                        await _dbContext.SaveChangesAsync();

                        #region Log
                        TblBookCategoryLog log = new TblBookCategoryLog();

                        log.IntBookCategoryId = res.IntBookCategoryId;
                        log.StrBookCategoryName = res.StrBookCategoryName;
                        log.IntBusinessUnitId = res.IntBusinessUnitId;
                        log.IntUpdatedBy = res.IntUpdatedBy;
                        log.IntCreatedBy = res.IntCreatedBy;
                        log.DteUpdatedDate = res.DteUpdatedDate;
                        log.DteCreatedDate = res.DteCreatedDate;
                        log.IsActive = res.IsActive;

                        await _dbContext.TblBookCategoryLog.AddAsync(log);
                        await _dbContext.SaveChangesAsync();

                        #endregion

                        mes.success = true;
                        mes.statuscode = 200;
                        mes.message = "Book Category updated successfully.";
                    }
                    else
                    {
                        mes.success = false;
                        mes.statuscode = 409;
                        mes.message = "An Book Category with this name already exists in the same Business Unit.";
                    }
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "This Book Category does not exist.";
                }

                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<MessageResponseModel> DeleteBookCategory(tblBaseBookEntityDto bookCategory)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblBookCategory.Where(n => n.IntBookCategoryId == bookCategory.Id && n.IsActive == true).FirstOrDefaultAsync();
                if (res != null)
                {
                    res.IsActive = false;
                    res.IntUpdatedBy = bookCategory.UpdatedBy;
                    res.DteUpdatedDate = DateTime.Now;

                    _dbContext.TblBookCategory.Update(res);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    TblBookCategoryLog log = new TblBookCategoryLog();

                    log.IntBookCategoryId = res.IntBookCategoryId;
                    log.StrBookCategoryName = res.StrBookCategoryName;
                    log.IntBusinessUnitId = res.IntBusinessUnitId;
                    log.IntUpdatedBy = res.IntUpdatedBy;
                    log.IntCreatedBy = res.IntCreatedBy;
                    log.DteUpdatedDate = res.DteUpdatedDate;
                    log.DteCreatedDate = res.DteCreatedDate;
                    log.IsActive = res.IsActive;

                    await _dbContext.TblBookCategoryLog.AddAsync(log);
                    await _dbContext.SaveChangesAsync();

                    #endregion

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = "This Book Category Deleted Successflly.";
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "This Book Category not Deleted.";
                }
                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<List<tblBaseBookEntityDto>> GetBookCategoryList()
        {
            try
            {
                List<tblBaseBookEntityDto> bookCategoryList = new List<tblBaseBookEntityDto>();

                bookCategoryList = await (from e in _dbContext.TblBookCategory
                                          where e.IsActive == true
                                          orderby e.IntBookCategoryId descending
                                          select new tblBaseBookEntityDto
                                          {
                                              Id = e.IntBookCategoryId,
                                              Name = e.StrBookCategoryName,
                                              BusinessUnitId = e.IntBusinessUnitId,
                                              BusinessUnitName = _dbContext.TblBusinessUnit.Where(n => n.IntBusinessUnitId == e.IntBusinessUnitId).Select(n => n.StrCompanyName).FirstOrDefault(),
                                          }).ToListAsync();
                return bookCategoryList;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<MessageResponseModel> CreateBookClass(tblBaseBookEntityDto bookClass)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                bool etExists = await _dbContext.TblBookClass.AnyAsync(n => n.StrBookClassName.ToLower().Trim() == bookClass.Name.ToLower().Trim() && n.IntBusinessUnitId == bookClass.BusinessUnitId && n.IsActive == true);

                if (!etExists)
                {
                    TblBookClass e = new TblBookClass();

                    e.StrBookClassName = bookClass.Name;
                    e.IntBusinessUnitId = bookClass.BusinessUnitId;
                    e.IntUpdatedBy = bookClass.UpdatedBy;
                    e.IntCreatedBy = bookClass.UpdatedBy;
                    e.DteUpdatedDate = DateTime.Now;
                    e.DteCreatedDate = DateTime.Now;
                    e.IsActive = true;

                    await _dbContext.TblBookClass.AddAsync(e);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    TblBookClassLog log = new TblBookClassLog();

                    log.IntBookClassId = e.IntBookClassId;
                    log.StrBookClassName = e.StrBookClassName;
                    log.IntBusinessUnitId = e.IntBusinessUnitId;
                    log.IntUpdatedBy = e.IntUpdatedBy;
                    log.IntCreatedBy = e.IntCreatedBy;
                    log.DteUpdatedDate = e.DteUpdatedDate;
                    log.DteCreatedDate = e.DteCreatedDate;
                    log.IsActive = e.IsActive;

                    await _dbContext.TblBookClassLog.AddAsync(log);
                    await _dbContext.SaveChangesAsync();
                    #endregion

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = "Class Create Successflly.";
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 409;
                    mes.message = "An Class with this name already exists in the same Business Unit.";
                }
                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<MessageResponseModel> UpdateBookClass(tblBaseBookEntityDto bookClass)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblBookClass.Where(n => n.IntBookClassId == bookClass.Id && n.IsActive == true).FirstOrDefaultAsync();

                if (res != null)
                {
                    bool exists = await _dbContext.TblBookClass.AnyAsync(n => n.StrBookClassName.ToLower().Trim() == bookClass.Name.ToLower().Trim()
                                                                                                 && n.IsActive == true && n.IntBusinessUnitId == bookClass.BusinessUnitId && n.IntBookClassId != bookClass.Id);

                    if (!exists)
                    {
                        res.StrBookClassName = bookClass.Name;
                        res.IntBusinessUnitId = bookClass.BusinessUnitId;
                        res.IntUpdatedBy = bookClass.UpdatedBy;
                        res.DteUpdatedDate = DateTime.Now;

                        _dbContext.TblBookClass.Update(res);
                        await _dbContext.SaveChangesAsync();

                        #region Log
                        TblBookClassLog log = new TblBookClassLog();

                        log.IntBookClassId = res.IntBookClassId;
                        log.StrBookClassName = res.StrBookClassName;
                        log.IntBusinessUnitId = res.IntBusinessUnitId;
                        log.IntUpdatedBy = res.IntUpdatedBy;
                        log.IntCreatedBy = res.IntCreatedBy;
                        log.DteUpdatedDate = res.DteUpdatedDate;
                        log.DteCreatedDate = res.DteCreatedDate;
                        log.IsActive = res.IsActive;

                        await _dbContext.TblBookClassLog.AddAsync(log);
                        await _dbContext.SaveChangesAsync();

                        #endregion

                        mes.success = true;
                        mes.statuscode = 200;
                        mes.message = "Class updated successfully.";
                    }
                    else
                    {
                        mes.success = false;
                        mes.statuscode = 409;
                        mes.message = "An Class with this name already exists in the same Business Unit.";
                    }
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "This Class does not exist.";
                }

                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<MessageResponseModel> DeleteBookClass(tblBaseBookEntityDto bookClass)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblBookClass.Where(n => n.IntBookClassId == bookClass.Id && n.IsActive == true).FirstOrDefaultAsync();
                if (res != null)
                {
                    res.IsActive = false;
                    res.IntUpdatedBy = bookClass.UpdatedBy;
                    res.DteUpdatedDate = DateTime.Now;

                    _dbContext.TblBookClass.Update(res);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    TblBookClassLog log = new TblBookClassLog();

                    log.IntBookClassId = res.IntBookClassId;
                    log.StrBookClassName = res.StrBookClassName;
                    log.IntBusinessUnitId = res.IntBusinessUnitId;
                    log.IntUpdatedBy = res.IntUpdatedBy;
                    log.IntCreatedBy = res.IntCreatedBy;
                    log.DteUpdatedDate = res.DteUpdatedDate;
                    log.DteCreatedDate = res.DteCreatedDate;
                    log.IsActive = res.IsActive;

                    await _dbContext.TblBookClassLog.AddAsync(log);
                    await _dbContext.SaveChangesAsync();

                    #endregion

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = "This Class Deleted Successflly.";
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "This Class not Deleted.";
                }

                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<List<tblBaseBookEntityDto>> GetBookClassList()
        {
            try
            {
                List<tblBaseBookEntityDto> bookClassList = new List<tblBaseBookEntityDto>();

                bookClassList = await (from e in _dbContext.TblBookClass
                                       where e.IsActive == true
                                       orderby e.IntBookClassId descending
                                       select new tblBaseBookEntityDto
                                       {
                                           Id = e.IntBookClassId,
                                           Name = e.StrBookClassName,
                                           BusinessUnitId = e.IntBusinessUnitId,
                                           BusinessUnitName = _dbContext.TblBusinessUnit.Where(n => n.IntBusinessUnitId == e.IntBusinessUnitId).Select(n => n.StrCompanyName).FirstOrDefault(),
                                       }).ToListAsync();
                return bookClassList;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<MessageResponseModel> CreateBookType(tblBaseBookEntityDto bookType)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                bool btExists = await _dbContext.TblBookType.AnyAsync(n => n.StrBookTypeName.ToLower().Trim() == bookType.Name.ToLower().Trim() && n.IntBusinessUnitId == bookType.BusinessUnitId && n.IsActive == true);

                if (!btExists)
                {
                    TblBookType e = new TblBookType();

                    e.StrBookTypeName = bookType.Name;
                    e.IntBusinessUnitId = bookType.BusinessUnitId;
                    e.IntUpdatedBy = bookType.UpdatedBy;
                    e.IntCreatedBy = bookType.UpdatedBy;
                    e.DteUpdatedDate = DateTime.Now;
                    e.DteCreatedDate = DateTime.Now;
                    e.IsActive = true;

                    await _dbContext.TblBookType.AddAsync(e);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    TblBookTypeLog log = new TblBookTypeLog();

                    log.IntBookTypeId = e.IntBookTypeId;
                    log.StrBookTypeName = e.StrBookTypeName;
                    log.IntBusinessUnitId = e.IntBusinessUnitId;
                    log.IntUpdatedBy = e.IntUpdatedBy;
                    log.IntCreatedBy = e.IntCreatedBy;
                    log.DteUpdatedDate = e.DteUpdatedDate;
                    log.DteCreatedDate = e.DteCreatedDate;
                    log.IsActive = e.IsActive;

                    await _dbContext.TblBookTypeLog.AddAsync(log);
                    await _dbContext.SaveChangesAsync();
                    #endregion

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = "Book Type Create Successflly.";
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 409;
                    mes.message = "An Book Type with this name already exists in the same Business Unit.";
                }
                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<MessageResponseModel> UpdateBookType(tblBaseBookEntityDto bookType)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblBookType.Where(n => n.IntBookTypeId == bookType.Id && n.IsActive == true).FirstOrDefaultAsync();

                if (res != null)
                {
                    bool exists = await _dbContext.TblBookType.AnyAsync(n => n.StrBookTypeName.ToLower().Trim() == bookType.Name.ToLower().Trim()
                                                                        && n.IsActive == true && n.IntBusinessUnitId == bookType.BusinessUnitId && n.IntBookTypeId != bookType.Id);

                    if (!exists)
                    {
                        res.StrBookTypeName = bookType.Name;
                        res.IntBusinessUnitId = bookType.BusinessUnitId;
                        res.IntUpdatedBy = bookType.UpdatedBy;
                        res.DteUpdatedDate = DateTime.Now;

                        _dbContext.TblBookType.Update(res);
                        await _dbContext.SaveChangesAsync();

                        #region Log
                        TblBookTypeLog log = new TblBookTypeLog();

                        log.IntBookTypeId = res.IntBookTypeId;
                        log.StrBookTypeName = res.StrBookTypeName;
                        log.IntBusinessUnitId = res.IntBusinessUnitId;
                        log.IntUpdatedBy = res.IntUpdatedBy;
                        log.IntCreatedBy = res.IntCreatedBy;
                        log.DteUpdatedDate = res.DteUpdatedDate;
                        log.DteCreatedDate = res.DteCreatedDate;
                        log.IsActive = res.IsActive;

                        await _dbContext.TblBookTypeLog.AddAsync(log);
                        await _dbContext.SaveChangesAsync();

                        #endregion

                        mes.success = true;
                        mes.statuscode = 200;
                        mes.message = "Book Type updated successfully.";
                    }
                    else
                    {
                        mes.success = false;
                        mes.statuscode = 409;
                        mes.message = "An Book Type with this name already exists in the same Business Unit.";
                    }
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "This Book Type does not exist.";
                }
                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<MessageResponseModel> DeleteBookType(tblBaseBookEntityDto bookType)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblBookType.Where(n => n.IntBookTypeId == bookType.Id && n.IsActive == true).FirstOrDefaultAsync();

                if (res != null)
                {
                    res.IsActive = false;
                    res.IntUpdatedBy = bookType.UpdatedBy;
                    res.DteUpdatedDate = DateTime.Now;

                    _dbContext.TblBookType.Update(res);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    TblBookTypeLog log = new TblBookTypeLog();

                    log.IntBookTypeId = res.IntBookTypeId;
                    log.StrBookTypeName = res.StrBookTypeName;
                    log.IntBusinessUnitId = res.IntBusinessUnitId;
                    log.IntUpdatedBy = res.IntUpdatedBy;
                    log.IntCreatedBy = res.IntCreatedBy;
                    log.DteUpdatedDate = res.DteUpdatedDate;
                    log.DteCreatedDate = res.DteCreatedDate;
                    log.IsActive = res.IsActive;

                    await _dbContext.TblBookTypeLog.AddAsync(log);
                    await _dbContext.SaveChangesAsync();

                    #endregion

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = "This Book Type Deleted Successflly.";
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "This Book Type not Deleted.";
                }
                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<List<tblBaseBookEntityDto>> GetBookTypeList()
        {
            try
            {
                List<tblBaseBookEntityDto> bookTypeList = new List<tblBaseBookEntityDto>();

                bookTypeList = await (from e in _dbContext.TblBookType
                                      where e.IsActive == true
                                      orderby e.IntBookTypeId descending
                                      select new tblBaseBookEntityDto
                                      {
                                          Id = e.IntBookTypeId,
                                          Name = e.StrBookTypeName,
                                          BusinessUnitId = e.IntBusinessUnitId,
                                          BusinessUnitName = _dbContext.TblBusinessUnit.Where(n => n.IntBusinessUnitId == e.IntBusinessUnitId).Select(n => n.StrCompanyName).FirstOrDefault(),
                                      }).ToListAsync();
                return bookTypeList;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<MessageResponseModel> CreateBookGroup(tblBaseBookEntityDto bookGroup)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblBookGroup.AnyAsync(n => n.StrBookGroupName.ToLower().Trim() == bookGroup.Name.ToLower().Trim() && n.IntBusinessUnitId == bookGroup.BusinessUnitId && n.IsActive == true);
                if (!res)
                {
                    TblBookGroup e = new TblBookGroup();

                    e.StrBookGroupName = bookGroup.Name;
                    e.IntBusinessUnitId = bookGroup.BusinessUnitId;
                    e.IntUpdatedBy = bookGroup.UpdatedBy;
                    e.IntCreatedBy = bookGroup.UpdatedBy;
                    e.DteUpdatedDate = DateTime.Now;
                    e.DteCreatedDate = DateTime.Now;
                    e.IsActive = true;

                    await _dbContext.TblBookGroup.AddAsync(e);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    TblBookGroupLog log = new TblBookGroupLog();

                    log.IntBookGroupId = e.IntBookGroupId;
                    log.StrBookGroupName = e.StrBookGroupName;
                    log.IntBusinessUnitId = e.IntBusinessUnitId;
                    log.IntUpdatedBy = e.IntUpdatedBy;
                    log.IntCreatedBy = e.IntCreatedBy;
                    log.DteUpdatedDate = e.DteUpdatedDate;
                    log.DteCreatedDate = e.DteCreatedDate;
                    log.IsActive = e.IsActive;

                    await _dbContext.TblBookGroupLog.AddAsync(log);
                    await _dbContext.SaveChangesAsync();
                    #endregion

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = "Book Group Create Successflly.";
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 409;
                    mes.message = "An Book Group with this name already exists in the same Business Unit.";
                }

                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<MessageResponseModel> UpdateBookGroup(tblBaseBookEntityDto bookGroup)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblBookGroup.Where(n => n.IntBookGroupId == bookGroup.Id && n.IsActive == true).FirstOrDefaultAsync();

                if (res != null)
                {
                    bool exists = await _dbContext.TblBookGroup.AnyAsync(n => n.StrBookGroupName.ToLower().Trim() == bookGroup.Name.ToLower().Trim()
                                                                                           && n.IsActive == true && n.IntBusinessUnitId == bookGroup.BusinessUnitId && n.IntBookGroupId != bookGroup.Id);

                    if (!exists)
                    {
                        res.StrBookGroupName = bookGroup.Name;
                        res.IntBusinessUnitId = bookGroup.BusinessUnitId;
                        res.IntUpdatedBy = bookGroup.UpdatedBy;
                        res.DteUpdatedDate = DateTime.Now;

                        _dbContext.TblBookGroup.Update(res);
                        await _dbContext.SaveChangesAsync();

                        #region Log
                        TblBookGroupLog log = new TblBookGroupLog();

                        log.IntBookGroupId = res.IntBookGroupId;
                        log.StrBookGroupName = res.StrBookGroupName;
                        log.IntBusinessUnitId = res.IntBusinessUnitId;
                        log.IntUpdatedBy = res.IntUpdatedBy;
                        log.IntCreatedBy = res.IntCreatedBy;
                        log.DteUpdatedDate = res.DteUpdatedDate;
                        log.DteCreatedDate = res.DteCreatedDate;
                        log.IsActive = res.IsActive;

                        await _dbContext.TblBookGroupLog.AddAsync(log);
                        await _dbContext.SaveChangesAsync();

                        #endregion

                        mes.success = true;
                        mes.statuscode = 200;
                        mes.message = "Book Group updated successfully.";
                    }
                    else
                    {
                        mes.success = false;
                        mes.statuscode = 409;
                        mes.message = "An Book Group with this name already exists in the same Business Unit.";
                    }
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "This Book Group does not exist.";
                }

                return mes;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<MessageResponseModel> DeleteBookGroup(tblBaseBookEntityDto bookGroup)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblBookGroup.Where(n => n.IntBookGroupId == bookGroup.Id && n.IsActive == true).FirstOrDefaultAsync();

                if (res != null)
                {
                    res.IsActive = false;
                    res.IntUpdatedBy = bookGroup.UpdatedBy;
                    res.DteUpdatedDate = DateTime.Now;

                    _dbContext.TblBookGroup.Update(res);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    TblBookGroupLog log = new TblBookGroupLog();

                    log.IntBookGroupId = res.IntBookGroupId;
                    log.StrBookGroupName = res.StrBookGroupName;
                    log.IntBusinessUnitId = res.IntBusinessUnitId;
                    log.IntUpdatedBy = res.IntUpdatedBy;
                    log.IntCreatedBy = res.IntCreatedBy;
                    log.DteUpdatedDate = res.DteUpdatedDate;
                    log.DteCreatedDate = res.DteCreatedDate;
                    log.IsActive = res.IsActive;

                    await _dbContext.TblBookGroupLog.AddAsync(log);
                    await _dbContext.SaveChangesAsync();

                    #endregion

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = "This Book Group Deleted Successflly.";
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "This Book Group not Deleted.";
                }

                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<List<tblBaseBookEntityDto>> GetBookGroupList()
        {
            try
            {
                List<tblBaseBookEntityDto> bookGroupList = new List<tblBaseBookEntityDto>();

                bookGroupList = await (from e in _dbContext.TblBookGroup
                                       where e.IsActive == true
                                       orderby e.IntBookGroupId descending
                                       select new tblBaseBookEntityDto
                                       {
                                           Id = e.IntBookGroupId,
                                           Name = e.StrBookGroupName,
                                           BusinessUnitId = e.IntBusinessUnitId,
                                           BusinessUnitName = _dbContext.TblBusinessUnit.Where(n => n.IntBusinessUnitId == e.IntBusinessUnitId).Select(n => n.StrCompanyName).FirstOrDefault(),
                                       }).ToListAsync();
                return bookGroupList;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<MessageResponseModel> CreateBookSubject(tblBaseBookEntityDto bookSubject)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblSubject.AnyAsync(n => n.StrSubjectName.ToLower().Trim() == bookSubject.Name.ToLower().Trim() && n.IntBusinessUnitId == bookSubject.BusinessUnitId && n.IsActive == true);

                if (!res)
                {
                    TblSubject e = new TblSubject();

                    e.StrSubjectName = bookSubject.Name;
                    e.IntBusinessUnitId = bookSubject.BusinessUnitId;
                    e.IntUpdatedBy = bookSubject.UpdatedBy;
                    e.IntCreatedBy = bookSubject.UpdatedBy;
                    e.DteUpdatedDate = DateTime.Now;
                    e.DteCreatedDate = DateTime.Now;
                    e.IsActive = true;

                    await _dbContext.TblSubject.AddAsync(e);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    TblSubjectLog log = new TblSubjectLog();

                    log.IntSubjectId = e.IntSubjectId;
                    log.StrSubjectName = e.StrSubjectName;
                    log.IntBusinessUnitId = e.IntBusinessUnitId;
                    log.IntUpdatedBy = e.IntUpdatedBy;
                    log.IntCreatedBy = e.IntCreatedBy;
                    log.DteUpdatedDate = e.DteUpdatedDate;
                    log.DteCreatedDate = e.DteCreatedDate;
                    log.IsActive = e.IsActive;

                    await _dbContext.TblSubjectLog.AddAsync(log);
                    await _dbContext.SaveChangesAsync();
                    #endregion

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = "Book Subject Create Successflly.";

                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 409;
                    mes.message = "An Book Subject with this name already exists in the same Business Unit.";
                }

                return mes;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<MessageResponseModel> UpdateBookSubject(tblBaseBookEntityDto bookSubject)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblSubject.Where(n => n.IntSubjectId == bookSubject.Id && n.IsActive == true).FirstOrDefaultAsync();

                if (res != null)
                {
                    bool exists = await _dbContext.TblSubject.AnyAsync(n => n.StrSubjectName.ToLower().Trim() == bookSubject.Name.ToLower().Trim()
                                                                                                              && n.IsActive == true && n.IntBusinessUnitId == bookSubject.BusinessUnitId && n.IntSubjectId != bookSubject.Id);

                    if (!exists)
                    {
                        res.StrSubjectName = bookSubject.Name;
                        //res.IntBusinessUnitId = bookSubject.BusinessUnitId;
                        res.IntUpdatedBy = bookSubject.UpdatedBy;
                        res.DteUpdatedDate = DateTime.Now;

                        _dbContext.TblSubject.Update(res);
                        await _dbContext.SaveChangesAsync();

                        #region Log
                        TblSubjectLog log = new TblSubjectLog();

                        log.IntSubjectId = res.IntSubjectId;
                        log.StrSubjectName = res.StrSubjectName;
                        //log.IntBusinessUnitId = res.IntBusinessUnitId;
                        log.IntUpdatedBy = res.IntUpdatedBy;
                        log.IntCreatedBy = res.IntCreatedBy;
                        log.DteUpdatedDate = res.DteUpdatedDate;
                        log.DteCreatedDate = res.DteCreatedDate;
                        log.IsActive = res.IsActive;

                        await _dbContext.TblSubjectLog.AddAsync(log);
                        await _dbContext.SaveChangesAsync();

                        #endregion

                        mes.success = true;
                        mes.statuscode = 200;
                        mes.message = "Book Subject updated successfully.";
                    }
                    else
                    {
                        mes.success = false;
                        mes.statuscode = 409;
                        mes.message = "An Book Subject with this name already exists in the same Business Unit.";
                    }
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "This Book Subject does not exist.";
                }

                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<MessageResponseModel> DeleteBookSubject(tblBaseBookEntityDto bookSubject)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblSubject.Where(n => n.IntSubjectId == bookSubject.Id && n.IsActive == true).FirstOrDefaultAsync();

                if (res != null)
                {
                    res.IsActive = false;
                    res.IntUpdatedBy = bookSubject.UpdatedBy;
                    res.DteUpdatedDate = DateTime.Now;

                    _dbContext.TblSubject.Update(res);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    TblSubjectLog log = new TblSubjectLog();

                    log.IntSubjectId = res.IntSubjectId;
                    log.StrSubjectName = res.StrSubjectName;
                    log.IntBusinessUnitId = res.IntBusinessUnitId;
                    log.IntUpdatedBy = res.IntUpdatedBy;
                    log.IntCreatedBy = res.IntCreatedBy;
                    log.DteUpdatedDate = res.DteUpdatedDate;
                    log.DteCreatedDate = res.DteCreatedDate;
                    log.IsActive = res.IsActive;

                    await _dbContext.TblSubjectLog.AddAsync(log);
                    await _dbContext.SaveChangesAsync();

                    #endregion

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = "This Book Subject Deleted Successflly.";
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "This Book Subject not Deleted.";
                }

                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<List<tblBaseBookEntityDto>> GetBookSubjectList()
        {
            try
            {
                List<tblBaseBookEntityDto> bookSubjectList = new List<tblBaseBookEntityDto>();

                bookSubjectList = await (from e in _dbContext.TblSubject
                                         where e.IsActive == true
                                         orderby e.IntSubjectId descending
                                         select new tblBaseBookEntityDto
                                         {
                                             Id = e.IntSubjectId,
                                             Name = e.StrSubjectName,
                                             BusinessUnitId = e.IntBusinessUnitId,
                                             BusinessUnitName = _dbContext.TblBusinessUnit.Where(n => n.IntBusinessUnitId == e.IntBusinessUnitId).Select(n => n.StrCompanyName).FirstOrDefault(),
                                         }).ToListAsync();
                return bookSubjectList;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<MessageResponseModel> CreateBookPaper(tblBaseBookEntityDto paper)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                bool res = await _dbContext.TblPaper.AnyAsync(n => n.StrPaperName.ToLower().Trim() == paper.Name.ToLower().Trim() && n.IsActive == true);

                bool isCodeDuplicate = await _dbContext.TblPaper.AnyAsync(n => n.StrPaperCode.ToLower().Trim() == paper.Code.ToLower().Trim() && n.IsActive == true);

                if (!res && !isCodeDuplicate)
                {
                    TblPaper e = new TblPaper();

                    e.StrPaperName = paper.Name;
                    //e.IntBusinessUnitId = paper.BusinessUnitId;
                    e.StrPaperCode = paper.Code;
                    e.IntUpdatedBy = paper.UpdatedBy;
                    e.IntCreatedBy = paper.UpdatedBy;
                    e.DteUpdatedDate = DateTime.Now;
                    e.DteCreatedDate = DateTime.Now;
                    e.IsActive = true;

                    await _dbContext.TblPaper.AddAsync(e);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    TblPaperLog log = new TblPaperLog();

                    log.IntPaperId = e.IntPaperId;
                    log.StrPaperName = e.StrPaperName;
                    //log.IntBusinessUnitId = e.IntBusinessUnitId;
                    log.IntUpdatedBy = e.IntUpdatedBy;
                    log.IntCreatedBy = e.IntCreatedBy;
                    log.DteUpdatedDate = e.DteUpdatedDate;
                    log.DteCreatedDate = e.DteCreatedDate;
                    log.IsActive = e.IsActive;

                    await _dbContext.TblPaperLog.AddAsync(log);
                    await _dbContext.SaveChangesAsync();
                    #endregion

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = "Paper Create Successflly.";

                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 409;
                    mes.message = res && isCodeDuplicate
                        ? "A Paper with this name and code already exists."
                        : res
                        ? "A Paper with this name already exists."
                        : "A Paper with this code already exists.";
                }

                return mes;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<MessageResponseModel> UpdateBookPaper(tblBaseBookEntityDto paper)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblPaper.Where(n => n.IntPaperId == paper.Id && n.IsActive == true).FirstOrDefaultAsync();

                if (res != null)
                {
                    bool exists = await _dbContext.TblPaper.AnyAsync(n => n.StrPaperName.ToLower().Trim() == paper.Name.ToLower().Trim() && n.IntPaperId != paper.Id && n.IsActive == true);

                    bool isCodeDuplicate = await _dbContext.TblPaper.AnyAsync(n => n.StrPaperCode.ToLower().Trim() == paper.Code.ToLower().Trim() && n.IntPaperId != paper.Id && n.IsActive == true);

                    if (!exists && !isCodeDuplicate)
                    {
                        res.StrPaperName = paper.Name;
                        //res.IntBusinessUnitId = paper.BusinessUnitId;
                        res.StrPaperCode = paper.Code;
                        res.IntUpdatedBy = paper.UpdatedBy;
                        res.DteUpdatedDate = DateTime.Now;

                        _dbContext.TblPaper.Update(res);
                        await _dbContext.SaveChangesAsync();

                        #region Log
                        TblPaperLog log = new TblPaperLog();

                        log.IntPaperId = res.IntPaperId;
                        log.StrPaperName = res.StrPaperName;
                        log.StrPaperCode = res.StrPaperCode;
                        //log.IntBusinessUnitId = res.IntBusinessUnitId;
                        log.IntUpdatedBy = res.IntUpdatedBy;
                        log.IntCreatedBy = res.IntCreatedBy;
                        log.DteUpdatedDate = res.DteUpdatedDate;
                        log.DteCreatedDate = res.DteCreatedDate;
                        log.IsActive = res.IsActive;

                        await _dbContext.TblPaperLog.AddAsync(log);
                        await _dbContext.SaveChangesAsync();

                        #endregion

                        mes.success = true;
                        mes.statuscode = 200;
                        mes.message = "Paper updated successfully.";
                    }
                    else
                    {
                        mes.success = false;
                        mes.statuscode = 409;
                        mes.message = exists && isCodeDuplicate
                            ? "A Paper with this name and code already exists."
                            : exists
                            ? "A Paper with this name already exists."
                            : "A Paper with this code already exists.";
                    }
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "This Paper does not exist.";
                }

                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<MessageResponseModel> DeleteBookPaper(tblBaseBookEntityDto paper)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblPaper.Where(n => n.IntPaperId == paper.Id && n.IsActive == true).FirstOrDefaultAsync();

                if (res != null)
                {
                    res.IsActive = false;
                    res.IntUpdatedBy = paper.UpdatedBy;
                    res.DteUpdatedDate = DateTime.Now;

                    _dbContext.TblPaper.Update(res);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    TblPaperLog log = new TblPaperLog();

                    log.IntPaperId = res.IntPaperId;
                    log.StrPaperName = res.StrPaperName;
                    //log.IntBusinessUnitId = res.IntBusinessUnitId;
                    log.IntUpdatedBy = res.IntUpdatedBy;
                    log.IntCreatedBy = res.IntCreatedBy;
                    log.DteUpdatedDate = res.DteUpdatedDate;
                    log.DteCreatedDate = res.DteCreatedDate;
                    log.IsActive = res.IsActive;

                    await _dbContext.TblPaperLog.AddAsync(log);
                    await _dbContext.SaveChangesAsync();

                    #endregion

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = "This Paper Deleted Successflly.";
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "This Paper not Deleted.";
                }

                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<List<tblBaseBookEntityDto>> GetBookPaperList()
        {
            try
            {
                List<tblBaseBookEntityDto> paperList = new List<tblBaseBookEntityDto>();

                paperList = await (from e in _dbContext.TblPaper
                                   where e.IsActive == true
                                   orderby e.IntPaperId descending
                                   select new tblBaseBookEntityDto
                                   {
                                       Id = e.IntPaperId,
                                       Name = e.StrPaperName,
                                       Code = e.StrPaperCode,
                                       //BusinessUnitId = e.IntBusinessUnitId,
                                       //BusinessUnitName = _dbContext.TblBusinessUnit.Where(n => n.IntBusinessUnitId == e.IntBusinessUnitId).Select(n => n.StrCompanyName).FirstOrDefault(),
                                   }).ToListAsync();
                return paperList;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<MessageResponseModel> CreateBookVolume(tblBaseBookEntityDto volume)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                bool res = await _dbContext.TblVolume.AnyAsync(n => n.StrVolumeName.ToLower().Trim() == volume.Name.ToLower().Trim() && n.IsActive == true);

                bool isCodeDuplicate = await _dbContext.TblVolume.AnyAsync(n => n.StrVolumeCode.ToLower().Trim() == volume.Code.ToLower().Trim() && n.IsActive == true);

                if (!res && !isCodeDuplicate)
                {
                    TblVolume e = new TblVolume();

                    e.StrVolumeName = volume.Name;
                    //e.IntBusinessUnitId = volume.BusinessUnitId;
                    e.StrVolumeCode = volume.Code;
                    e.IntUpdatedBy = volume.UpdatedBy;
                    e.IntCreatedBy = volume.UpdatedBy;
                    e.DteUpdatedDate = DateTime.Now;
                    e.DteCreatedDate = DateTime.Now;
                    e.IsActive = true;

                    await _dbContext.TblVolume.AddAsync(e);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    TblVolumeLog log = new TblVolumeLog();

                    log.IntVolumeId = e.IntVolumeId;
                    log.StrVolumeName = e.StrVolumeName;
                    //log.IntBusinessUnitId = e.IntBusinessUnitId;
                    log.StrVolumeCode = e.StrVolumeCode;
                    log.IntUpdatedBy = e.IntUpdatedBy;
                    log.IntCreatedBy = e.IntCreatedBy;
                    log.DteUpdatedDate = e.DteUpdatedDate;
                    log.DteCreatedDate = e.DteCreatedDate;
                    log.IsActive = e.IsActive;

                    await _dbContext.TblVolumeLog.AddAsync(log);
                    await _dbContext.SaveChangesAsync();
                    #endregion

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = "Volume Create Successflly.";

                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 409;
                    mes.message = res && isCodeDuplicate
                        ? "A Volume with this name and code already exists."
                        : res
                        ? "A Volume with this name already exists."
                        : "A Volume with this code already exists.";
                }

                return mes;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<MessageResponseModel> UpdateBookVolume(tblBaseBookEntityDto volume)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblVolume.Where(n => n.IntVolumeId == volume.Id && n.IsActive == true).FirstOrDefaultAsync();

                if (res != null)
                {
                    bool exists = await _dbContext.TblVolume.AnyAsync(n => n.StrVolumeName.ToLower().Trim() == volume.Name.ToLower().Trim() && n.IntVolumeId != volume.Id && n.IsActive == true);

                    bool isCodeDuplicate = await _dbContext.TblVolume.AnyAsync(n => n.StrVolumeCode.ToLower().Trim() == volume.Code.ToLower().Trim() && n.IntVolumeId != volume.Id && n.IsActive == true);

                    if (!exists && !isCodeDuplicate)
                    {
                        res.StrVolumeName = volume.Name;
                        //res.IntBusinessUnitId = volume.BusinessUnitId;
                        res.StrVolumeCode = volume.Code;
                        res.IntUpdatedBy = volume.UpdatedBy;
                        res.DteUpdatedDate = DateTime.Now;

                        _dbContext.TblVolume.Update(res);
                        await _dbContext.SaveChangesAsync();

                        #region Log
                        TblVolumeLog log = new TblVolumeLog();

                        log.IntVolumeId = res.IntVolumeId;
                        log.StrVolumeName = res.StrVolumeName;
                        //log.IntBusinessUnitId = res.IntBusinessUnitId;
                        log.IntUpdatedBy = res.IntUpdatedBy;
                        log.IntCreatedBy = res.IntCreatedBy;
                        log.DteUpdatedDate = res.DteUpdatedDate;
                        log.DteCreatedDate = res.DteCreatedDate;
                        log.IsActive = res.IsActive;

                        await _dbContext.TblVolumeLog.AddAsync(log);
                        await _dbContext.SaveChangesAsync();

                        #endregion

                        mes.success = true;
                        mes.statuscode = 200;
                        mes.message = "Volume updated successfully.";
                    }
                    else
                    {
                        mes.success = false;
                        mes.statuscode = 409;
                        mes.message = exists && isCodeDuplicate
                            ? "A Volume with this name and code already exists."
                            : exists
                            ? "A Volume with this name already exists."
                            : "A Volume with this code already exists.";
                    }
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "This Volume does not exist.";
                }
                return mes;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<MessageResponseModel> DeleteBookVolume(tblBaseBookEntityDto volume)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblVolume.Where(n => n.IntVolumeId == volume.Id && n.IsActive == true).FirstOrDefaultAsync();

                if (res != null)
                {
                    res.IsActive = false;
                    res.IntUpdatedBy = volume.UpdatedBy;
                    res.DteUpdatedDate = DateTime.Now;

                    _dbContext.TblVolume.Update(res);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    TblVolumeLog log = new TblVolumeLog();

                    log.IntVolumeId = res.IntVolumeId;
                    log.StrVolumeName = res.StrVolumeName;
                    //log.IntBusinessUnitId = res.IntBusinessUnitId;
                    log.IntUpdatedBy = res.IntUpdatedBy;
                    log.IntCreatedBy = res.IntCreatedBy;
                    log.DteUpdatedDate = res.DteUpdatedDate;
                    log.DteCreatedDate = res.DteCreatedDate;
                    log.IsActive = res.IsActive;

                    await _dbContext.TblVolumeLog.AddAsync(log);
                    await _dbContext.SaveChangesAsync();

                    #endregion

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = "This Volume Deleted Successflly.";
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "This Volume not Deleted.";
                }

                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<List<tblBaseBookEntityDto>> GetBookVolumeList()
        {
            try
            {
                List<tblBaseBookEntityDto> volumeList = new List<tblBaseBookEntityDto>();

                volumeList = await (from e in _dbContext.TblVolume
                                    where e.IsActive == true
                                    orderby e.IntVolumeId descending
                                    select new tblBaseBookEntityDto
                                    {
                                        Id = e.IntVolumeId,
                                        Name = e.StrVolumeName,
                                        Code = e.StrVolumeCode,
                                        //BusinessUnitId = e.IntBusinessUnitId,
                                        //BusinessUnitName = _dbContext.TblBusinessUnit.Where(n => n.IntBusinessUnitId == e.IntBusinessUnitId).Select(n => n.StrCompanyName).FirstOrDefault(),
                                    }).ToListAsync();
                return volumeList;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<MessageResponseModel> CreateBookPart(tblBaseBookEntityDto bookPart)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                bool isNameDuplicate = await _dbContext.TblPart.AnyAsync(n => n.StrPartName.ToLower().Trim() == bookPart.Name.ToLower().Trim() && n.IsActive == true);

                bool isCodeDuplicate = await _dbContext.TblPart.AnyAsync(n => n.StrPartCode.ToLower().Trim() == bookPart.Code.ToLower().Trim() && n.IsActive == true);

                if (!isNameDuplicate && !isCodeDuplicate)
                {
                    TblPart e = new TblPart
                    {
                        StrPartName = bookPart.Name,
                        IntBusinessUnitId = bookPart.BusinessUnitId,
                        StrPartCode = bookPart.Code,
                        IntUpdatedBy = bookPart.UpdatedBy,
                        IntCreatedBy = bookPart.UpdatedBy,
                        DteUpdatedDate = DateTime.Now,
                        DteCreatedDate = DateTime.Now,
                        IsActive = true
                    };

                    await _dbContext.TblPart.AddAsync(e);
                    await _dbContext.SaveChangesAsync();

                    #region
                    TblPartLog log = new TblPartLog
                    {
                        IntPartId = e.IntPartId,
                        StrPartName = e.StrPartName,
                        IntBusinessUnitId = e.IntBusinessUnitId,
                        StrPartCode = e.StrPartCode,
                        IntUpdatedBy = e.IntUpdatedBy,
                        IntCreatedBy = e.IntCreatedBy,
                        DteUpdatedDate = e.DteUpdatedDate,
                        DteCreatedDate = e.DteCreatedDate,
                        IsActive = e.IsActive
                    };

                    await _dbContext.TblPartLog.AddAsync(log);
                    await _dbContext.SaveChangesAsync();

                    #endregion

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = "Part created successfully.";
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 409;
                    mes.message = isNameDuplicate && isCodeDuplicate
                        ? "A Part with this name and code already exists."
                        : isNameDuplicate
                        ? "A Part with this name already exists."
                        : "A Part with this code already exists.";
                }

                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while creating the part: " + ex.Message);
            }
        }
        public async Task<MessageResponseModel> UpdateBookPart(tblBaseBookEntityDto bookPart)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblPart.Where(n => n.IntPartId == bookPart.Id && n.IsActive == true).FirstOrDefaultAsync();
                if (res != null)
                {
                    bool exists = await _dbContext.TblPart.AnyAsync(n => n.StrPartName.ToLower().Trim() == bookPart.Name.ToLower().Trim() && n.IntPartId != bookPart.Id && n.IsActive == true);

                    bool isCodeDuplicate = await _dbContext.TblPart.AnyAsync(n => n.StrPartCode.ToLower().Trim() == bookPart.Code.ToLower().Trim() && n.IntPartId != bookPart.Id && n.IsActive == true);

                    if (!exists && !isCodeDuplicate)
                    {
                        res.StrPartName = bookPart.Name;
                        //res.IntBusinessUnitId = bookPart.BusinessUnitId;
                        res.StrPartCode = bookPart.Code;
                        res.IntUpdatedBy = bookPart.UpdatedBy;
                        res.DteUpdatedDate = DateTime.Now;

                        _dbContext.TblPart.Update(res);
                        await _dbContext.SaveChangesAsync();

                        #region Log
                        TblPartLog log = new TblPartLog();

                        log.IntPartId = res.IntPartId;
                        log.StrPartName = res.StrPartName;
                        //log.IntBusinessUnitId = res.IntBusinessUnitId;
                        log.StrPartCode = res.StrPartCode;
                        log.IntUpdatedBy = res.IntUpdatedBy;
                        log.IntCreatedBy = res.IntCreatedBy;
                        log.DteUpdatedDate = res.DteUpdatedDate;
                        log.DteCreatedDate = res.DteCreatedDate;
                        log.IsActive = res.IsActive;

                        await _dbContext.TblPartLog.AddAsync(log);
                        await _dbContext.SaveChangesAsync();

                        #endregion

                        mes.success = true;
                        mes.statuscode = 200;
                        mes.message = "Part updated successfully.";

                    }
                    else
                    {
                        mes.success = false;
                        mes.statuscode = 409;
                        mes.message = exists && isCodeDuplicate
                            ? "A Part with this name and code already exists."
                            : exists
                            ? "A Part with this name already exists."
                            : "A Part with this code already exists.";
                    }
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "This Part does not exist.";
                }
                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<MessageResponseModel> DeleteBookPart(tblBaseBookEntityDto bookPart)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblPart.Where(n => n.IntPartId == bookPart.Id && n.IsActive == true).FirstOrDefaultAsync();

                if (res != null)
                {
                    res.IsActive = false;
                    res.IntUpdatedBy = bookPart.UpdatedBy;
                    res.DteUpdatedDate = DateTime.Now;

                    _dbContext.TblPart.Update(res);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    TblPartLog log = new TblPartLog();

                    log.IntPartId = res.IntPartId;
                    log.StrPartName = res.StrPartName;
                    //log.IntBusinessUnitId = res.IntBusinessUnitId;
                    log.IntUpdatedBy = res.IntUpdatedBy;
                    log.IntCreatedBy = res.IntCreatedBy;
                    log.DteUpdatedDate = res.DteUpdatedDate;
                    log.DteCreatedDate = res.DteCreatedDate;
                    log.IsActive = res.IsActive;

                    await _dbContext.TblPartLog.AddAsync(log);
                    await _dbContext.SaveChangesAsync();

                    #endregion

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = "This Part Deleted Successflly.";
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "This Part not Deleted.";
                }

                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<List<tblBaseBookEntityDto>> GetBookPartList()
        {
            try
            {
                List<tblBaseBookEntityDto> partList = new List<tblBaseBookEntityDto>();

                partList = await (from e in _dbContext.TblPart
                                  where e.IsActive == true
                                  orderby e.IntPartId descending
                                  select new tblBaseBookEntityDto
                                  {
                                      Id = e.IntPartId,
                                      Name = e.StrPartName,
                                      Code = e.StrPartCode,
                                      //BusinessUnitId = e.IntBusinessUnitId,
                                      //BusinessUnitName = _dbContext.TblBusinessUnit.Where(n => n.IntBusinessUnitId == e.IntBusinessUnitId).Select(n => n.StrCompanyName).FirstOrDefault(),
                                  }).ToListAsync();
                return partList;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<MessageResponseModel> CreateBonusCategory(tblBaseBookEntityDto bonus)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                bool res = await _dbContext.TblBonusCategory.AnyAsync(n => n.StrBonusCategoryName.ToLower().Trim() == bonus.Name.ToLower().Trim() && n.IntBusinessUnitId == bonus.BusinessUnitId && n.IsActive == true);
                if (!res)
                {
                    TblBonusCategory e = new TblBonusCategory();

                    e.StrBonusCategoryName = bonus.Name;
                    e.IntBusinessUnitId = bonus.BusinessUnitId;
                    e.IntUpdatedBy = bonus.UpdatedBy;
                    e.IntCreatedBy = bonus.UpdatedBy;
                    e.DteUpdatedDate = DateTime.Now;
                    e.DteCreatedDate = DateTime.Now;
                    e.IsActive = true;

                    await _dbContext.TblBonusCategory.AddAsync(e);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    TblBonusCategoryLog log = new TblBonusCategoryLog();

                    log.IntBonusCategoryId = e.IntBonusCategoryId;
                    log.StrBonusCategoryName = e.StrBonusCategoryName;
                    log.IntBusinessUnitId = e.IntBusinessUnitId;
                    log.IntUpdatedBy = e.IntUpdatedBy;
                    log.IntCreatedBy = e.IntCreatedBy;
                    log.DteUpdatedDate = e.DteUpdatedDate;
                    log.DteCreatedDate = e.DteCreatedDate;
                    log.IsActive = e.IsActive;

                    await _dbContext.TblBonusCategoryLog.AddAsync(log);
                    await _dbContext.SaveChangesAsync();
                    #endregion

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = "Bonus Category Create Successflly.";
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 409;
                    mes.message = "An Bonus Category with this name already exists in the same Business Unit.";
                }

                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<MessageResponseModel> UpdateBonusCategory(tblBaseBookEntityDto bonus)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblBonusCategory.Where(n => n.IntBonusCategoryId == bonus.Id && n.IsActive == true).FirstOrDefaultAsync();
                if (res != null)
                {
                    bool exists = await _dbContext.TblBonusCategory.AnyAsync(n => n.StrBonusCategoryName.ToLower().Trim() == bonus.Name.ToLower().Trim() && n.IsActive == true && n.IntBusinessUnitId == bonus.BusinessUnitId && n.IntBonusCategoryId != bonus.Id);

                    if (!exists)
                    {
                        res.StrBonusCategoryName = bonus.Name;
                        res.IntBusinessUnitId = bonus.BusinessUnitId;
                        res.IntUpdatedBy = bonus.UpdatedBy;
                        res.DteUpdatedDate = DateTime.Now;

                        _dbContext.TblBonusCategory.Update(res);
                        await _dbContext.SaveChangesAsync();

                        #region Log
                        TblBonusCategoryLog log = new TblBonusCategoryLog();

                        log.IntBonusCategoryId = res.IntBonusCategoryId;
                        log.StrBonusCategoryName = res.StrBonusCategoryName;
                        log.IntBusinessUnitId = res.IntBusinessUnitId;
                        log.IntUpdatedBy = res.IntUpdatedBy;
                        log.IntCreatedBy = res.IntCreatedBy;
                        log.DteUpdatedDate = res.DteUpdatedDate;
                        log.DteCreatedDate = res.DteCreatedDate;
                        log.IsActive = res.IsActive;

                        await _dbContext.TblBonusCategoryLog.AddAsync(log);
                        await _dbContext.SaveChangesAsync();

                        #endregion

                        mes.success = true;
                        mes.statuscode = 200;
                        mes.message = "Bonus Category updated successfully.";
                    }
                    else
                    {
                        mes.success = false;
                        mes.statuscode = 409;
                        mes.message = "This Bonus Category already exists.";
                    }
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "An Bonus Category with this name already exists in the same Business Unit.";
                }
                return mes;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<MessageResponseModel> DeleteBonusCategory(tblBaseBookEntityDto bonus)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblBonusCategory.Where(n => n.IntBonusCategoryId == bonus.Id && n.IsActive == true).FirstOrDefaultAsync();

                if (res != null)
                {
                    res.IsActive = false;
                    res.IntUpdatedBy = bonus.UpdatedBy;
                    res.DteUpdatedDate = DateTime.Now;

                    _dbContext.TblBonusCategory.Update(res);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    TblBonusCategoryLog log = new TblBonusCategoryLog();

                    log.IntBonusCategoryId = res.IntBonusCategoryId;
                    log.StrBonusCategoryName = res.StrBonusCategoryName;
                    log.IntBusinessUnitId = res.IntBusinessUnitId;
                    log.IntUpdatedBy = res.IntUpdatedBy;
                    log.IntCreatedBy = res.IntCreatedBy;
                    log.DteUpdatedDate = res.DteUpdatedDate;
                    log.DteCreatedDate = res.DteCreatedDate;
                    log.IsActive = res.IsActive;

                    await _dbContext.TblBonusCategoryLog.AddAsync(log);
                    await _dbContext.SaveChangesAsync();

                    #endregion

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = "This Bonus Category Deleted Successflly.";
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "This Bonus Category not Deleted.";
                }

                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<List<tblBaseBookEntityDto>> GetBonusCategoryList()
        {
            try
            {
                List<tblBaseBookEntityDto> bonusList = new List<tblBaseBookEntityDto>();

                bonusList = await (from e in _dbContext.TblBonusCategory
                                   where e.IsActive == true
                                   orderby e.IntBonusCategoryId descending
                                   select new tblBaseBookEntityDto
                                   {
                                       Id = e.IntBonusCategoryId,
                                       Name = e.StrBonusCategoryName,
                                       BusinessUnitId = e.IntBusinessUnitId,
                                       BusinessUnitName = _dbContext.TblBusinessUnit.Where(n => n.IntBusinessUnitId == e.IntBusinessUnitId).Select(n => n.StrCompanyName).FirstOrDefault(),
                                   }).ToListAsync();
                return bonusList;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<MessageResponseModel> CreateProjectSeries(tblBaseBookEntityDto projectSeries)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblProjectSeries.AnyAsync(n => n.StrProjectSeriesName.ToLower().Trim() == projectSeries.Name.ToLower().Trim() && n.IntBusinessUnitId == projectSeries.BusinessUnitId && n.IsActive == true);

                if (!res)
                {
                    TblProjectSeries e = new TblProjectSeries();

                    e.StrProjectSeriesName = projectSeries.Name;
                    e.IntBusinessUnitId = projectSeries.BusinessUnitId;
                    e.IntUpdatedBy = projectSeries.UpdatedBy;
                    e.IntCreatedBy = projectSeries.UpdatedBy;
                    e.DteUpdatedDate = DateTime.Now;
                    e.DteCreatedDate = DateTime.Now;
                    e.IsActive = true;

                    await _dbContext.TblProjectSeries.AddAsync(e);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    TblProjectSeriesLog log = new TblProjectSeriesLog();

                    log.IntProjectSeriesId = e.IntProjectSeriesId;
                    log.StrProjectSeriesName = e.StrProjectSeriesName;
                    log.IntBusinessUnitId = e.IntBusinessUnitId;
                    log.IntUpdatedBy = e.IntUpdatedBy;
                    log.IntCreatedBy = e.IntCreatedBy;
                    log.DteUpdatedDate = e.DteUpdatedDate;
                    log.DteCreatedDate = e.DteCreatedDate;
                    log.IsActive = e.IsActive;

                    await _dbContext.TblProjectSeriesLog.AddAsync(log);
                    await _dbContext.SaveChangesAsync();
                    #endregion

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = "Project Series Create Successflly.";

                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 409;
                    mes.message = "An Project Series with this name already exists in the same Business Unit.";
                }
                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<MessageResponseModel> UpdateProjectSeries(tblBaseBookEntityDto projectSeries)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblProjectSeries.Where(n => n.IntProjectSeriesId == projectSeries.Id && n.IsActive == true).FirstOrDefaultAsync();
                if (res != null)
                {
                    bool exists = await _dbContext.TblProjectSeries.AnyAsync(n => n.StrProjectSeriesName.ToLower().Trim() == projectSeries.Name.ToLower().Trim() && n.IsActive == true && n.IntBusinessUnitId == projectSeries.BusinessUnitId && n.IntProjectSeriesId != projectSeries.Id);

                    if (!exists)
                    {
                        res.StrProjectSeriesName = projectSeries.Name;
                        res.IntBusinessUnitId = projectSeries.BusinessUnitId;
                        res.IntUpdatedBy = projectSeries.UpdatedBy;
                        res.DteUpdatedDate = DateTime.Now;

                        _dbContext.TblProjectSeries.Update(res);
                        await _dbContext.SaveChangesAsync();

                        #region Log
                        TblProjectSeriesLog log = new TblProjectSeriesLog();

                        log.IntProjectSeriesId = res.IntProjectSeriesId;
                        log.StrProjectSeriesName = res.StrProjectSeriesName;
                        log.IntBusinessUnitId = res.IntBusinessUnitId;
                        log.IntUpdatedBy = res.IntUpdatedBy;
                        log.IntCreatedBy = res.IntCreatedBy;
                        log.DteUpdatedDate = res.DteUpdatedDate;
                        log.DteCreatedDate = res.DteCreatedDate;
                        log.IsActive = res.IsActive;

                        await _dbContext.TblProjectSeriesLog.AddAsync(log);
                        await _dbContext.SaveChangesAsync();

                        #endregion

                        mes.success = true;
                        mes.statuscode = 200;
                        mes.message = "Project Series updated successfully.";
                    }
                    else
                    {
                        mes.success = false;
                        mes.statuscode = 409;
                        mes.message = "This Project Series already exists.";
                    }
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "An Project Series with this name already exists in the same Business Unit.";
                }
                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<MessageResponseModel> DeleteProjectSeries(tblBaseBookEntityDto projectSeries)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblProjectSeries.Where(n => n.IntProjectSeriesId == projectSeries.Id && n.IsActive == true).FirstOrDefaultAsync();

                if (res != null)
                {
                    res.IsActive = false;
                    res.IntUpdatedBy = projectSeries.UpdatedBy;
                    res.DteUpdatedDate = DateTime.Now;

                    _dbContext.TblProjectSeries.Update(res);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    TblProjectSeriesLog log = new TblProjectSeriesLog();

                    log.IntProjectSeriesId = res.IntProjectSeriesId;
                    log.StrProjectSeriesName = res.StrProjectSeriesName;
                    log.IntBusinessUnitId = res.IntBusinessUnitId;
                    log.IntUpdatedBy = res.IntUpdatedBy;
                    log.IntCreatedBy = res.IntCreatedBy;
                    log.DteUpdatedDate = res.DteUpdatedDate;
                    log.DteCreatedDate = res.DteCreatedDate;
                    log.IsActive = res.IsActive;

                    await _dbContext.TblProjectSeriesLog.AddAsync(log);
                    await _dbContext.SaveChangesAsync();

                    #endregion

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = "This Project Series Deleted Successflly.";
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "This Project Series not Deleted.";
                }

                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<List<tblBaseBookEntityDto>> GetProjectSeriesList()
        {
            try
            {
                List<tblBaseBookEntityDto> projectSeriesList = new List<tblBaseBookEntityDto>();

                projectSeriesList = await (from e in _dbContext.TblProjectSeries
                                           where e.IsActive == true
                                           orderby e.IntProjectSeriesId descending
                                           select new tblBaseBookEntityDto
                                           {
                                               Id = e.IntProjectSeriesId,
                                               Name = e.StrProjectSeriesName,
                                               BusinessUnitId = e.IntBusinessUnitId,
                                               BusinessUnitName = _dbContext.TblBusinessUnit.Where(n => n.IntBusinessUnitId == e.IntBusinessUnitId).Select(n => n.StrCompanyName).FirstOrDefault(),
                                           }).ToListAsync();
                return projectSeriesList;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        //=========================================================================================
      /*  public async Task<MessageResponseModel> CreateBookPlanTask(tblBaseBookEntityDto projectSeries)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblProjectSeries.AnyAsync(n => n.StrProjectSeriesName.ToLower().Trim() == projectSeries.Name.ToLower().Trim() && n.IntBusinessUnitId == projectSeries.BusinessUnitId && n.IsActive == true);

                if (!res)
                {
                    TblProjectSeries e = new TblProjectSeries();

                    e.StrProjectSeriesName = projectSeries.Name;
                    e.IntBusinessUnitId = projectSeries.BusinessUnitId;
                    e.IntUpdatedBy = projectSeries.UpdatedBy;
                    e.IntCreatedBy = projectSeries.UpdatedBy;
                    e.DteUpdatedDate = DateTime.Now;
                    e.DteCreatedDate = DateTime.Now;
                    e.IsActive = true;

                    await _dbContext.TblProjectSeries.AddAsync(e);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    TblProjectSeriesLog log = new TblProjectSeriesLog();

                    log.IntProjectSeriesId = e.IntProjectSeriesId;
                    log.StrProjectSeriesName = e.StrProjectSeriesName;
                    log.IntBusinessUnitId = e.IntBusinessUnitId;
                    log.IntUpdatedBy = e.IntUpdatedBy;
                    log.IntCreatedBy = e.IntCreatedBy;
                    log.DteUpdatedDate = e.DteUpdatedDate;
                    log.DteCreatedDate = e.DteCreatedDate;
                    log.IsActive = e.IsActive;

                    await _dbContext.TblProjectSeriesLog.AddAsync(log);
                    await _dbContext.SaveChangesAsync();
                    #endregion

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = "Project Series Create Successflly.";

                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 409;
                    mes.message = "An Project Series with this name already exists in the same Business Unit.";
                }
                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<MessageResponseModel> UpdateBookPlanTask(tblBaseBookEntityDto projectSeries)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblProjectSeries.Where(n => n.IntProjectSeriesId == projectSeries.Id && n.IsActive == true).FirstOrDefaultAsync();
                if (res != null)
                {
                    bool exists = await _dbContext.TblProjectSeries.AnyAsync(n => n.StrProjectSeriesName.ToLower().Trim() == projectSeries.Name.ToLower().Trim() && n.IsActive == true && n.IntBusinessUnitId == projectSeries.BusinessUnitId && n.IntProjectSeriesId != projectSeries.Id);

                    if (!exists)
                    {
                        res.StrProjectSeriesName = projectSeries.Name;
                        res.IntBusinessUnitId = projectSeries.BusinessUnitId;
                        res.IntUpdatedBy = projectSeries.UpdatedBy;
                        res.DteUpdatedDate = DateTime.Now;

                        _dbContext.TblProjectSeries.Update(res);
                        await _dbContext.SaveChangesAsync();

                        #region Log
                        TblProjectSeriesLog log = new TblProjectSeriesLog();

                        log.IntProjectSeriesId = res.IntProjectSeriesId;
                        log.StrProjectSeriesName = res.StrProjectSeriesName;
                        log.IntBusinessUnitId = res.IntBusinessUnitId;
                        log.IntUpdatedBy = res.IntUpdatedBy;
                        log.IntCreatedBy = res.IntCreatedBy;
                        log.DteUpdatedDate = res.DteUpdatedDate;
                        log.DteCreatedDate = res.DteCreatedDate;
                        log.IsActive = res.IsActive;

                        await _dbContext.TblProjectSeriesLog.AddAsync(log);
                        await _dbContext.SaveChangesAsync();

                        #endregion

                        mes.success = true;
                        mes.statuscode = 200;
                        mes.message = "Project Series updated successfully.";
                    }
                    else
                    {
                        mes.success = false;
                        mes.statuscode = 409;
                        mes.message = "This Project Series already exists.";
                    }
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "An Project Series with this name already exists in the same Business Unit.";
                }
                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<MessageResponseModel> DeleteBookPlanTask(tblBaseBookEntityDto projectSeries)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblProjectSeries.Where(n => n.IntProjectSeriesId == projectSeries.Id && n.IsActive == true).FirstOrDefaultAsync();

                if (res != null)
                {
                    res.IsActive = false;
                    res.IntUpdatedBy = projectSeries.UpdatedBy;
                    res.DteUpdatedDate = DateTime.Now;

                    _dbContext.TblProjectSeries.Update(res);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    TblProjectSeriesLog log = new TblProjectSeriesLog();

                    log.IntProjectSeriesId = res.IntProjectSeriesId;
                    log.StrProjectSeriesName = res.StrProjectSeriesName;
                    log.IntBusinessUnitId = res.IntBusinessUnitId;
                    log.IntUpdatedBy = res.IntUpdatedBy;
                    log.IntCreatedBy = res.IntCreatedBy;
                    log.DteUpdatedDate = res.DteUpdatedDate;
                    log.DteCreatedDate = res.DteCreatedDate;
                    log.IsActive = res.IsActive;

                    await _dbContext.TblProjectSeriesLog.AddAsync(log);
                    await _dbContext.SaveChangesAsync();

                    #endregion

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = "This Project Series Deleted Successflly.";
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "This Project Series not Deleted.";
                }

                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<List<tblBaseBookEntityDto>> GetBookPlanTaskList()
        {
            try
            {
                List<tblBaseBookEntityDto> projectSeriesList = new List<tblBaseBookEntityDto>();

                projectSeriesList = await (from e in _dbContext.TblProjectSeries
                                           where e.IsActive == true
                                           orderby e.IntProjectSeriesId descending
                                           select new tblBaseBookEntityDto
                                           {
                                               Id = e.IntProjectSeriesId,
                                               Name = e.StrProjectSeriesName,
                                               BusinessUnitId = e.IntBusinessUnitId,
                                               BusinessUnitName = _dbContext.TblBusinessUnit.Where(n => n.IntBusinessUnitId == e.IntBusinessUnitId).Select(n => n.StrCompanyName).FirstOrDefault(),
                                           }).ToListAsync();
                return projectSeriesList;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<MessageResponseModel> CreateBookPlanTask(tblBaseBookEntityDto projectSeries)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblProjectSeries.AnyAsync(n => n.StrProjectSeriesName.ToLower().Trim() == projectSeries.Name.ToLower().Trim() && n.IntBusinessUnitId == projectSeries.BusinessUnitId && n.IsActive == true);

                if (!res)
                {
                    TblProjectSeries e = new TblProjectSeries();

                    e.StrProjectSeriesName = projectSeries.Name;
                    e.IntBusinessUnitId = projectSeries.BusinessUnitId;
                    e.IntUpdatedBy = projectSeries.UpdatedBy;
                    e.IntCreatedBy = projectSeries.UpdatedBy;
                    e.DteUpdatedDate = DateTime.Now;
                    e.DteCreatedDate = DateTime.Now;
                    e.IsActive = true;

                    await _dbContext.TblProjectSeries.AddAsync(e);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    TblProjectSeriesLog log = new TblProjectSeriesLog();

                    log.IntProjectSeriesId = e.IntProjectSeriesId;
                    log.StrProjectSeriesName = e.StrProjectSeriesName;
                    log.IntBusinessUnitId = e.IntBusinessUnitId;
                    log.IntUpdatedBy = e.IntUpdatedBy;
                    log.IntCreatedBy = e.IntCreatedBy;
                    log.DteUpdatedDate = e.DteUpdatedDate;
                    log.DteCreatedDate = e.DteCreatedDate;
                    log.IsActive = e.IsActive;

                    await _dbContext.TblProjectSeriesLog.AddAsync(log);
                    await _dbContext.SaveChangesAsync();
                    #endregion

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = "Project Series Create Successflly.";

                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 409;
                    mes.message = "An Project Series with this name already exists in the same Business Unit.";
                }
                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<MessageResponseModel> UpdateBookPlanTask(tblBaseBookEntityDto projectSeries)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblProjectSeries.Where(n => n.IntProjectSeriesId == projectSeries.Id && n.IsActive == true).FirstOrDefaultAsync();
                if (res != null)
                {
                    bool exists = await _dbContext.TblProjectSeries.AnyAsync(n => n.StrProjectSeriesName.ToLower().Trim() == projectSeries.Name.ToLower().Trim() && n.IsActive == true && n.IntBusinessUnitId == projectSeries.BusinessUnitId && n.IntProjectSeriesId != projectSeries.Id);

                    if (!exists)
                    {
                        res.StrProjectSeriesName = projectSeries.Name;
                        res.IntBusinessUnitId = projectSeries.BusinessUnitId;
                        res.IntUpdatedBy = projectSeries.UpdatedBy;
                        res.DteUpdatedDate = DateTime.Now;

                        _dbContext.TblProjectSeries.Update(res);
                        await _dbContext.SaveChangesAsync();

                        #region Log
                        TblProjectSeriesLog log = new TblProjectSeriesLog();

                        log.IntProjectSeriesId = res.IntProjectSeriesId;
                        log.StrProjectSeriesName = res.StrProjectSeriesName;
                        log.IntBusinessUnitId = res.IntBusinessUnitId;
                        log.IntUpdatedBy = res.IntUpdatedBy;
                        log.IntCreatedBy = res.IntCreatedBy;
                        log.DteUpdatedDate = res.DteUpdatedDate;
                        log.DteCreatedDate = res.DteCreatedDate;
                        log.IsActive = res.IsActive;

                        await _dbContext.TblProjectSeriesLog.AddAsync(log);
                        await _dbContext.SaveChangesAsync();

                        #endregion

                        mes.success = true;
                        mes.statuscode = 200;
                        mes.message = "Project Series updated successfully.";
                    }
                    else
                    {
                        mes.success = false;
                        mes.statuscode = 409;
                        mes.message = "This Project Series already exists.";
                    }
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "An Project Series with this name already exists in the same Business Unit.";
                }
                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<MessageResponseModel> DeleteBookPlanTask(tblBaseBookEntityDto projectSeries)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblProjectSeries.Where(n => n.IntProjectSeriesId == projectSeries.Id && n.IsActive == true).FirstOrDefaultAsync();

                if (res != null)
                {
                    res.IsActive = false;
                    res.IntUpdatedBy = projectSeries.UpdatedBy;
                    res.DteUpdatedDate = DateTime.Now;

                    _dbContext.TblProjectSeries.Update(res);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    TblProjectSeriesLog log = new TblProjectSeriesLog();

                    log.IntProjectSeriesId = res.IntProjectSeriesId;
                    log.StrProjectSeriesName = res.StrProjectSeriesName;
                    log.IntBusinessUnitId = res.IntBusinessUnitId;
                    log.IntUpdatedBy = res.IntUpdatedBy;
                    log.IntCreatedBy = res.IntCreatedBy;
                    log.DteUpdatedDate = res.DteUpdatedDate;
                    log.DteCreatedDate = res.DteCreatedDate;
                    log.IsActive = res.IsActive;

                    await _dbContext.TblProjectSeriesLog.AddAsync(log);
                    await _dbContext.SaveChangesAsync();

                    #endregion

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = "This Project Series Deleted Successflly.";
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "This Project Series not Deleted.";
                }

                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<List<tblBaseBookEntityDto>> GetBookPlanTaskList()
        {
            try
            {
                List<tblBaseBookEntityDto> projectSeriesList = new List<tblBaseBookEntityDto>();

                projectSeriesList = await (from e in _dbContext.TblProjectSeries
                                           where e.IsActive == true
                                           orderby e.IntProjectSeriesId descending
                                           select new tblBaseBookEntityDto
                                           {
                                               Id = e.IntProjectSeriesId,
                                               Name = e.StrProjectSeriesName,
                                               BusinessUnitId = e.IntBusinessUnitId,
                                               BusinessUnitName = _dbContext.TblBusinessUnit.Where(n => n.IntBusinessUnitId == e.IntBusinessUnitId).Select(n => n.StrCompanyName).FirstOrDefault(),
                                           }).ToListAsync();
                return projectSeriesList;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }*/
        //=========================================================================================
    }
}