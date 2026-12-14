using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.Procurment;
using AFP.Fusion.Procurment.Repository.Interface.IRepository;
using AFP.Fusion.Procurment.Service.IService;
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
public class RequestForQuotationsController : ControllerBase
{
    private readonly IRequestForQuotationRepository _repository;
    private readonly IRFQService _rfqService;
    private readonly ICodeGeneratorService _codeGeneratorService;
    private readonly IRequisitionService _service;

    public RequestForQuotationsController(IRFQService rfqService, IRequestForQuotationRepository repository, ICodeGeneratorService codeGeneratorService, IRequisitionService service)
    {
        _repository = repository;
        _codeGeneratorService = codeGeneratorService;
        _service = service;
        _rfqService = rfqService;
    }

    [HttpGet("GetRequisitions")]
    public async Task<IActionResult> GetMyRequisitions([FromQuery] long userId)
    {
        try
        {
            var requisitions = await _service.GetMyRequisitionsAsync(userId);
            return Ok(new
            {
                success = true,
                message = "Requisitions retrieved successfully.",
                statusCode = 200,
                data = requisitions
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new
            {
                success = false,
                message = ex.Message,
                statusCode = 400
            });
        }
    }

    [HttpGet("GetRFQByID")]
    public async Task<IActionResult> GetRFQByID([FromQuery] int RFQID)
    {
        try
        {
            var requisitions = await _rfqService.GetRFQByIdAsync(RFQID);
            return Ok(new
            {
                success = true,
                message = "Requisitions retrieved successfully.",
                statusCode = 200,
                data = requisitions
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new
            {
                success = false,
                message = ex.Message,
                statusCode = 400
            });
        }
    }

    [HttpGet("GetRFQHistoryByUserId")]
    public async Task<IActionResult> GetRFQ([FromQuery] long userId)
    {
        try
        {
            var requisitions = await _rfqService.GetByUserIdAsync(userId);
            return Ok(new
            {
                success = true,
                message = "RFQ retrieved successfully.",
                statusCode = 200,
                data = requisitions
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new
            {
                success = false,
                message = ex.Message,
                statusCode = 400
            });
        }
    }

    [HttpGet("GetRFQList")]
    public async Task<IActionResult> GetRFQ([FromQuery] int? depId = null, bool IsRFQCompleted = true,bool IsCSCompleted=false)
    {
        try
        {
            var requisitions = await _rfqService.GetRFQHistoryAsync(depId, IsRFQCompleted, IsCSCompleted);
            return Ok(new
            {
                success = true,
                message = "RFQ retrieved successfully.",
                statusCode = 200,
                data = requisitions
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new
            {
                success = false,
                message = ex.Message,
                statusCode = 400
            });
        }
    }


    [HttpPost]
    [Route("CreateRequestForQuotation")]
    public async Task<IActionResult> CreateRequestForQuotation([FromBody] RequestForQutationDto rfq)
    {
        if (rfq == null)
        {
            return BadRequest(new
            {
                success = false,
                message = "Request For Quotation data is null",
                statusCode = 400
            });
        }

        try
        {
            var Prefix = "RFQ";
            var DepAndUnit = await _service.GetRequisitionByIdAsync((int)rfq.PurchaseRequisition);
            if (DepAndUnit == null)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid Purchase Requisition ID",
                    statusCode = 400
                });
            }

            rfq.RFQCode = await _codeGeneratorService.GenerateCodeAsync<TblRequestForQuotation>(Prefix, DepAndUnit.BusinessUnitName, DepAndUnit.DepartmentName);

            var createdRFQ = await _repository.CreateAsync(rfq);
            if (createdRFQ == null)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Failed to create Request For Quotation",
                    statusCode = 400
                });
            }

            return Ok(new
            {
                success = true,
                message = "Request For Quotation created successfully.",
                statusCode = 201
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                success = false,
                message = ex.Message,
                statusCode = 500
            });
        }
    }


    [HttpGet]
    [Route("DDLGetRequisitionForRFQ")]
    public async Task<IActionResult> DDLGetRequisitionForRFQ()
    {
        List<CommonDDLModel> DDLRequisition = await _service.DDLGetRequisitionForRFQ();
        return Ok(DDLRequisition);
    }

    [HttpGet]
    [Route("DDLGetVendorForRFQ")]
    public async Task<IActionResult> DDLGetVendorForRFQ()
    {
        List<CommonDDLModel> DDLVendor = await _service.DDLGetVendorForRFQ();
        return Ok(DDLVendor);
    }

    [HttpGet]
    [Route("GetAllRequestForQuotations")]
    public async Task<IActionResult> GetAllRequestForQuotations()
    {
        var rfqs = await _repository.GetAllAsync();
        return Ok(new
        {
            success = true,
            message = "Request For Quotations retrieved successfully.",
            statusCode = 200,
            data = rfqs
        });
    }

    [HttpGet]
    [Route("GetRequestForQuotationByCode")]
    public async Task<IActionResult> GetRequestForQuotationByCode(string RFQCode)
    {
        var rfq = await _repository.GetByIdAsync(RFQCode);

        if (rfq == null)
        {
            return NotFound(new
            {
                success = false,
                message = $"Request For Quotation with code {RFQCode} not found.",
                statusCode = 404
            });
        }

        return Ok(new
        {
            success = true,
            message = "Request For Quotation retrieved successfully.",
            statusCode = 200,
            data = rfq
        });
    }

    [HttpPost]
    [Route("UpdateRequestForQuotation")]
    public async Task<IActionResult> UpdateRequestForQuotation([FromBody] RequestForQutationDto dto)
    {
        if (dto == null)
        {
            return BadRequest(new
            {
                success = false,
                message = "Request For Quotation data is null",
                statusCode = 400
            });
        }

        var isUpdated = await _repository.UpdateAsync(dto);
        if (!isUpdated)
        {
            return NotFound(new
            {
                success = false,
                message = "Request For Quotation not found for update.",
                statusCode = 404
            });
        }

        return Ok(new
        {
            success = true,
            message = "Request For Quotation updated successfully.",
            statusCode = 200
        });
    }

   
}
