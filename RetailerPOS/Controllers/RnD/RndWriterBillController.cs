using AFP.DTOS.DTOs.RnDDtos.WorkOrderBillDto;
using AFP.DTOS.DTOs.RnDDtos.WorkOrderDto;
using AFP.Fusion.RnD.Interface.IRnDRepository;
using Microsoft.AspNetCore.Mvc;

namespace ALF_Fusion.Controllers.RnD
{
    [ApiController]
    [Route("api/[controller]")]
    public class RndWriterBillController : ControllerBase
    {
        private static IRndWriterBillRepository _rndWriterBill = default!;

        public RndWriterBillController(IRndWriterBillRepository rndWriterBillRepository)
        {
            _rndWriterBill = rndWriterBillRepository;
        }

        [HttpGet]
        [Route("GetWriterBillGeneration")]
        public async Task<IActionResult> GetWriterBillGeneration(long userId, string flowCode)
        {
            try
            {
                var rusult = await _rndWriterBill.GetWriterBillGeneration(userId,flowCode);
                return Ok(rusult);

            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        [Route("WriterBillApprovalProcess")]
        public async Task<IActionResult> WriterBillApprovalProcess(tblGenerationWriterBillApprovalProcessDto writerPayment)
        {
            try
            {
                var rusult = await _rndWriterBill.WriterBillApprovalProcess(writerPayment);
                return Ok(rusult);

            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetWriterBillApprovalLog")]
        public async Task<IActionResult> GetWriterBillApprovalLog(long billGenerationFlowId, string? workOrderNo)
        {
            try
            {
                var rusult = await _rndWriterBill.GetWriterBillApprovalLog(billGenerationFlowId, workOrderNo);
                return Ok(rusult);

            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetWriterBillGenerationHistory")]
        public async Task<IActionResult> GetWriterBillGenerationHistory(long userId,string flowCode)
        {
            try
            {
                var rusult = await _rndWriterBill.GetWriterBillGenerationHistory(userId,flowCode);
                return Ok(rusult);

            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}

