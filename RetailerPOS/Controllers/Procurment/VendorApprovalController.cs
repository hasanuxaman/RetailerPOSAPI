using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.RnDDtos.BookApprovalDto;
using AFP.Fusion.Procurment.Repository.Interface.IRepository;
using AFP.Fusion.RnD.Interface.IRnDRepository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace ALF_Fusion.Controllers.Procurment
{
    [ApiController]
    [Route("api/[controller]")]
    public class VendorApprovalController : ControllerBase
    {
        private readonly IVendorApprovallRepository _vendorApproval;

        public VendorApprovalController(IVendorApprovallRepository vendorApprovalRepository)
        {
            _vendorApproval = vendorApprovalRepository;
        }

        [HttpGet]
        [Route("GetUserFlowVendorInfo")]
        public async Task<IActionResult> GetUserFlowVendorInfo(long userId, string? flowCode)
        {
            try
            {
                var result = await _vendorApproval.GetUserFlowVendorInfo(userId, flowCode);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("GetApprovedAllUnitVendorOrSupplierInfo")]
        public async Task<IActionResult> GetApprovedAllUnitVendorOrSupplierInfo(bool isVendor)
        {
            try
            {
                var result = await _vendorApproval.GetApprovedAllUnitVendorOrSupplierInfoAsync(isVendor);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }


        [HttpGet]
        [Route("GetApprovedAllByUnitVendorOrSupplierInfo")]
        public async Task<IActionResult> GetApprovedAllByUnitVendorOrSupplierInfo(bool isVendor, int? busiUnitId)
        {
            try
            {
                var result = await _vendorApproval.GetApprovedAllByUnitVendorOrSupplierInfoAsync(isVendor, busiUnitId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("GetApprovedAllVendorAndSupplierInfo")]
        public async Task<IActionResult> GetApprovedAllVendorAndSupplierInfo(bool isVendor)
        {
            try
            {
                var result = await _vendorApproval.GetApprovedAllVendorAndSupplierInfo(isVendor);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("GetUserFlowVendorInfoHistory")]
        public async Task<IActionResult> GetUserFlowVendorInfoHistory(long userId, string? flowCode)
        {
            try
            {
                var result = await _vendorApproval.GetUserFlowVendorInfoHistory(userId, flowCode);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("GetVendorInfoLog")]
        public async Task<IActionResult> GetVendorInfoLog(long instanceId)
        {
            try
            {
                var result = await _vendorApproval.GetVendorInfoLog(instanceId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }


        [HttpGet]
        [Route("GetAllVendorStatus")]
        public async Task<IActionResult> GetAllVendorStatus()
        {
            try
            {
                var result = await _vendorApproval.GetAllVendorStatus();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
    }
}


