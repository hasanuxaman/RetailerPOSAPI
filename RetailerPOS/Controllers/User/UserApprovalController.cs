using AFP.DTOS.DTOs.UserDtos.ApprovalFlowDto;
using AFP.Fusion.User.Interface.IUserRepository;
using Microsoft.AspNetCore.Mvc;

namespace ALF_Fusion.Controllers.User
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserApprovalController : ControllerBase
    {
        private static IUserApprovalRepository _approver = default!;

        public UserApprovalController(IUserApprovalRepository userApproverRepository)
        {
            _approver = userApproverRepository;
        }

        [HttpPost]
        [Route("CreateApprovalFlowStatus")]
        public async Task<IActionResult> CreateApprovalFlowStatus(tblApprovalFlowStatusDto status)
        {
            try
            {
                var rusult = await _approver.CreateApprovalFlowStatus(status);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        [Route("UpdateApprovalFlowStatus")]
        public async Task<IActionResult> UpdateApprovalFlowStatus(tblApprovalFlowStatusDto status)
        {
            try
            {
                var rusult = await _approver.UpdateApprovalFlowStatus(status);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        [Route("DeleteApprovalFlowStatus")]
        public async Task<IActionResult> DeleteApprovalFlowStatus(tblApprovalFlowStatusDto status)
        {
            try
            {
                var rusult = await _approver.DeleteApprovalFlowStatus(status);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetApprovalFlowStatus")]
        public async Task<IActionResult> GetApprovalFlowStatus()
        {
            try
            {
                var rusult = await _approver.GetApprovalFlowStatus();
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        [Route("CreateApprovalFlowList")]
        public async Task<IActionResult> CreateApprovalFlowList(tblCreateApprovalFlowListDto flow)
        {
            try
            {
                var rusult = await _approver.CreateApprovalFlowList(flow);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetApprovalFlowListById")]
        public async Task<IActionResult> GetApprovalFlowListById(long flowId)
        {
            try
            {
                var rusult = await _approver.GetApprovalFlowListById(flowId);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        [Route("UpdateApprovalFlowList")]
        public async Task<IActionResult> UpdateApprovalFlowList(tblGetApprovalFlowListByIdDto flow)
        {
            try
            {
                var rusult = await _approver.UpdateApprovalFlowList(flow);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetApprovalFlowSteps")]
        public async Task<IActionResult> GetApprovalFlowSteps(long flowId)
        {
            try
            {
                var rusult = await _approver.GetApprovalFlowSteps(flowId);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetApprovalFlowList")]
        public async Task<IActionResult> GetApprovalFlowList()
        {
            try
            {
                var rusult = await _approver.GetApprovalFlowList();
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        [Route("CreateApprovalFlowStepsRelation")]
        public async Task<IActionResult> CreateApprovalFlowStepsRelation(tblCreateFlowStepsRowRelationDto row)
        {
            try
            {
                var rusult = await _approver.CreateApprovalFlowStepsRelation(row);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        [Route("UpdateApprovalFlowStepsRelation")]
        public async Task<IActionResult> UpdateApprovalFlowStepsRelation(tblCreateFlowStepsRowRelationDto updateRow)
        {
            try
            {
                var rusult = await _approver.UpdateApprovalFlowStepsRelation(updateRow);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetApprovalFlowRelationList")]
        public async Task<IActionResult> GetApprovalFlowRelationList()
        {
            try
            {
                var rusult = await _approver.GetApprovalFlowRelationList();
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetApprovalFlowRelationById")]
        public async Task<IActionResult> GetApprovalFlowRelationById(long flowId)
        {
            try
            {
                var rusult = await _approver.GetApprovalFlowRelationById(flowId);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
