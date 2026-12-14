using AFP.DTOS.DTOs.UserDtos.ApprovalFlowDto;
using AFP.Fusion.Procurment.Repository.Interface.IRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ALF_Fusion.Controllers.Procurment
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentRequestApprovalController : ControllerBase
    {
        private readonly IPaymentRequistApprovalRepository _paymentApprovallRepository;
        public PaymentRequestApprovalController(IPaymentRequistApprovalRepository paymentApprovallRepository)
        {
            _paymentApprovallRepository = paymentApprovallRepository;
        }

        [HttpPost]
        [Route("ApprovalProcessPaymentRequistInfo")]
        public async Task<IActionResult> ApprovalProcessPaymentRequistInfo(tblApprovalProcessDto Info)
        {
            try
            {
                var rusult = await _paymentApprovallRepository.ApprovalProcessPaymentRequistInfo(Info);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetUserFlowPaymentRequistInfo")]
        public async Task<IActionResult> GetUserFlowPaymentRequistInfo(long userId)
        {
            try
            {
                var result = await _paymentApprovallRepository.GetUserFlowPaymentRequistInfo(userId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }



        [HttpGet]
        [Route("GetUserFlowPaymentRequistInfoHistory")]
        public async Task<IActionResult> GetUserFlowPaymentRequistInfoHistory(long userId)
        {
            try
            {
                var result = await _paymentApprovallRepository.GetUserFlowPaymentRequistInfoHistory(userId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("GetFlowPaymentRequistInfoLog")]
        public async Task<IActionResult> GetFlowPaymentRequistInfoLog(long instanceId)
        {
            try
            {
                var result = await _paymentApprovallRepository.GetFlowPaymentRequistInfoLog(instanceId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }


        [HttpGet]
        [Route("GetAllPaymentRequistStatus")]
        public async Task<IActionResult> GetAllPaymentRequistStatus()
        {
            try
            {
                var result = await _paymentApprovallRepository.GetAllPaymentRequistStatus();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("GetApprovedAllUnitPaymentRequistInfoAsync")]
        public async Task<IActionResult> GetApprovedAllUnitPaymentRequistInfoAsync()
        {
            try
            {
                var result = await _paymentApprovallRepository.GetApprovedAllUnitPaymentRequistInfoAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }


        [HttpGet]
        [Route("GetApprovedAllPaymentRequistByUnitInfo")]
        public async Task<IActionResult> GetApprovedAllPaymentRequistByUnitInfo(int? busiUnitId)
        {
            try
            {
                var result = await _paymentApprovallRepository.GetApprovedByUnitPaymentRequistInfoAsync(busiUnitId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
    }
}
