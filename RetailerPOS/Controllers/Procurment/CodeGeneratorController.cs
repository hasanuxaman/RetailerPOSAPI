using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.CommonDtos;
using AFP.Fusion.Procurment.Repository.Interface.IRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ALF_Fusion.Controllers.Procurment
{
    [Route("api/[controller]")]
    [ApiController]
    public class CodeGeneratorController : ControllerBase
    {
        private readonly ICodeGeneratorService _codeGeneratorService;

        public CodeGeneratorController(ICodeGeneratorService codeGeneratorService)
        {
            _codeGeneratorService = codeGeneratorService;
        }


        [HttpPost]
        [Route("GenericGenerateCode_")]
        public async Task<IActionResult> GenerateCode(string prefix, string businessUnit, string department)
        {
            try
            {
               
                var code = await _codeGeneratorService.GenerateCodeAsync<TblRequisition>(prefix, businessUnit, department);

                return Ok(new { Code = code });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost]
        [Route("GenericGenerateCode")]
        public async Task<IActionResult> GenerateCode([FromBody] CodeGenerator request)
        {
            try
            {
                
                var code = await _codeGeneratorService.GenerateCodeAsync<TblRequisition>(prefix: request.Prefix, businessUnit: request.BusinessUnit, department: request.Department);

                return Ok(new { Code = code });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }


    }
}
