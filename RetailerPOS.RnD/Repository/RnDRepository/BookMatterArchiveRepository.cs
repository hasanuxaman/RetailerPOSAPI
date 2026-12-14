using AFP.DATA.DbContexts;
using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.RnDDtos.BookMatterArchiveDto;
using AFP.Fusion.RnD.Interface.IRnDRepository;
using AFP.Repository.IRepository.IUserLogRepository;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace AFP.Fusion.RnD.REPOSITORY.IRnDRepository
{
    public class BookMatterArchiveRepository : IBookMatterArchiveRepository
    {
        private ALFGRPDB _dbContext;
        private readonly IUserLogService _userLogService;
        public BookMatterArchiveRepository(ALFGRPDB dbContext, IUserLogService userLogService)
        {
            _dbContext = dbContext;
            _userLogService = userLogService;
        }

        public async Task<MessageResponseModel> SaveBookMatterArchive(tblBookMatterArchiveDto bookMatterArchive)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                if (string.IsNullOrEmpty(bookMatterArchive.BookCode) ||
                    bookMatterArchive.FileDetails == null || !bookMatterArchive.FileDetails.Any())
                {
                    mes.success = false;
                    mes.statuscode = 400;
                    mes.message = "Invalid data. Please provide all required fields.";
                    return mes;
                }

                foreach (var fileDetail in bookMatterArchive.FileDetails)
                {
                    if (string.IsNullOrEmpty(fileDetail.UploadedFilePath) || string.IsNullOrEmpty(fileDetail.OriginalFileName))
                    {
                        mes.success = false;
                        mes.statuscode = 400;
                        mes.message = "File details are missing.";
                        return mes;
                    }

                    var bookMatterEntity = new TblMatterArchive
                    {
                        StrBookCode = bookMatterArchive.BookCode,
                        StrUploadedFilePath = fileDetail.UploadedFilePath,
                        StrOriginalFileName = fileDetail.OriginalFileName,
                        IntUpdatedBy = bookMatterArchive.UpdatedBy,
                        IntCreatedBy = bookMatterArchive.UpdatedBy,
                        DteCreatedDate = DateTime.Now,
                        DteUpdatedDate = DateTime.Now,
                        IsActive = true
                    };

                    // Save to database
                    _dbContext.TblMatterArchive.Add(bookMatterEntity);
                    await _dbContext.SaveChangesAsync();

                    TblMatterArchiveLog log = new TblMatterArchiveLog
                    {
                        IntMatterArchiveId = bookMatterEntity.IntMatterArchiveId,
                        StrBookCode = bookMatterEntity.StrBookCode,
                        StrUploadedFilePath = bookMatterEntity.StrUploadedFilePath,
                        StrOriginalFileName = bookMatterEntity.StrOriginalFileName,
                        IntUpdatedBy = bookMatterEntity.IntUpdatedBy,
                        IntCreatedBy = bookMatterEntity.IntCreatedBy,
                        DteCreatedDate = DateTime.Now,
                        DteUpdatedDate = DateTime.Now,
                        IsActive = true
                    };
                    _dbContext.TblMatterArchiveLog.Add(log);
                    await _dbContext.SaveChangesAsync();
                }

                string allOriginalFileNames = string.Join(", ", bookMatterArchive.FileDetails.Select(f => f.OriginalFileName));

                LogModel Userlog = new LogModel
                {
                    Message = $"Book code {bookMatterArchive.BookCode} - Matter archive uploaded successfully with the following files: {allOriginalFileNames}.",
                    JsonPayload = JsonSerializer.Serialize(bookMatterArchive),
                    ActionType = "Upload matter",
                    UpdatedBy = bookMatterArchive.UpdatedBy
                };

                await _userLogService.CreateLog(Userlog);
                // Build the response message
                mes.success = true;
                mes.statuscode = 200;
                mes.message = $"Book code {bookMatterArchive.BookCode} matter archive saved successfully";
                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<List<tblGetArchiveBookFileDetaileDto>> GetArchiveBookFileDetails(string? bookCode,long? businessUnitId)
        {
            try
            {
                List<tblGetArchiveBookFileDetaileDto> matter = new List<tblGetArchiveBookFileDetaileDto>();

                matter = await (from ma in _dbContext.TblMatterArchive
                                join b in _dbContext.TblBookInfo on ma.StrBookCode equals b.StrBookCode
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

                                where b.IsActive == true && b.IsStatus == true && ma.IsActive == true 
                                && (string.IsNullOrEmpty(bookCode)  || b.StrBookCode == bookCode) 
                                && (businessUnitId == null || b.IntBusinessUnitId == businessUnitId)
                                group ma by new
                                {
                                    b.StrBookCode,
                                    bu.StrCompanyName,
                                    rnd.StrRnDsectionName,
                                    bc.StrBookClassName,
                                    s.StrSubjectName,
                                    e.StrYearNameEnglish
                                } into g
                                select new tblGetArchiveBookFileDetaileDto
                                {
                                    BookCode = g.Key.StrBookCode,
                                    BusinessUnitName = g.Key.StrCompanyName,
                                    RnDsectionName = g.Key.StrRnDsectionName,
                                    BookClassName = g.Key.StrBookClassName,
                                    SubjectName = g.Key.StrSubjectName,
                                    Edition = g.Key.StrYearNameEnglish,
                                    TotalFile = g.Count(),
                                    LatestUpdateDate = (DateTime)g.Max(ma => ma.DteUpdatedDate) 
                                }).OrderByDescending(x => x.LatestUpdateDate).ToListAsync();
                return matter;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<MessageResponseModel> DeleteBookArchiveMatter(tblDeleteBookArchiveMatterDto deleteMatter)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();
                if (string.IsNullOrEmpty(deleteMatter.BookCode))
                {
                    mes.success = false;
                    mes.statuscode = 400;
                    mes.message = "Invalid data. Please provide all required fields.";
                    return mes;
                }
                var bookMatterEntity = await _dbContext.TblMatterArchive.Where(x => x.IntMatterArchiveId == deleteMatter.MatterId && x.StrBookCode == deleteMatter.BookCode && x.IsActive == true).FirstOrDefaultAsync();
                if (bookMatterEntity == null)
                {
                    mes.success = false;
                    mes.statuscode = 400;
                    mes.message = "No data found for this book code.";
                    return mes;
                }

                bookMatterEntity.IsActive = false;
                bookMatterEntity.IntUpdatedBy = deleteMatter.UpdatedBy;
                bookMatterEntity.DteUpdatedDate = DateTime.Now;
                _dbContext.TblMatterArchive.Update(bookMatterEntity);
                await _dbContext.SaveChangesAsync();

                mes.success = true;
                mes.statuscode = 200;
                mes.message = $"Book {bookMatterEntity.StrBookCode} matter archive {bookMatterEntity.StrOriginalFileName}  deleted successfully";
                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<List<tblGetMatterByBookCodeDto>> GetMatterByBookCode(string bookCode)
        {
            try
            {
                List<tblGetMatterByBookCodeDto> matter = new List<tblGetMatterByBookCodeDto>();

                matter = await (from ma in _dbContext.TblMatterArchive
                                where ma.StrBookCode == bookCode && ma.IsActive == true
                                orderby ma.DteUpdatedDate descending
                                select new tblGetMatterByBookCodeDto
                                {
                                    MatterId = ma.IntMatterArchiveId,
                                    UploadedFilePath = ma.StrUploadedFilePath,
                                    OriginalFileName = ma.StrOriginalFileName,
                                    FileStoreDate = (DateTime)ma.DteCreatedDate,
                                }).ToListAsync();

                return matter;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
