using AFP.DTOS.DTOs.DTOs.RnDDtos.PastingOrderDto;
using AFP.DTOS.DTOs.RnDDtos.PastingOrderDto;
using AFP.DTOS.DTOs.RnDDtos.WorkOrderDto;
using AFP.Fusion.RnD.Interface.IRnDRepository;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Net.Http.Headers;


namespace ALF_Fusion.Controllers.RnD
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookWorkOrderController : ControllerBase
    {
        private readonly HttpClient _httpClient;
        private static IBookWorkOrderRepository _bookWorkOrder = default!;
        public BookWorkOrderController(IBookWorkOrderRepository bookWorkOrderRepository, HttpClient httpClient)
        {
            _bookWorkOrder = bookWorkOrderRepository;
            _httpClient = httpClient;
        }

        [HttpPost]
        [Route("CreateRndWriterAgreement")]
        public async Task<IActionResult> CreateRndWriterAgreement(tblCreateRndWriterAgreementDto agreement)
        {
            try
            {
                var rusult = await _bookWorkOrder.CreateRndWriterAgreement(agreement);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetRndWriterAgreementById")]
        public async Task<IActionResult> GetRndWriterAgreementById(string? agreementId)
        {
            try
            {
                var rusult = await _bookWorkOrder.GetRndWriterAgreementById(agreementId);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        [Route("UpdateRndWriterAgreement")]
        public async Task<IActionResult> UpdateRndWriterAgreement(tblCreateRndWriterAgreementDto agreement)
        {
            try
            {
                var rusult = await _bookWorkOrder.UpdateRndWriterAgreement(agreement);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        [Route("RemoveRndWriterAgreementDetails")]
        public async Task<IActionResult> RemoveRndWriterAgreementDetails(tblRemoveRndWriterAgreementDetailsDto removeAgreement)
        {
            try
            {
                var rusult = await _bookWorkOrder.RemoveRndWriterAgreementDetails(removeAgreement);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        [Route("UpdateRndWriterAgreementUser")]
        public async Task<IActionResult> UpdateRndWriterAgreementUser(tblUpdateRndWriterAgreementUserDto agreementUser)
        {
            try
            {
                var rusult = await _bookWorkOrder.UpdateRndWriterAgreementUser(agreementUser);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        [Route("RemoveRndWriterAgreementUser")]
        public async Task<IActionResult> RemoveRndWriterAgreementUser(tblUpdateRndWriterAgreementUserDto agreementUser)
        {
            try
            {
                var rusult = await _bookWorkOrder.RemoveRndWriterAgreementUser(agreementUser);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        [Route("CreateWorkOrder")]
        public async Task<IActionResult> CreateWorkOrder(tblCreateWorkOrderDto workOrder)
        {
            try
            {
                var rusult = await _bookWorkOrder.CreateWorkOrder(workOrder);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetWorkOrderSubTaskByCode")]
        public async Task<IActionResult> GetWorkOrderSubTaskByCode(string bookCode, long? userId)
        {
            try
            {
                var rusult = await _bookWorkOrder.GetWorkOrderSubTaskByCode( bookCode, userId);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetWorkOrderSubTaskList")]
        public async Task<IActionResult> GetWorkOrderSubTaskList(long? businessUnitId, long userId)
        {
            try
            {
                var result = await _bookWorkOrder.GetWorkOrderSubTaskList(businessUnitId, userId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost]
        [Route("UpdateWorkOrderSubTaskStatus")]
        public async Task<IActionResult> UpdateWorkOrderSubTaskStatus(tblUpdateWorkOrderSubTaskStatusDto workOrderStatus)
        {
            try
            {
                var result = await _bookWorkOrder.UpdateWorkOrderSubTaskStatus(workOrderStatus);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet]
        [Route("GetWorkOrderSubTaskHistoryList")]
        public async Task<IActionResult> GetWorkOrderSubTaskHistoryList(long? businessUnitId, long userId)
        {
            try
            {
                var result = await _bookWorkOrder.GetWorkOrderSubTaskHistoryList(businessUnitId, userId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet]
        [Route("GetWorkOrderSubTaskLogs")]
        public async Task<IActionResult> GetWorkOrderSubTaskLogs(long bookPlanWorkSubTaskId, string bookCode, long workOrderSubTaskId)
        {
            try
            {
                var result = await _bookWorkOrder.GetWorkOrderSubTaskLogs(bookPlanWorkSubTaskId,  bookCode, workOrderSubTaskId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpPost]
        [Route("CreateBookPastingOrder")]
        public async Task<IActionResult> CreateBookPastingOrder(tblCreateBookPastingOrderDto pastingOrder)
        {
            try
            {
                var result = await _bookWorkOrder.CreateBookPastingOrder(pastingOrder);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet]
        [Route("GetPastingOrderBookList")]
        public async Task<IActionResult> GetPastingOrderBookList(long? businessUnitId, long? userId)
        {
            try
            {
                var result = await _bookWorkOrder.GetPastingOrderBookList(businessUnitId, userId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet]
        [Route("GetReleaseForProductionBookInfo")]
        public async Task<IActionResult> GetReleaseForProductionBookInfo(long? businessUnitId, long? userId)
        {
            try
            {
                var result = await _bookWorkOrder.GetReleaseForProductionBookInfo(businessUnitId, userId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost]
        [Route("UpdateReleaseForProduction")]
        public async Task<IActionResult> UpdateReleaseForProduction(tblUpdateReleaseForProductionDto releaseBook)
        {
            try
            {
                var result = await _bookWorkOrder.UpdateReleaseForProduction(releaseBook);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet]
        [Route("GetMyFinalizedBookInfo")]
        public async Task<IActionResult> GetMyFinalizedBookInfo(long? businessUnitId, long? userId)
        {
            try
            {
                var result = await _bookWorkOrder.GetMyFinalizedBookInfo(businessUnitId, userId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet]
        [Route("GetBookPastingOrderById")]
        public async Task<IActionResult> GetBookPastingOrderById(string? bookCode, long? pastingOrderId)
        {
            try
            {
                var result = await _bookWorkOrder.GetBookPastingOrderById(bookCode, pastingOrderId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet]
        [Route("GetAllFinalizedBookInfo")]
        public async Task<IActionResult> GetAllFinalizedBookInfo(string? bookCode)
        {
            try
            {
                var result = await _bookWorkOrder.GetAllFinalizedBookInfo(bookCode);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet]
        [Route("GetWorkOrderBillGeneration")]
        public async Task<IActionResult> GetWorkOrderBillGeneration(long? businessUnitId,long userId)
        {
            try
            {
                var result = await _bookWorkOrder.GetWorkOrderBillGeneration(businessUnitId, userId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost]
        [Route("GenerateWriterBill")]
        public async Task<IActionResult> GenerateWriterBill(tblWriterBillGenerationDto generatBill)
        {
            try
            {
                var result = await _bookWorkOrder.GenerateWriterBill(generatBill);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet]
        [Route("GetGeneratedWriterBill")]
        public async Task<IActionResult> GetGeneratedWriterBill(long? businessUnitId, long? userId)
        {
            try
            {
                var result = await _bookWorkOrder.GetGeneratedWriterBill(businessUnitId, userId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet]
        [Route("GetWriterCurrentBalance")]
        public async Task<IActionResult> GetWriterCurrentBalance([Required]long writerUserId, long? businessUnitId)
        {
            try
            {
                var result = await _bookWorkOrder.GetWriterCurrentBalance(writerUserId, businessUnitId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost]
        [Route("CreateWriterPayment")]
        public async Task<IActionResult> CreateWriterPayment(tblCreateWriterPaymentDto writerPayment)
        {
            try
            {
                var result = await _bookWorkOrder.CreateWriterPayment(writerPayment);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet]
        [Route("GetPaymentRequestById")]
        public async Task<IActionResult> GetPaymentRequestById(long paymentRequestId, string? paymentRequestNo)
        {
            try
            {
                var result = await _bookWorkOrder.GetPaymentRequestById(paymentRequestId, paymentRequestNo);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost]
        [Route("UpdateWriterPayment")]
        public async Task<IActionResult> UpdateWriterPayment(tblUpdateWriterPaymentDto writerPaymentDto)
        {
            try
            {
                var result = await _bookWorkOrder.UpdateWriterPayment(writerPaymentDto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet]
        [Route("GetPaymentRequest")]
        public async Task<IActionResult> GetPaymentRequest(long userId, long? businessUnitId, string? flowCode)
        {
            try
            {
                var result = await _bookWorkOrder.GetPaymentRequest(userId, businessUnitId, flowCode);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet]
        [Route("GetAllPaymentRequestStatus")]
        public async Task<IActionResult> GetAllPaymentRequestStatus()
        {
            try
            {
                var result = await _bookWorkOrder.GetAllPaymentRequestStatus();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet]
        [Route("GetPaymentRequestHistory")]
        public async Task<IActionResult> GetPaymentRequestHistory(long userId, string flowCode)
        {
            try
            {
                var result = await _bookWorkOrder.GetPaymentRequestHistory(userId, flowCode);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }


        [HttpGet]
        [Route("GetPaymentRequestInfoLog")]
        public async Task<IActionResult> GetPaymentRequestInfoLog(long paymentRequestId)
        {
            try
            {
                var result = await _bookWorkOrder.GetPaymentRequestInfoLog(paymentRequestId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost]
        [Route("PaymentRequestApprovalProcess")]
        public async Task<IActionResult> PaymentRequestApprovalProcess(tblWriterPaymentRequestApprovalDto writerPayment)
        {
            try
            {
                var result = await _bookWorkOrder.PaymentRequestApprovalProcess(writerPayment);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }


        [HttpGet]
        [Route("GetWriterTransactionStatement")]
        public async Task<IActionResult> GetWriterTransactionStatement(long? businessUnitId)
        {
            try
            {
                var result = await _bookWorkOrder.GetWriterTransactionStatement(businessUnitId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet]
        [Route("GetWriterTransactionStatementById")]
        public async Task<IActionResult> GetWriterTransactionStatementById(long writerId,long? businessUnitId, DateTime? startDate = null, DateTime? endDate = null)
        {
            try
            {
                var result = await _bookWorkOrder.GetWriterTransactionStatementById(writerId, businessUnitId, startDate, endDate);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }


        [HttpGet]
        [Route("GetJasperReport")]
        public async Task<IActionResult> GetJasperReport()
        {
            try
            {
                // URL of the JasperReports Server
                string jasperserverUrl = "http://192.168.1.149:8081/jasperserver";
                string reportPath = "/reports/testNayemReport";  // Path to your report on the server
                string outputFormat = "pdf"; // Desired output format: pdf, xls, html, etc.

                // Prepare the request
                string reportUrl = $"{jasperserverUrl}/rest_v2/reports{reportPath}.{outputFormat}";
                var request = new HttpRequestMessage(HttpMethod.Get, reportUrl);

                // Basic Authentication (change to use your credentials)
                var byteArray = System.Text.Encoding.ASCII.GetBytes("jasperadmin:jasperadmin");
                request.Headers.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));

                // Optional: Add report parameters as query string
                var reportParameters = "?param1=value1&param2=value2";
                request.RequestUri = new Uri(reportUrl + reportParameters);

                // Execute the request
                HttpResponseMessage response = await _httpClient.SendAsync(request);

                if (response.IsSuccessStatusCode)
                {
                    // Get the response content (e.g., PDF file)
                    byte[] reportBytes = await response.Content.ReadAsByteArrayAsync();

                    // Return the PDF file to the client
                    return File(reportBytes, "application/pdf", "report.pdf");
                }
                else
                {
                    return BadRequest("Error fetching report: " + response.ReasonPhrase);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }

    }
}
