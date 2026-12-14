using AFP.DTOS.DTOs.UserDtos.ApprovalFlowDto;
using AFP.Fusion.Procurment.Repository.Interface.IRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ALF_Fusion.Controllers.Procurment
{
    [Route("api/[controller]")]
    [ApiController]
    public class CSApprovalController : ControllerBase
    {
        private readonly IComparativeStatementApprovalRepository _csApprovallRepository;
        public CSApprovalController(IComparativeStatementApprovalRepository csApprovallRepository)
        {
            _csApprovallRepository = csApprovallRepository;
        }

        [HttpPost]
        [Route("ApprovalProcessCS")]
        public async Task<IActionResult> ApprovalProcessCS(tblApprovalProcessCSDto Info)
        {
            try
            {
                var rusult = await _csApprovallRepository.ApprovalProcessCSInfo(Info);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetUserFlowCSInfo")]
        public async Task<IActionResult> GetUserFlowCSInfo(long userId)
        {
            try
            {
                var result = await _csApprovallRepository.GetUserFlowCSInfo(userId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }



        [HttpGet]
        [Route("GetUserFlowCSInfoHistory")]
        public async Task<IActionResult> GetUserFlowCSInfoHistory(long userId)
        {
            try
            {
                var result = await _csApprovallRepository.GetUserFlowCSInfoHistory(userId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("GetFlowCSInfoLog")]
        public async Task<IActionResult> GetFlowCSInfoLog(long instanceId)
        {
            try
            {
                var result = await _csApprovallRepository.GetFlowCSInfoLog(instanceId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        
        [HttpGet]
        [Route("GetAllCSStatus")]
        public async Task<IActionResult> GetAllRequsitionStatus()
        {
            try
            {
                var result = await _csApprovallRepository.GetAllCSStatus();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("GetApprovedAllUnitCSInfo")]
        public async Task<IActionResult> GetApprovedAllUnitCSInfo(int? busiUnitId=null)
        {
            try
            {
                var result = await _csApprovallRepository.GetApprovedAllUnitCSInfoAsync(busiUnitId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }


        


    }
}
