using AFP.Fusion.RnD.Interface.IRnDRepository;
using Microsoft.AspNetCore.Mvc;

namespace ALF_Fusion.Controllers.RnD
{
    [ApiController]
    [Route("api/[controller]")]
    public class RnDDDLController : ControllerBase
    {
        private static IRnDRepositoryDDL _rndDDL = default!;

        public RnDDDLController(IRnDRepositoryDDL rnDRepositoryDDL)
        {
            _rndDDL = rnDRepositoryDDL;
        }

        [HttpGet]
        [Route("GetBufferBookCodeDDL")]
        public async Task<IActionResult> GetBufferBookCodeDDL(string? bookCode, long? businessUnitId)
        {
            try
            {
                var rusult = await _rndDDL.GetBufferBookCodeDDL(bookCode, businessUnitId);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get Business Unit By Type DDL, SBUTypeId Not Needed to pass
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetBusinessUnitByTypeIdDDL")]
        public async Task<IActionResult> GetBusinessUnitByTypeIdDDL(long? sbuTypeId)
        {
            try
            {
                var rusult = await _rndDDL.GetBusinessUnitByTypeIdDDL(sbuTypeId);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get Edition Type DDL, SBUTypeId not Needed to pass
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetBookOptionDDL")]
        public async Task<IActionResult> GetBookOptionDDL(long? businessUnitId)
        {
            try
            {
                var result = await _rndDDL.GetBookOptionDDL(businessUnitId);
                return Ok(result);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get Book Mode Type DDL, SBUTypeId not Needed to pass
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetBookModeDDL")]
        public async Task<IActionResult> GetBookModeDDL(long? businessUnitId)
        {
            try
            {
                var result = await _rndDDL.GetBookModeDDL(businessUnitId);
                return Ok(result);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get RnDSection DDL, SBUTypeId not Needed to pass
        /// </summary>
        /// <param name="sbuTypeId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetRnDSectionDDL")]
        public async Task<IActionResult> GetRnDSectionDDL(long? businessUnitId)
        {
            try
            {
                var result = await _rndDDL.GetRnDSectionDDL(businessUnitId);
                return Ok(result);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get Project Series DDL, SBUTypeId not needed to pass
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetProjectSeriesDDL")]
        public async Task<IActionResult> GetProjectSeriesDDL(long? businessUnitId)
        {
            try
            {
                var result = await _rndDDL.GetProjectSeriesDDL(businessUnitId);
                return Ok(result);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get Book Category DDL, SBUTypeId not needed to pass
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetBookCategoryDDL")]
        public async Task<IActionResult> GetBookCategoryDDL(long? businessUnitId)
        {
            try
            {
                var result = await _rndDDL.GetBookCategoryDDL(businessUnitId);
                return Ok(result);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get Book Class DDL, SBUTypeId not needed to pass
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetBookClassDDL")]
        public async Task<IActionResult> GetBookClassDDL(long? businessUnitId)
        {
            try
            {
                var result = await _rndDDL.GetBookClassDDL(businessUnitId);
                return Ok(result);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get Book Type DDL, SBUTypeId not needed to pass
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetBookTypeDDL")]
        public async Task<IActionResult> GetBookTypeDDL(long? businessUnitId)
        {
            try
            {
                var result = await _rndDDL.GetBookTypeDDL(businessUnitId);
                return Ok(result);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get Book Group DDL, SBUTypeId not needed to pass
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetBookGroupDDL")]
        public async Task<IActionResult> GetBookGroupDDL(long? businessUnitId)
        {
            try
            {
                var result = await _rndDDL.GetBookGroupDDL(businessUnitId);
                return Ok(result);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetYearDDL")]
        public async Task<IActionResult> GetYearDDL()
        {
            try
            {
                var result = await _rndDDL.GetYearDDL();
                return Ok(result);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get Subject DDL, SBUTypeId not needed to pass
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetSubjectDDL")]
        public async Task<IActionResult> GetSubjectDDL(long? businessUnitId)
        {
            try
            {
                var result = await _rndDDL.GetSubjectDDL(businessUnitId);
                return Ok(result);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get Paper DDL
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetPaperDDL")]
        public async Task<IActionResult> GetPaperDDL()
        {
            try
            {
                var result = await _rndDDL.GetPaperDDL();
                return Ok(result);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get Volume DDL
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetVolumeDDL")]
        public async Task<IActionResult> GetVolumeDDL()
        {
            try
            {
                var result = await _rndDDL.GetVolumeDDL();
                return Ok(result);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get Part DDL
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetPartDDL")]
        public async Task<IActionResult> GetPartDDL()
        {
            try
            {
                var result = await _rndDDL.GetPartDDL();
                return Ok(result);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get Bonus Category DDL, SBUTypeId not needed to pass
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetBonusCategoryDDL")]
        public async Task<IActionResult> GetBonusCategoryDDL(long? businessUnitId)
        {
            try
            {
                var result = await _rndDDL.GetBonusCategoryDDL(businessUnitId);
                return Ok(result);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetFinancialYearDDL")]
        public async Task<IActionResult> GetFinancialYearDDL(long? businessUnitId)
        {
            try
            {
                var result = await _rndDDL.GetFinancialYearDDL(businessUnitId);
                return Ok(result);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetSubProjectDDL")]
        public async Task<IActionResult> GetSubProjectDDL(long? businessUnitId)
        {
            try
            {
                var result = await _rndDDL.GetSubProjectDDL(businessUnitId);
                return Ok(result);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetCountryDDL")]
        public async Task<IActionResult> GetCountryDDL(long? countryId)
        {
            try
            {
                var result = await _rndDDL.GetCountryDDL(countryId);
                return Ok(result);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetPublisherDDL")]
        public async Task<IActionResult> GetPublisherDDL(long? countryId, long? bookSourceId)
        {
            try
            {
                var result = await _rndDDL.GetPublisherDDL(countryId, bookSourceId);
                return Ok(result);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetBookSizeDDL")]
        public async Task<IActionResult> GetBookSizeDDL()
        {
            try
            {
                var result = await _rndDDL.GetBookSizeDDL();
                return Ok(result);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetPaperSizeDDL")]
        public async Task<IActionResult> GetPaperSizeDDL()
        {
            try
            {
                var result = await _rndDDL.GetPaperSizeDDL();
                return Ok(result);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetBookPlanTaskDDL")]
        public async Task<IActionResult> GetBookPlanTaskDDL(long? businessUnitId)
        {
            try
            {
                var result = await _rndDDL.GetBookPlanTaskDDL(businessUnitId);
                return Ok(result);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetBookPlanSubTaskDDL")]
        public async Task<IActionResult> GetBookPlanSubTaskDDL(long? businessUnitId, long? bookPlanTaskId)
        {
            try
            {
                var result = await _rndDDL.GetBookPlanSubTaskDDL(businessUnitId, bookPlanTaskId);
                return Ok(result);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetPauseReasonDDL")]
        public async Task<IActionResult> GetPauseReasonDDL()
        {
            try
            {
                var result = await _rndDDL.GetPauseReasonDDL();
                return Ok(result);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetBookPlanUnitDDL")]
        public async Task<IActionResult> GetBookPlanUnitDDL()
        {
            try
            {
                var result = await _rndDDL.GetBookPlanUnitDDL();
                return Ok(result);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetAgreementIdDDL")]
        public async Task<IActionResult> GetAgreementIdDDL()
        {
            try
            {
                var result = await _rndDDL.GetAgreementIdDDL();
                return Ok(result);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetWorkOrderUserDDL")]
        public async Task<IActionResult> GetWorkOrderUserDDL(long? agreementId, long? businessUnitId)
        {
            try
            {
                var result = await _rndDDL.GetWorkOrderUserDDL(agreementId, businessUnitId);
                return Ok(result);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetBookCoverDDL")]
        public async Task<IActionResult> GetBookCoverDDL(string? type)
        {
            try
            {
                var result = await _rndDDL.GetBookCoverDDL(type);
                return Ok(result);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetBookBindingTypeDDL")]
        public async Task<IActionResult> GetBookBindingTypeDDL()
        {
            try
            {
                var result = await _rndDDL.GetBookBindingTypeDDL();
                return Ok(result);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetBookSettingsDDL")]
        public async Task<IActionResult> GetBookSettingsDDL()
        {
            try
            {
                var result = await _rndDDL.GetBookSettingsDDL();
                return Ok(result);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetAllBookByParameters")]
        public async Task<IActionResult> GetAllBookByParameters(string? bookCode, string? mainBookCode, long? businessUnitId, long? bookClassId, long? bookCategoryId, long? bookTypeId, long? editionYearId, long? examYearId, long? subjectId, long? paperId, long? volumeId, long? partId, long? bookGroupId, long? bookOptionId, long? bookModeId, long? rndSectionId, long? projectSeriesId, long? subProjectId, long? printColorId, long? bonusCategoryId)
        {
            try
            {
                var result = await _rndDDL.GetAllBookByParameters(bookCode, mainBookCode, businessUnitId, bookClassId, bookCategoryId, bookTypeId, editionYearId, examYearId, subjectId, paperId, volumeId, partId, bookGroupId, bookOptionId, bookModeId, rndSectionId, projectSeriesId, subProjectId, printColorId, bonusCategoryId);
                return Ok(result);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetWriterBillNoDDL")]
        public async Task<IActionResult> GetWriterBillNoDDL(long? writerUserId, long? businessUnitId)
        {
            try
            {
                var result = await _rndDDL.GetWriterBillNoDDL(writerUserId, businessUnitId);
                return Ok(result);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetWorkorderNoDDL")]
        public async Task<IActionResult> GetWorkorderNoDDL(long? writerUserId, long? businessUnitId)
        {
            try
            {
                var result = await _rndDDL.GetWorkorderNoDDL(writerUserId, businessUnitId);
                return Ok(result);
            }
            catch (Exception)
            {
                throw;
            }
        }

    }
}
