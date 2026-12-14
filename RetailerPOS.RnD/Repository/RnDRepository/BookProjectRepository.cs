using AFP.DATA.DbContexts;
using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.RnDDtos;
using AFP.Fusion.RnD.Interface.IRnDRepository;
using AFP.Repository.IRepository.IUserLogRepository;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace AFP.Fusion.RnD.REPOSITORY.IRnDRepository
{
    public class BookProjectRepository : IBookProjectRepository
    {
        private ALFGRPDB _dbContext;
        private readonly IUserLogService _userLogService;
        public BookProjectRepository(ALFGRPDB dbContext, IUserLogService userLogService)
        {
            _dbContext = dbContext;
            _userLogService = userLogService;
        }

        /// <summary>
        /// Create Yearly Project
        /// </summary>
        /// <param name="project"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<MessageResponseModel> CreateProject(tblCreateProjetDto project)
        {

            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var year = await _dbContext.TblFinancialYear.Where(n => n.IntFinancialYearId == project.FinancialYearId && n.IsActive == true).FirstOrDefaultAsync();
                var business = await _dbContext.TblBusinessUnit.Where(n => n.IntBusinessUnitId == project.BusinessUnitId && n.IsActive == true).FirstOrDefaultAsync();

                if (year != null && business != null)
                {
                    var sbuCode = business.StrCompanyName.Substring(0, 1).ToUpper();
                    var yearlyProjectId = await CreateProjectId(year.StrFinancialYear, sbuCode);

                    bool pExists = await _dbContext.TblProject.AsNoTracking().AnyAsync(n => n.StrProjectNameEnglish.ToLower().Trim() == project.ProjectNameEnglish.ToLower().Trim() && n.StrProjectNameBangla.ToLower().Trim() == project.ProjectNameBangla.ToLower().Trim() && n.IsActive == true);

                    if (!pExists)
                    {
                        TblProject p = new TblProject();

                        p.StrProjectNameEnglish = project.ProjectNameEnglish;
                        p.StrProjectNameBangla = project.ProjectNameBangla;
                        p.StrYearlyProjectId = yearlyProjectId;
                        p.DteTentativeStartDate = project.TentativeStartDate;
                        p.DteRndDeliveryDate = project.RndDeliveryDate;
                        p.DteCndDeliveryDate = project.CndDeliveryDate;
                        p.DteProductionDeliveryDate = project.ProductionDeliveryDate;
                        p.DteTentativeEndDate = project.TentativeEndDate;
                        p.IntProjectSeriesId = project.ProjectSeriesId;
                        p.IntFinancialYearId = project.FinancialYearId;
                        p.IntBusinessUnitId = project.BusinessUnitId;
                        p.IntUpdatedBy = project.UpdatedBy;
                        p.IntCreatedBy = project.UpdatedBy;
                        p.DteUpdatedDate = DateTime.Now;
                        p.DteCreatedDate = DateTime.Now;
                        p.IsStatus = true;
                        p.IsActive = true;
                        p.StrComment = project.Comment;


                        await _dbContext.TblProject.AddAsync(p);
                        await _dbContext.SaveChangesAsync();

                        #region Log
                        TblProjectLog log = new TblProjectLog();
                        log.IntProjectId = p.IntProjectId;
                        log.StrProjectNameEnglish = p.StrProjectNameEnglish;
                        log.StrProjectNameBangla = p.StrProjectNameBangla;
                        log.StrYearlyProjectId = p.StrYearlyProjectId;
                        log.DteTentativeStartDate = p.DteTentativeStartDate;
                        log.DteRndDeliveryDate = p.DteRndDeliveryDate;
                        log.DteCndDeliveryDate = p.DteCndDeliveryDate;
                        log.DteProductionDeliveryDate = p.DteProductionDeliveryDate;
                        log.DteTentativeEndDate = p.DteTentativeEndDate;
                        log.IntFinancialYearId = p.IntFinancialYearId;
                        log.IntBusinessUnitId = p.IntBusinessUnitId;
                        log.IntUpdatedBy = p.IntUpdatedBy;
                        log.IntCreatedBy = p.IntCreatedBy;
                        log.DteUpdatedDate = p.DteUpdatedDate;
                        log.DteCreatedDate = p.DteCreatedDate;
                        log.IsStatus = p.IsStatus;
                        log.IsActive = p.IsActive;
                        log.StrComment = p.StrComment;

                        await _dbContext.TblProjectLog.AddAsync(log);
                        await _dbContext.SaveChangesAsync();
                        #endregion

                        LogModel Userlog = new LogModel
                        {
                            Message = $"Initiated a new project named  {p.StrProjectNameEnglish} .",
                            JsonPayload = JsonSerializer.Serialize(p),
                            ActionType = "Created a new project",
                            UpdatedBy = p.IntUpdatedBy
                        };

                        await _userLogService.CreateLog(Userlog);

                        mes.success = true;
                        mes.statuscode = 201;
                        mes.message = "Yearly project schedule created successfully.";
                    }
                    else
                    {
                        mes.success = false;
                        mes.statuscode = 409;
                        mes.message = "Yearly project schedule name already exist.";
                    }

                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "Financial year or business unit not found.";
                    return mes;
                }

                
                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Update Yearly Project
        /// </summary>
        /// <param name="project"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<MessageResponseModel> UpdateProject(tblCreateProjetDto project)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblProject.Where(n => n.IntProjectId == project.ProjectId && n.IsActive == true).FirstOrDefaultAsync();

                if (res != null)
                {
                    res.StrProjectNameEnglish = project.ProjectNameEnglish;
                    res.StrProjectNameBangla = project.ProjectNameBangla;
                    res.DteTentativeStartDate = project.TentativeStartDate;
                    res.DteRndDeliveryDate = project.RndDeliveryDate;
                    res.DteCndDeliveryDate = project.CndDeliveryDate;
                    res.DteProductionDeliveryDate = project.ProductionDeliveryDate;
                    res.DteTentativeEndDate = project.TentativeEndDate;
                    res.IntProjectSeriesId = project.ProjectSeriesId;
                    res.IntFinancialYearId = project.FinancialYearId;
                    res.IntBusinessUnitId = project.BusinessUnitId;
                    res.IntUpdatedBy = project.UpdatedBy;
                    res.DteUpdatedDate = DateTime.Now;
                    res.StrComment = project.Comment;

                    _dbContext.TblProject.Update(res);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    TblProjectLog log = new TblProjectLog();

                    log.IntProjectId = res.IntProjectId;
                    log.StrProjectNameEnglish = res.StrProjectNameEnglish;
                    log.StrProjectNameBangla = res.StrProjectNameBangla;
                    log.StrYearlyProjectId = res.StrYearlyProjectId;
                    log.DteTentativeStartDate = res.DteTentativeStartDate;
                    log.DteRndDeliveryDate = res.DteRndDeliveryDate;
                    log.DteCndDeliveryDate = res.DteCndDeliveryDate;
                    log.DteProductionDeliveryDate = res.DteProductionDeliveryDate;
                    log.DteTentativeEndDate = res.DteTentativeEndDate;
                    log.IntFinancialYearId = res.IntFinancialYearId;
                    log.IntBusinessUnitId = res.IntBusinessUnitId;
                    log.IntUpdatedBy = res.IntUpdatedBy;
                    log.IntCreatedBy = res.IntCreatedBy;
                    log.DteUpdatedDate = res.DteUpdatedDate;
                    log.DteCreatedDate = res.DteCreatedDate;
                    log.IsStatus = res.IsStatus;
                    log.IsActive = res.IsActive;
                    log.StrComment = res.StrComment;

                    await _dbContext.TblProjectLog.AddAsync(log);
                    await _dbContext.SaveChangesAsync();
                    #endregion


                    LogModel Userlog = new LogModel
                    {
                        Message = $"Updated {res.StrProjectNameEnglish} project information.",
                        JsonPayload = JsonSerializer.Serialize(res),
                        ActionType = "Updated project",
                        UpdatedBy = res.IntUpdatedBy
                    };

                    await _userLogService.CreateLog(Userlog);
                    mes.success = true;
                    mes.statuscode = 200;
                    mes.message = "Yearly project schedule updated successfully.";
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "This yearly project schedule does not exist.";
                }

                return mes;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }

        /// <summary>
        /// Delete Yearly Project
        /// </summary>
        /// <param name="project"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<MessageResponseModel> DeleteProject(SoftDeleteModel project)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();
                var res = await _dbContext.TblProject.Where(n => n.IntProjectId == project.Id && n.IsActive == true).FirstOrDefaultAsync();
                if (res != null)
                {
                    res.IsActive = false;
                    res.IntUpdatedBy = project.UpdatedBy;
                    res.DteUpdatedDate = DateTime.Now;

                    _dbContext.TblProject.Update(res);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    TblProjectLog log = new TblProjectLog();

                    log.IntProjectId = res.IntProjectId;
                    log.StrProjectNameEnglish = res.StrProjectNameEnglish;
                    log.StrProjectNameBangla = res.StrProjectNameBangla;
                    log.StrYearlyProjectId = res.StrYearlyProjectId;
                    log.DteTentativeStartDate = res.DteTentativeStartDate;
                    log.DteRndDeliveryDate = res.DteRndDeliveryDate;
                    log.DteCndDeliveryDate = res.DteCndDeliveryDate;
                    log.DteProductionDeliveryDate = res.DteProductionDeliveryDate;
                    log.DteTentativeEndDate = res.DteTentativeEndDate;
                    log.IntFinancialYearId = res.IntFinancialYearId;
                    log.IntBusinessUnitId = res.IntBusinessUnitId;
                    log.IntUpdatedBy = res.IntUpdatedBy;
                    log.IntCreatedBy = res.IntCreatedBy;
                    log.DteUpdatedDate = res.DteUpdatedDate;
                    log.DteCreatedDate = res.DteCreatedDate;
                    log.IsStatus = res.IsStatus;
                    log.IsActive = res.IsActive;

                    await _dbContext.TblProjectLog.AddAsync(log);
                    await _dbContext.SaveChangesAsync();
                    #endregion

                    LogModel Userlog = new LogModel
                    {
                        Message = $"Deleted  {res.StrProjectNameEnglish} project.",
                        JsonPayload = JsonSerializer.Serialize(res),
                        ActionType = "Delete project",
                        UpdatedBy = res.IntUpdatedBy
                    };

                    await _userLogService.CreateLog(Userlog);

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = "This Yearly project schedule Deleted Successflly.";
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "This Yearly project schedule not Deleted.";
                }
                return mes;

            }
            catch(Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Get All Yearly Project
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<List<tblGetProjecListDto>> GetProjectList(long? projectId, long? businessUnitId,long? financialYearId)
        {
            try
            {
                List<tblGetProjecListDto> res = new List<tblGetProjecListDto>();

                res = await (from p in _dbContext.TblProject
                             join b in _dbContext.TblBusinessUnit on p.IntBusinessUnitId equals b.IntBusinessUnitId
                             join f in _dbContext.TblFinancialYear on p.IntFinancialYearId equals f.IntFinancialYearId into f1
                             from f in f1.DefaultIfEmpty()
                             from ps in _dbContext.TblProjectSeries.Where(ps => ps.IntProjectSeriesId == p.IntProjectSeriesId).DefaultIfEmpty()
                             where (projectId==0 || projectId==null|| p.IntProjectId== projectId)
                             && (businessUnitId==0 || businessUnitId==null || b.IntBusinessUnitId==businessUnitId)  
                             && (financialYearId==0 || financialYearId == null || f.IntFinancialYearId == financialYearId)
                             && p.IsActive == true
                             orderby p.IntProjectId descending
                             select new tblGetProjecListDto
                             {
                                 ProjectId = p.IntProjectId,
                                 FinancialYearId = p.IntFinancialYearId,
                                 FinancialYear = f.StrFinancialYear,
                                 BusinessUnitId =p.IntBusinessUnitId,
                                 BusinessUnitName = b.StrCompanyName,
                                 ProjectSeriesId = p.IntProjectSeriesId,
                                 YearlyProjectId = p.StrYearlyProjectId,
                                 ProjectSeriesName = ps.StrProjectSeriesName,
                                 ProjectNameEnglish = p.StrProjectNameEnglish,
                                 ProjectNameBangla = p.StrProjectNameBangla,
                                 TentativeStartDate = (DateTime)p.DteTentativeStartDate,
                                 RndDeliveryDate = (DateTime)p.DteRndDeliveryDate,
                                 CndDeliveryDate = (DateTime)p.DteCndDeliveryDate,
                                 ProductionDeliveryDate = (DateTime)p.DteProductionDeliveryDate,
                                 TentativeEndDate = (DateTime)p.DteTentativeEndDate,
                                 Comment = p.StrComment
                             }).ToListAsync();

                return res;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        
        /// <summary>
        /// Create Yearly Project Id
        /// </summary>
        /// <param name="fiscalYear"></param>
        /// <param name="sbuCode"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public async Task<string> CreateProjectId(string fiscalYear, string sbuCode)
        {
            string projectId = "";
            
            if (string.IsNullOrEmpty(fiscalYear) || fiscalYear.Length != 7 || fiscalYear[4] != '-')
            {
                throw new ArgumentException("Fiscal year must be in the format 'YYYY-YY', e.g., '2024-25'.");
            }

            string yearFormat = fiscalYear.Substring(2, 2) + fiscalYear.Substring(5, 2);

            string prefix = sbuCode + "YP" + yearFormat;

            var latestProject = await _dbContext.TblProject
                .Where(n => n.StrYearlyProjectId.StartsWith(prefix) && n.IsActive == true)
                .OrderByDescending(n => n.IntProjectId)
                .FirstOrDefaultAsync();

            if (latestProject != null)
            {
                string lastOrder = latestProject.StrYearlyProjectId.Substring(prefix.Length);
                int newOrder = Convert.ToInt32(lastOrder) + 1;
                
                projectId = prefix + newOrder.ToString("D1");
            }
            else
            {
                projectId = prefix + "1";
            }

            return projectId;
        }
    }
}
