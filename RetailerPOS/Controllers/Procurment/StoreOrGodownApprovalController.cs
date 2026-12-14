using AFP.DTOS.DTOs.UserDtos.ApprovalFlowDto;
using AFP.Fusion.Procurment.Repository.Interface.IRepository;
using AFP.Fusion.Procurment.Repository.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ALF_Fusion.Controllers.Procurment
{
    [Route("api/[controller]")]
    [ApiController]
    public class StoreOrGodownApprovalController : ControllerBase
    {
        private readonly IStoreOrGodownApprovalRepository _storeApprovallRepository;
        public StoreOrGodownApprovalController(IStoreOrGodownApprovalRepository storeApprovallRepository)
        {
            _storeApprovallRepository = storeApprovallRepository;
        }

        [HttpPost]
        [Route("ApprovalProcessStore")]
        public async Task<IActionResult> ApprovalProcessStore(tblApprovalProcessDto Info)
        {
            try
            {
                var rusult = await _storeApprovallRepository.ApprovalProcessStoreOrGodownInfo(Info);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetUserFlowStoreInfo")]
        public async Task<IActionResult> GetUserFlowStoreInfo(long userId)
        {
            try
            {
                var result = await _storeApprovallRepository.GetUserFlowStoreInfo(userId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }



        [HttpGet]
        [Route("GetUserFlowStroeInfoHistory")]
        public async Task<IActionResult> GetUserFlowStroeInfoHistory(long userId)
        {
            try
            {
                var result = await _storeApprovallRepository.GetUserFlowStroeInfoHistory(userId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("GetFlowStoreInfoLog")]
        public async Task<IActionResult> GetFlowStoreInfoLog(long instanceId)
        {
            try
            {
                var result = await _storeApprovallRepository.GetFlowStoreInfoLog(instanceId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }


        [HttpGet]
        [Route("GetAllStoreStatus")]
        public async Task<IActionResult> GetAllStoreStatus()
        {
            try
            {
                var result = await _storeApprovallRepository.GetAllStoreStatus();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        //[HttpGet]
        //[Route("GetApprovedAllUnitStoreInfoAsync")]
        //public async Task<IActionResult> GetApprovedAllUnitStoreInfoAsync()
        //{
        //    try
        //    {
        //        var result = await _storeApprovallRepository.GetApprovedAllUnitStoreInfoAsync();
        //        return Ok(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        //    }
        //}


        //[HttpGet]
        //[Route("GetApprovedByUnitSyroeInfoAsync")]
        //public async Task<IActionResult> GetApprovedByUnitSyroeInfoAsync(int? busiUnitId)
        //{
        //    try
        //    {
        //        var result = await _storeApprovallRepository.GetApprovedByUnitStoreInfoAsync(busiUnitId);
        //        return Ok(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        //    }
        //}

    }
}
