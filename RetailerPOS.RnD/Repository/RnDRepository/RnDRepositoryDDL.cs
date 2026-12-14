using AFP.DATA.DbContexts;
using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.RnDDtos;
using AFP.Fusion.RnD.Interface.IRnDRepository;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace AFP.Fusion.RnD.REPOSITORY.IRnDRepository
{
    public class RnDRepositoryDDL : IRnDRepositoryDDL
    {

        private readonly ALFGRPDB _dbContext;

        public RnDRepositoryDDL(ALFGRPDB dbContext)
        {
            _dbContext = dbContext;
        }

        /// <summary>
        /// This DDl Are Get all book code Or Filtered by book code
        /// </summary>
        /// <param name="bookCode"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<List<CommonDDLModel>> GetBufferBookCodeDDL(string? bookCode, long? businessUnitId)
        {
            try
            {
                List<CommonDDLModel> res = new List<CommonDDLModel>();

                res = await (from b in _dbContext.TblBookInfoBuffer
                             where (string.IsNullOrEmpty(bookCode) || b.StrBookCode.ToLower().Trim().Contains(bookCode.ToLower().Trim()))
                             && b.IsActive == true 
                             && (!businessUnitId.HasValue || b.IntBusinessUnitId == businessUnitId || b.IntBusinessUnitId == 0 || b.IntBusinessUnitId == null)
                             orderby b.DteUpdatedDate descending
                             select new CommonDDLModel
                             {
                                 id = b.IntBookBufferId,
                                 label = b.StrBookCode
                             }).AsNoTracking().Take(20).ToListAsync();

                return res;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        /// <summary>
        /// Get Business Unit By Type, SBUTypeId Not Needed to pass
        /// </summary>
        /// <param name="sbuTypeId"></param>
        /// <returns></returns>
        public async Task<List<CommonDDLModel>> GetBusinessUnitByTypeIdDDL(long? sbuTypeId)
        {
            try
            {
                List<CommonDDLModel> result = new List<CommonDDLModel>();

                result = await (from b in _dbContext.TblBusinessUnit
                                where b.IsActive == true && b.IntSbutypeId == 1
                                orderby b.IntBusinessUnitId ascending
                                select new CommonDDLModel
                                {
                                    id = b.IntBusinessUnitId,
                                    label = b.StrCompanyName
                                }).ToListAsync();

                if (result == null)
                    throw new Exception("Business Unit not found");

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get EditionType By Type, SBUTypeId Not Needed to pass
        /// </summary>
        /// <param name="sbuTypeId"></param>
        /// <returns></returns>
        public async Task<List<CommonDDLModel>> GetBookOptionDDL(long? businessUnitId)
        {
            try
            {
                List<CommonDDLModel> result = new List<CommonDDLModel>();

                result = await (from b in _dbContext.TblBookOption
                                where b.IsActive == true && (businessUnitId == null || businessUnitId == 0 || b.IntBusinessUnitId == businessUnitId)
                                orderby b.IntBookOptionId ascending
                                select new CommonDDLModel
                                {
                                    id = b.IntBookOptionId,
                                    label = b.StrEditionTypeName
                                }).ToListAsync();

                if (result == null)
                    throw new Exception("Edition Type not found");

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get BookMode by Type, SBUTypeId not needed to pass
        /// </summary>
        /// <param name="sbuTypeId"></param>
        /// <returns></returns>
        public async Task<List<CommonDDLModel>> GetBookModeDDL(long? businessUnitId)
        {
            try
            {
                List<CommonDDLModel> result = new List<CommonDDLModel>();

                result = await (from b in _dbContext.TblBookMode
                                where b.IsActive == true && b.IntBusinessUnitId == businessUnitId
                                orderby b.IntBookModeId ascending
                                select new CommonDDLModel
                                {
                                    id = b.IntBookModeId,
                                    label = b.StrBookModeName
                                }).ToListAsync();

                if (result == null)
                    throw new Exception("Book Mode not found");

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get RnDSection by Type, SBUTypeId not needed to pass
        /// </summary>
        /// <param name="sbuTypeId"></param>
        /// <returns></returns>
        public async Task<List<CommonDDLModel>> GetRnDSectionDDL(long? businessUnitId)
        {
            try
            {
                List<CommonDDLModel> result = new List<CommonDDLModel>();

                result = await (from b in _dbContext.TblRnDsection
                                where b.IsActive == true && b.IntBusinessUnitId == businessUnitId
                                orderby b.IntRnDsectionId ascending
                                select new CommonDDLModel
                                {
                                    id = b.IntRnDsectionId,
                                    label = b.StrRnDsectionName
                                }).ToListAsync();

                if (result == null)
                    throw new Exception("RnD Section not found");

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// GetProjectSeriesDDL by Type, SBUTypeId not needed to pass
        /// </summary>
        /// <param name="sbuTypeId"></param>
        /// <returns></returns>
        public async Task<List<CommonDDLModel>> GetProjectSeriesDDL(long? businessUnitId)
        {
            try
            {
                List<CommonDDLModel> result = new List<CommonDDLModel>();

                result = await (from b in _dbContext.TblProjectSeries
                                where b.IsActive == true && b.IntBusinessUnitId == businessUnitId
                                orderby b.IntProjectSeriesId ascending
                                select new CommonDDLModel
                                {
                                    id = b.IntProjectSeriesId,
                                    label = b.StrProjectSeriesName
                                }).ToListAsync();

                if (result == null)
                    throw new Exception("Project Series not found");

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// GetBookCategoryDDL by Type, SBUTypeId not needed to pass
        /// </summary>
        /// <param name="sbuTypeId"></param>
        /// <returns></returns>
        public async Task<List<CommonDDLModel>> GetBookCategoryDDL(long? businessUnitId)
        {
            try
            {
                List<CommonDDLModel> result = new List<CommonDDLModel>();

                result = await (from b in _dbContext.TblBookCategory
                                where b.IsActive == true && b.IntBusinessUnitId == businessUnitId
                                orderby b.IntBookCategoryId ascending
                                select new CommonDDLModel
                                {
                                    id = b.IntBookCategoryId,
                                    label = b.StrBookCategoryName
                                }).ToListAsync();

                if (result == null)
                    throw new Exception("Book Category not found");

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// GetBookClassDDL by Type, SBUTypeId not needed to pass
        /// </summary>
        /// <param name="sbuTypeId"></param>
        /// <returns></returns>
        public async Task<List<CommonDDLModel>> GetBookClassDDL(long? businessUnitId)
        {
            try
            {
                List<CommonDDLModel> result = new List<CommonDDLModel>();

                result = await (from b in _dbContext.TblBookClass
                                where b.IsActive == true && b.IntBusinessUnitId == businessUnitId
                                orderby b.IntBookClassId ascending
                                select new CommonDDLModel
                                {
                                    id = b.IntBookClassId,
                                    label = b.StrBookClassName
                                }).ToListAsync();

                if (result == null)
                    throw new Exception("Book Class not found");

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// GetBookTypeDDL by Type, SBUTypeId not needed to pass
        /// </summary>
        /// <param name="sbuTypeId"></param>
        /// <returns></returns>
        public async Task<List<CommonDDLModel>> GetBookTypeDDL(long? businessUnitId)
        {
            try
            {
                List<CommonDDLModel> result = new List<CommonDDLModel>();

                result = await (from b in _dbContext.TblBookType
                                where b.IsActive == true && b.IntBusinessUnitId == businessUnitId
                                orderby b.IntBookTypeId ascending
                                select new CommonDDLModel
                                {
                                    id = b.IntBookTypeId,
                                    label = b.StrBookTypeName
                                }).ToListAsync();

                if (result == null)
                    throw new Exception("Book Type not found");

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// GetBookGroupDDL by Type, SBUTypeId not Needed to pass
        /// </summary>
        /// <param name="sbuTypeId"></param>
        /// <returns></returns>
        public async Task<List<CommonDDLModel>> GetBookGroupDDL(long? businessUnitId)
        {
            try
            {
                List<CommonDDLModel> result = new List<CommonDDLModel>();

                result = await (from b in _dbContext.TblBookGroup
                                where b.IsActive == true && b.IntBusinessUnitId == businessUnitId
                                orderby b.IntBookGroupId ascending
                                select new CommonDDLModel
                                {
                                    id = b.IntBookGroupId,
                                    label = b.StrBookGroupName
                                }).ToListAsync();

                if (result == null)
                    throw new Exception("Book Group not found");

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// GetYearDDL
        /// </summary>
        /// <returns></returns>
        public async Task<List<CommonDDLModel>> GetYearDDL()
        {
            try
            {
                List<CommonDDLModel> result = new List<CommonDDLModel>();

                result = await (from b in _dbContext.TblYear
                                where b.IsActive == true
                                orderby b.IntYearId ascending
                                select new CommonDDLModel
                                {
                                    id = b.IntYearId,
                                    label = b.StrYearNameEnglish
                                }).ToListAsync();

                if (result == null)
                    throw new Exception("Year not found");

                return result;

            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// GetSubjectDDL by Type, SBUTypeId not Needed to pass
        /// </summary>
        /// <param name="sbuTypeId"></param>
        /// <returns></returns>
        public async Task<List<CommonDDLModel>> GetSubjectDDL(long? businessUnitId)
        {
            try
            {
                List<CommonDDLModel> result = new List<CommonDDLModel>();

                result = await (from b in _dbContext.TblSubject
                                where b.IsActive == true && b.IntBusinessUnitId == businessUnitId
                                orderby b.IntSubjectId ascending
                                select new CommonDDLModel
                                {
                                    id = b.IntSubjectId,
                                    label = b.StrSubjectName
                                }).ToListAsync();

                if (result == null)
                    throw new Exception("Subjects not found");

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// GetPaperDDL
        /// </summary>
        /// <returns></returns>
        public async Task<List<DropdownOptionModel>> GetPaperDDL()
        {
            try
            {
                List<DropdownOptionModel> result = new List<DropdownOptionModel>();

                result = await (from b in _dbContext.TblPaper
                                where b.IsActive == true
                                orderby b.IntPaperId ascending
                                select new DropdownOptionModel
                                {
                                    id = b.IntPaperId,
                                    label = b.StrPaperName,
                                    code = b.StrPaperCode
                                }).ToListAsync();

                if (result == null)
                    throw new Exception("Papers not found");

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// GetVolumeDDL
        /// </summary>
        /// <returns></returns>
        public async Task<List<DropdownOptionModel>> GetVolumeDDL()
        {
            try
            {
                List<DropdownOptionModel> result = new List<DropdownOptionModel>();

                result = await (from b in _dbContext.TblVolume
                                where b.IsActive == true
                                orderby b.IntVolumeId ascending
                                select new DropdownOptionModel
                                {
                                    id = b.IntVolumeId,
                                    label = b.StrVolumeName,
                                    code = b.StrVolumeCode
                                }).ToListAsync();

                if (result == null)
                    throw new Exception("Volumes not found");

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// GetPartDDL
        /// </summary>
        /// <returns></returns>
        public async Task<List<DropdownOptionModel>> GetPartDDL()
        {
            try
            {
                List<DropdownOptionModel> result = new List<DropdownOptionModel>();

                result = await (from b in _dbContext.TblPart
                                where b.IsActive == true
                                orderby b.IntPartId ascending
                                select new DropdownOptionModel
                                {
                                    id = b.IntPartId,
                                    label = b.StrPartName,
                                    code = b.StrPartCode
                                }).ToListAsync();

                if (result == null)
                    throw new Exception("Parts not found");

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// GetBonusCateogoryDDL by Type, SBUTypeId not Needed to pass
        /// </summary>
        /// <param name="sbuTypeId"></param>
        /// <returns></returns>
        public async Task<List<CommonDDLModel>> GetBonusCategoryDDL(long? businessUnitId)
        {
            try
            {
                List<CommonDDLModel> result = new List<CommonDDLModel>();

                result = await (from b in _dbContext.TblBonusCategory
                                where b.IsActive == true && b.IntBusinessUnitId == businessUnitId
                                orderby b.IntBonusCategoryId ascending
                                select new CommonDDLModel
                                {
                                    id = b.IntBonusCategoryId,
                                    label = b.StrBonusCategoryName
                                }).ToListAsync();

                if (result == null)
                    throw new Exception("Bonus Categories not found");

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<CommonDDLModel>> GetFinancialYearDDL(long? businessUnitId)
        {
            try
            {
                List<CommonDDLModel> result = new List<CommonDDLModel>();

                result = await (from b in _dbContext.TblFinancialYear
                                where (businessUnitId == 0 || businessUnitId == null || b.IntBusinessUnitId == businessUnitId) && b.IsActive == true
                                orderby b.IntFinancialYearId descending
                                select new CommonDDLModel
                                {
                                    id = b.IntFinancialYearId,
                                    label = b.StrFinancialYear
                                }).AsNoTracking().ToListAsync();

                if (result == null)
                    throw new Exception("Financial Year not found");

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<CommonDDLModel>> GetSubProjectDDL(long? businessUnitId)
        {
            try
            {
                List<CommonDDLModel> result = new List<CommonDDLModel>();

                result = await (from p in _dbContext.TblProject
                                join fy in _dbContext.TblFinancialYear on p.IntFinancialYearId equals fy.IntFinancialYearId
                                where p.IsActive == true && fy.IsActive == true &&
                                      (businessUnitId == null || businessUnitId == 0 || p.IntBusinessUnitId == businessUnitId)
                                orderby p.IntProjectId descending
                                select new CommonDDLModel
                                {
                                    id = p.IntProjectId,
                                    label = p.StrProjectNameEnglish + " - " + fy.StrFinancialYear
                                }).AsNoTracking().ToListAsync();

                if (result == null)
                    throw new Exception("Yearly SubProject not found");

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<CommonDDLModel>> GetCountryDDL(long? countryId)
        {
            try
            {
                List<CommonDDLModel> result = new List<CommonDDLModel>();

                result = await (from p in _dbContext.TblCountry
                                where p.IsActive == true && (countryId == null || countryId == 0 || p.IntCountryId == countryId)
                                orderby p.IntCountryId ascending
                                select new CommonDDLModel
                                {
                                    id = p.IntCountryId,
                                    label = p.StrCountryName + " [" + p.StrCountryCode + "]"
                                }).AsNoTracking().ToListAsync();

                if (result == null)
                    throw new Exception("Yearly SubProject not found");

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<CommonDDLModel>> GetPublisherDDL(long? countryId, long? bookSourceId)
        {
            try
            {
                List<CommonDDLModel> result = new List<CommonDDLModel>();

                result = await (from p in _dbContext.TblPublisher
                                where p.IsActive == true && (countryId == 0 || countryId == null || p.IntCountryId == countryId) && p.IntBookSourceId == bookSourceId
                                orderby p.IntPublisherId ascending
                                select new CommonDDLModel
                                {
                                    id = p.IntPublisherId,
                                    label = p.StrPublisherName,
                                }).AsNoTracking().ToListAsync();

                if (result == null)
                    throw new Exception("Yearly SubProject not found");

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<CommonDDLModel>> GetBookSizeDDL()
        {
            try
            {
                List<CommonDDLModel> result = new List<CommonDDLModel>();

                result = await (from bz in _dbContext.TblBookSize
                                where bz.IsActive == true
                                orderby bz.IntBookSizeId ascending
                                select new CommonDDLModel
                                {
                                    id = bz.IntBookSizeId,
                                    label = bz.StrBookSizeDimensions,
                                }).AsNoTracking().ToListAsync();

                if (result == null)
                    throw new Exception("Book Size not found");

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<CommonDDLModel>> GetPaperSizeDDL()
        {
            try
            {
                List<CommonDDLModel> result = new List<CommonDDLModel>();

                result = await (from bz in _dbContext.TblPaperSize
                                where bz.IsActive == true
                                orderby bz.IntPaperSizeId ascending
                                select new CommonDDLModel
                                {
                                    id = bz.IntPaperSizeId,
                                    label = bz.StrPaperSizeDimensions,
                                }).AsNoTracking().ToListAsync();

                if (result == null)
                    throw new Exception("Paper Size not found");

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<CommonDDLModel>> GetBookPlanTaskDDL(long? businessUnitId)
        {
            try
            {
                List<CommonDDLModel> result = new List<CommonDDLModel>();

                result = await (from bp in _dbContext.TblBookPlanTask
                                where bp.IsActive == true && (businessUnitId == 0 || businessUnitId == null || bp.IntBusinessUnitId == businessUnitId)
                                orderby bp.IntBookPlanTaskId ascending
                                select new CommonDDLModel
                                {
                                    id = bp.IntBookPlanTaskId,
                                    label = bp.StrBookPlanTaskName,
                                }).AsNoTracking().ToListAsync();

                if (result == null)
                    throw new Exception("Book Plan Task Size not found");

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<CommonDDLModel>> GetBookPlanSubTaskDDL(long? businessUnitId, long? bookPlanTaskId)
        {
            try
            {
                List<CommonDDLModel> result = new List<CommonDDLModel>();

                result = await (from bp in _dbContext.TblBookPlanSubTask
                                where bp.IsActive == true && (bookPlanTaskId == 0 || bookPlanTaskId == null || bp.IntBookPlanTaskId == bookPlanTaskId)
                                && (businessUnitId == 0 || businessUnitId == null || bp.IntBusinessUnitId == businessUnitId)
                                orderby bp.IntBookPlanSubTaskId ascending
                                select new CommonDDLModel
                                {
                                    id = bp.IntBookPlanSubTaskId,
                                    label = bp.StrBookPlanSubTaskName,
                                }).AsNoTracking().ToListAsync();

                if (result == null)
                    throw new Exception("Book Plan Sub Task Size not found");

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<CommonDDLModel>> GetPauseReasonDDL()
        {
            try
            {
                List<CommonDDLModel> result = new List<CommonDDLModel>();

                result = await (from pr in _dbContext.TblPauseReason
                                where pr.IsActive == true
                                orderby pr.IntPauseReasonId ascending
                                select new CommonDDLModel
                                {
                                    id = pr.IntPauseReasonId,
                                    label = pr.StrPauseReasonName,
                                }).AsNoTracking().ToListAsync();

                if (result == null)
                    throw new Exception("Pause Reason not found");

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<CommonDDLModel>> GetBookPlanUnitDDL()
        {
            try
            {
                List<CommonDDLModel> result = new List<CommonDDLModel>();

                result = await (from u in _dbContext.TblBookPlanUnit
                                where u.IsActive == true
                                orderby u.IntBookPlanUnitId ascending
                                select new CommonDDLModel
                                {
                                    id = u.IntBookPlanUnitId,
                                    label = u.StrBookPlanUnitName,
                                }).AsNoTracking().ToListAsync();

                if (result == null)
                    throw new Exception("Book Plan Unit not found");

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<DropdownOptionModel>> GetAgreementIdDDL()
        {
            try
            {
                List<DropdownOptionModel> result = new List<DropdownOptionModel>();

                result = await (from a in _dbContext.TblAgreementHeader
                                where a.IsActive == true
                                orderby a.IntAgreementHeaderId descending
                                select new DropdownOptionModel
                                {
                                    id = a.IntAgreementHeaderId,
                                    label = a.StrAgreemenName + " [" + a.StrAgreementId + "]",
                                    code = a.StrAgreementId

                                }).AsNoTracking().ToListAsync();

                if (result == null)
                    throw new Exception("Agreement not found");

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<DropdownOptionModel>> GetWorkOrderUserDDL(long? agreementId, long? businessUnitId)
        {
            try
            {
                // Fetch the setting value
                var writerEmploymentIdsSetting = await _dbContext.TblGlobalSettings
                    .Where(gs => gs.StrSettingkey == "outsource_writer_natureofemployment_ids")
                    .Select(gs => gs.StrSettingValue)
                    .FirstOrDefaultAsync();

                if (string.IsNullOrEmpty(writerEmploymentIdsSetting))
                {
                    throw new Exception("Writer employment IDs setting not found in global_settings");
                }

                // Parse JSON array to List<long>
                var writerEmploymentIds = JsonSerializer.Deserialize<List<long>>(writerEmploymentIdsSetting);
                if (writerEmploymentIds == null || !writerEmploymentIds.Any())
                {
                    throw new Exception("Writer employment IDs setting is invalid or empty");
                }

                var query = from user in _dbContext.TblUserInfo
                            where user.IsActive == true && writerEmploymentIds.Contains((long)user.IntNatureOfEmploymentId)                                 
                            join agreementUser in _dbContext.TblAgreementUserRow
                                on user.IntUserId equals agreementUser.IntUserId into agreementUserGroup
                            from agreement in (
                                from au in agreementUserGroup
                                where au.IsActive == true
                                join ah in _dbContext.TblAgreementHeader
                                    on au.IntAgreementHeaderId equals ah.IntAgreementHeaderId
                                where ah.IsActive == true
                                select ah
                            ).DefaultIfEmpty()
                            select new
                            {
                                User = user,
                                Agreement = agreement
                            };

                if (agreementId.HasValue && agreementId.Value == 0)
                {
                    query = query.Where(q => q.Agreement != null);
                }
                else if (agreementId.HasValue)
                {
                    query = query.Where(q => q.Agreement == null || q.Agreement.IntAgreementHeaderId == agreementId.Value);
                }

                var result = await query
                    .Where(q => businessUnitId == null || businessUnitId == 0 || q.User.IntBusinessUnitId == businessUnitId)
                    .OrderBy(q => q.User.IntUserId)
                    .Select(q => new DropdownOptionModel
                    {
                        id = q.User.IntUserId,
                        label = q.User.StrUserFullName + " [" + q.User.StrEmployeeId + "]",
                        code = q.Agreement != null ? q.Agreement.StrAgreementId : "N/A"
                    })
                    .AsNoTracking()
                    .ToListAsync();

                if (result == null || !result.Any())
                {
                    return new List<DropdownOptionModel>();
                }

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<CommonDDLModel>> GetBookCoverDDL(string? type)
        {
            try
            {
                List<CommonDDLModel> result = new List<CommonDDLModel>();

                result = await (from c in _dbContext.TblBookCover
                                where c.IsActive == true
                                && (string.IsNullOrEmpty(type) || c.StrType.Trim().ToLower()== type.Trim().ToLower())
                                orderby c.IntBookCoverId ascending
                                select new CommonDDLModel
                                {
                                    id = c.IntBookCoverId,
                                    label = c.StrBookCoverName,
                                }).AsNoTracking().ToListAsync();

                if (result == null)
                    throw new Exception("Book Cover not found");

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<CommonDDLModel>> GetBookBindingTypeDDL()
        {
            try
            {
                List<CommonDDLModel> result = new List<CommonDDLModel>();

                result = await (from t in _dbContext.TblBookBindingType
                                where t.IsActive == true
                                orderby t.IntBookBindingTypeId ascending
                                select new CommonDDLModel
                                {
                                    id = t.IntBookBindingTypeId,
                                    label = t.StrBookBindingTypeName,
                                }).AsNoTracking().ToListAsync();

                if (result == null)
                    throw new Exception("Book Binding Type not found");

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<CommonDDLModel>> GetBookSettingsDDL()
        {
            try
            {
                List<CommonDDLModel> result = new List<CommonDDLModel>();

                result = await (from s in _dbContext.TblBookSettings
                                where s.IsActive == true
                                orderby s.IntBookSettingsId ascending
                                select new CommonDDLModel
                                {
                                    id = s.IntBookSettingsId,
                                    label = s.StrBookSettingsName,
                                }).AsNoTracking().ToListAsync();

                if (result == null)
                    throw new Exception("Book Settings not found");

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<DropdownOptionModel>> GetAllBookByParameters(string? bookCode, string? mainBookCode, long? businessUnitId, long? bookClassId, long? bookCategoryId, long? bookTypeId, long? editionYearId, long? examYearId, long? subjectId, long? paperId, long? volumeId, long? partId, long? bookGroupId, long? bookOptionId, long? bookModeId, long? rndSectionId, long? projectSeriesId, long? subProjectId, long? printColorId, long? bonusCategoryId)
        {
            try
            {
                List<DropdownOptionModel> result = new List<DropdownOptionModel>();

                result = await (from b in _dbContext.TblBookInfo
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


                                where (b.IsActive == true && b.IsStatus == true)
                                && (businessUnitId == null || b.IntBusinessUnitId == businessUnitId)
                                && (bookClassId == null || b.IntBookClassId == bookClassId)
                                && (bookCategoryId == null || b.IntBookCategoryId == bookCategoryId)
                                && (bookTypeId == null || b.IntBookTypeId == bookTypeId)
                                && (editionYearId == null || b.IntEditionYearId == editionYearId)
                                && (examYearId == null || b.IntExamYearId == examYearId)
                                && (subjectId == null || b.IntSubjectId == subjectId)
                                && (paperId == null || b.IntPaperId == paperId)
                                && (volumeId == null || b.IntVolumeId == volumeId)
                                && (partId == null || b.IntPartId == partId)
                                && (bookGroupId == null || b.IntBookGroupId == bookGroupId)
                                && (bookOptionId == null || b.IntBookOptionId == bookOptionId)
                                && (bookModeId == null || b.IntBookModeId == bookModeId)
                                && (rndSectionId == null || b.IntRnDsectionId == rndSectionId)
                                && (projectSeriesId == null || b.IntProjectSeriesId == projectSeriesId)
                                && (subProjectId == null || b.IntSubProjectId == subProjectId)
                                && (printColorId == null || b.IntPrintColor == printColorId)
                                && (bonusCategoryId == null || b.IntBonusCategoryId == bonusCategoryId)
                                && (string.IsNullOrEmpty(bookCode) || b.StrBookCode.ToLower().Trim().Contains(bookCode.ToLower().Trim()))
                                && (string.IsNullOrEmpty(mainBookCode) || b.StrBookCode.ToLower().Trim().Contains(mainBookCode.ToLower().Trim()))
                                && b.IsGroupBook == false
                                orderby b.IntBookId descending

                                select new DropdownOptionModel
                                {
                                    id = b.IntBookId,
                                    label = b.StrBookCode,
                                    code = new tblGetBookInfoDto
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
                                        BookSourceName = b.IntBookSourceId == 1 ? "Own Source" : b.IntBookSourceId == 2 ? "Imported" : b.IntBookSourceId == 3 ? "Other Publisher" : null,
                                        CountryId = b.IntCountryId,
                                        CountryName = _dbContext.TblCountry.Where(c => c.IntCountryId == b.IntCountryId).Select(c => c.StrCountryName).FirstOrDefault(),
                                        PublisherId = b.IntPublisherId,
                                        PublisherName = (b.IntPublisherId != null || b.IntPublisherId != 0) ? (_dbContext.TblPublisher.Where(c => c.IntPublisherId == b.IntPublisherId).Select(c => c.StrPublisherName).FirstOrDefault()) : null,

                                    }
                                }).AsNoTracking().ToListAsync();

                if (result == null)
                    throw new Exception("Book not found");

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }
        
        public async Task<List<CommonDDLModel>> GetWriterBillNoDDL(long? writerUserId, long? businessUnitId)
        {
            try
            {
                List<CommonDDLModel> result = new List<CommonDDLModel>();

                result = await (from s in _dbContext.TblWriterBillGeneration
                                join b in _dbContext.TblBookInfo on s.StrBookCode equals b.StrBookCode
                                where s.IsActive == true 
                                && (writerUserId == 0 || writerUserId == null || s.IntWriterUserId == writerUserId)
                                && (businessUnitId == 0 || businessUnitId == null || b.IntBusinessUnitId == businessUnitId)
                                orderby s.IntWriterBillGenerationId descending
                                select new CommonDDLModel
                                {
                                    id = s.IntWriterBillGenerationId,
                                    label = s.StrWriterBillGenerationNo,
                                }).AsNoTracking().ToListAsync();

                if (result == null)
                    throw new Exception("Writer Bill No not found");

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<CommonDDLModel>> GetWorkorderNoDDL(long? writerUserId, long? businessUnitId)
        {
            try
            {
                List<CommonDDLModel> result = new List<CommonDDLModel>();

                result = await (from w in _dbContext.TblWorkOrderSubTask
                                join b in _dbContext.TblBookInfo on w.StrBookCode equals b.StrBookCode
                                where w.IsActive == true
                                && (writerUserId == 0 || writerUserId == null || w.IntSubTaskAssigneeUserId == writerUserId)
                                && (businessUnitId == 0 || businessUnitId == null || b.IntBusinessUnitId == businessUnitId)
                                orderby w.IntWorkOrderSubTaskId descending
                                select new CommonDDLModel
                                {
                                    id = w.IntWorkOrderSubTaskId,
                                    label = w.StrWorkOrderNo,
                                }).AsNoTracking().ToListAsync();

                if (result == null)
                    throw new Exception("Work Order No not found");

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
