using AFP.DTOS.DTOs.UserDtos.ApprovalFlowDto;
using AFP.Fusion.Procurment.Repository.Interface.IRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ALF_Fusion.Controllers.Procurment
{
    [Route("api/[controller]")]
    [ApiController]
    public class RequsitionApprovalController : ControllerBase
    {
        private readonly IRequsitionApprovallRepository _requsitionApprovallRepository;
        public RequsitionApprovalController(IRequsitionApprovallRepository requsitionApprovallRepository)
        {
            _requsitionApprovallRepository = requsitionApprovallRepository;
        }

        [HttpPost]
        [Route("ApprovalProcessRequsition")]
        public async Task<IActionResult> ApprovalProcessRequsition(tblApprovalProcessPurchaseRequsitionDto Info)
        {
            try
            {
                var rusult = await _requsitionApprovallRepository.ApprovalProcessRequsiInfo(Info);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetUserFlowRequsitionInfo")]
        public async Task<IActionResult> GetUserFlowRequsitionInfo(long userId)
        {
            try
            {
                var result = await _requsitionApprovallRepository.GetUserFlowRequesitionInfo(userId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

       

        [HttpGet]
        [Route("GetUserFlowRequesitionInfoHistory")]
        public async Task<IActionResult> GetUserFlowRequesitionInfoHistory(long userId)
        {
            try
            {
                var result = await _requsitionApprovallRepository.GetUserFlowRequesitionInfoHistory(userId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("GetFlowRequesitionInfoLog")]
        public async Task<IActionResult> GetFlowRequesitionInfoLog(long instanceId)
        {
            try
            {
                var result = await _requsitionApprovallRepository.GetFlowRequesitionInfoLog(instanceId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }


        [HttpGet]
        [Route("GetAllRequsitionStatus")]
        public async Task<IActionResult> GetAllRequsitionStatus()
        {
            try
            {
                var result = await _requsitionApprovallRepository.GetAllRequsitionStatus();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("GetApprovedAllUnitRequsitionInfo")]
        public async Task<IActionResult> GetApprovedAllUnitRequsitionInfo()
        {
            try
            {
                var result = await _requsitionApprovallRepository.GetApprovedAllUnitRequsitionInfoAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }


        [HttpGet]
        [Route("GetApprovedAllByUnitRequsitionInfo")]
        public async Task<IActionResult> GetApprovedAllByUnitRequsitionInfo( int? busiUnitId)
        {
            try
            {
                var result = await _requsitionApprovallRepository.GetApprovedByUnitRequsitionInfoAsync( busiUnitId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }



    }
}
