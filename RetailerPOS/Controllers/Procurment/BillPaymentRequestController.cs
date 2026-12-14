using AFP.DTOS.DTOs.Procurment;
using AFP.Fusion.Procurment.Service.IService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ALF_Fusion.Controllers.Procurment
{
    [Route("api/[controller]")]
    [ApiController]
    public class BillPaymentRequestController : ControllerBase
    {
        private readonly IBillPaymentRequestService _service;

        public BillPaymentRequestController(IBillPaymentRequestService service)
        {
            _service = service;
        }

        [HttpGet]
        [Route("GetAllBillPaymentRequest")]
        public async Task<ActionResult<IEnumerable<BillPaymentRequestDto>>> GetAllBillPaymentRequest()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet]
        [Route("GetBillPaymentRequestById")]
        public async Task<ActionResult<BillPaymentRequestDto>> GetBillPaymentRequestById(int id)
        {
            var item = await _service.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpPost]
        [Route("CreateBillPayment")]
        public async Task<ActionResult<BillPaymentRequestDto>> CreateBillPayment(BillPaymentRequestDto entity)
        {
            var createdItem = await _service.CreateAsync(entity);
            return Ok(new
            {
                success = true,
                message = "Payment Requist created successfully.",
                statusCode = 201
            });
        }

        [HttpPost]
        [Route("UpdateBillPayment")]
        public async Task<IActionResult> UpdateBillPayment(int id, BillPaymentRequestDto entity)
        {
            if (id != entity.PayReqId) return BadRequest();
            var updated = await _service.UpdateAsync(entity);
            if (!updated) return NotFound();
            return Ok(new
            {
                success = true,
                message = "Payment Requist Updated successfully.",
                statusCode = 201
            });
        }

        [HttpPost]
        [Route("DeleteBillPayment")]
        public async Task<IActionResult> DeleteBillPayment(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            if (!deleted) return NotFound();
            return Ok(new
            {
                success = true,
                message = "Payment Requist Deleted successfully.",
                statusCode = 201
            });
        }
    }
}
