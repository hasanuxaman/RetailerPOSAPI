using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.DTOs.RnDDtos.PastingOrderDto;
using AFP.DTOS.DTOs.RnDDtos.BookApprovalDto;
using AFP.DTOS.DTOs.RnDDtos.BookPlanDto;
using AFP.DTOS.DTOs.RnDDtos.PastingOrderDto;
using AFP.DTOS.DTOs.RnDDtos.WorkOrderDto;


namespace AFP.Fusion.RnD.Interface.IRnDRepository
{
    public interface IBookWorkOrderRepository
    {
        public Task<MessageResponseModel> CreateRndWriterAgreement(tblCreateRndWriterAgreementDto agreement);
        public Task<List<tblGetRndWriterAgreementDto>> GetRndWriterAgreementById(string? agreementId);
        public Task<MessageResponseModel> UpdateRndWriterAgreement(tblCreateRndWriterAgreementDto agreement);
        public Task<MessageResponseModel> RemoveRndWriterAgreementDetails(tblRemoveRndWriterAgreementDetailsDto removeAgreement);
        public Task<MessageResponseModel> UpdateRndWriterAgreementUser(tblUpdateRndWriterAgreementUserDto agreementUser);
        public Task<MessageResponseModel> RemoveRndWriterAgreementUser(tblUpdateRndWriterAgreementUserDto agreementUser);
        public Task<MessageResponseModel> CreateWorkOrder(tblCreateWorkOrderDto workOrder);
        public Task<List<tblGetWorkOrderSubTaskDto>> GetWorkOrderSubTaskByCode(string bookCode, long? userId);
        public Task<List<tblGetWorkOrderSubTaskDto>> GetWorkOrderSubTaskList(long? businessUnitId, long userId);
        public Task<MessageResponseModel> UpdateWorkOrderSubTaskStatus(tblUpdateWorkOrderSubTaskStatusDto workOrderStatus);
        public Task<List<tblGetWorkOrderSubTaskDto>> GetWorkOrderSubTaskHistoryList(long? businessUnitId, long userId);
        public Task<List<tblSubTaskLogDto>> GetWorkOrderSubTaskLogs(long bookPlanWorkSubTaskId, string bookCode, long workOrderSubTaskId);
        public Task<MessageResponseModel> CreateBookPastingOrder(tblCreateBookPastingOrderDto pastingOrder);
        public Task<List<tblGetPastingOrderBookListDto>> GetPastingOrderBookList(long? businessUnitId, long? userId);
        public Task<List<tblReleaseForProductionDto>> GetReleaseForProductionBookInfo(long? businessUnitId, long? userId);
        public Task<MessageResponseModel> UpdateReleaseForProduction(tblUpdateReleaseForProductionDto releaseBook);
        public Task<List<tblGetPastingOrderBookInfoDto>> GetMyFinalizedBookInfo(long? businessUnitId, long? userId);
        public Task<List<tblGetBookPastingOrderDto>> GetBookPastingOrderById(string? bookCode, long? pastingOrderId);
        public Task<List<tblGetPastingOrderBookInfoDto>> GetAllFinalizedBookInfo(string? bookCode);
        public Task<List<tblGetBillGenereationSubTaskDto>> GetWorkOrderBillGeneration(long? businessUnitId,long userId);
        public Task<MessageResponseModel> GenerateWriterBill(tblWriterBillGenerationDto generatBill);
        public Task<List<tblGetWriterBillGenerationDto>> GetGeneratedWriterBill(long? businessUnitId, long? userId);
        public Task<tblWriterCurrentBalanceDto> GetWriterCurrentBalance(long writerUserId, long? businessUnitId);
        public  Task<MessageResponseModel> CreateWriterPayment(tblCreateWriterPaymentDto writerPayment);
        public Task<tblGetPaymentRequestByIdDto> GetPaymentRequestById(long paymentRequestId, string? paymentRequestNo);
        public Task<MessageResponseModel> UpdateWriterPayment(tblUpdateWriterPaymentDto writerPaymentDto);
        public Task<List<tblGetPaymentRequestDto>> GetPaymentRequest(long userId, long? businessUnitId, string? flowCode);
        public Task<List<tblGetPaymentRequestDto>> GetAllPaymentRequestStatus();
        public Task<List<tblGetBookPaymentRequestHistoryDto>> GetPaymentRequestHistory(long userId, string flowCode);
        public Task<List<tblApprovalLogDto>> GetPaymentRequestInfoLog(long paymentRequestId);
        public Task<MessageResponseModel> PaymentRequestApprovalProcess(tblWriterPaymentRequestApprovalDto writerPayment);
        public Task<List<tblWriterTransactionStatementDto>> GetWriterTransactionStatement(long? businessUnitId);
        public Task<List<tblWriterWiseTransactionStatementDto>> GetWriterTransactionStatementById(long writerId, long? businessUnitId, DateTime? startDate = null, DateTime? endDate = null);
    }
}
