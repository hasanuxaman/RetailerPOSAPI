using AFP.DTOS.DTOs.RnDDtos.AdjustmentDto;
using AFP.Fusion.RnD.Interface.IRnDRepository;
using Microsoft.AspNetCore.Mvc;

namespace ALF_Fusion.Controllers.RnD
{
    [ApiController]
    [Route("api/[controller]")]
    public class RndAdjustmentController : ControllerBase
    {
        private static IRndAdjustmentRepository _adjustment = default!;

        public RndAdjustmentController(IRndAdjustmentRepository rndAdjustment)
        {
            _adjustment = rndAdjustment;
        }

        [HttpPost]
        [Route("UpdateRndAdjustment")]
        public async Task<IActionResult> CreateRndAdjustment(tblCreateAdjustmentDto adjustment)
        {
            try
            {
                var result = await _adjustment.CreateRndAdjustment(adjustment);
                return Ok(result);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        [Route("AdjustmentRequestApprovalProcess")]
        public async Task<IActionResult> AdjustmentRequestApprovalProcess(tblAdjustmentApprovalProcessDto adjustmentProcess)
        {
            try
            {
                var result = await _adjustment.AdjustmentRequestApprovalProcess(adjustmentProcess);
                return Ok(result);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetRndAdjustmentRequest")]
        public async Task<IActionResult> GetRndAdjustmentRequest(long userId, long? businessUnitId, string? flowCode, string? adjustmentType)
        {
            try
            {
                var result = await _adjustment.GetRndAdjustmentRequest(userId, businessUnitId, flowCode, adjustmentType);
                return Ok(result);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetAdjustmentLog")]
        public async Task<IActionResult> GetAdjustmentLog(long adjustmentFlowId, string adjustmentType)
        {
            try
            {
                var result = await _adjustment.GetAdjustmentLog(adjustmentFlowId, adjustmentType);
                return Ok(result);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
