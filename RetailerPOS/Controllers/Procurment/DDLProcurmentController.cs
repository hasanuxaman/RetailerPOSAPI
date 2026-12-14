using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.CommonDtos;
using AFP.Fusion.Procurment.Service.IService;
using Microsoft.AspNetCore.Mvc;


namespace ALF_Fusion.Controllers.Procurment
{
    [Route("api/[controller]")]
    [ApiController]
    public class DDLProcurmentController : ControllerBase
    {
        private readonly IService<TblBusinessTypes, TblBusinessTypes> _businessTypeService;
        private readonly IService<TblProducts, TblProducts> _productService;
        private readonly IService<TblMarketplace, TblMarketplace> _marketplaceService;
        private readonly IService<TblProcurementType, TblProcurementType> _procurementTypeService;
        private readonly IService<TblItemGroup, TblItemGroup> _itemGroupService;
        private readonly IService<TblItemCategory, TblItemCategory> _itemCategoryService;

        public DDLProcurmentController(
           IService<TblBusinessTypes, TblBusinessTypes> businessTypeService,
           IService<TblProducts, TblProducts> productService,
           IService<TblMarketplace, TblMarketplace> marketplaceService,
           IService<TblProcurementType, TblProcurementType> procurementTypeService,
           IService<TblItemGroup, TblItemGroup> itemGroupService,
           IService<TblItemCategory, TblItemCategory> itemCategoryService)
        {
            _productService = productService;
            _businessTypeService = businessTypeService;
            _marketplaceService = marketplaceService;
            _procurementTypeService = procurementTypeService;
            _itemGroupService = itemGroupService;
            _itemCategoryService = itemCategoryService;
        }

        [HttpGet]
        [Route("GetProductsDDL")]
        public async Task<ActionResult<IEnumerable<TblProduct>>> GetProducts()
        {
            var products = await _productService.GetAllAsync();
            var result = products.Select(p => new CommonDDLModel
            {
                id = p.ProductItemId,
                label = p.ItemName
            });
            return Ok(result);
        }

        [HttpGet]
        [Route("GetBusinessTypesDDL")]
        public async Task<ActionResult<IEnumerable<TblBusinessTypes>>> GetBusinessTypes()
        {
            var businessType = await _businessTypeService.GetAllAsync();
            var result = businessType.Select(b => new CommonDDLModel
            {
                id = b.BusinessTypeId,
                label = b.BusinessTypeName
            });
            return Ok(result);
        }

        [HttpGet]
        [Route("GetMarketPlaceDDL")]
        public async Task<ActionResult<IEnumerable<TblMarketplace>>> GetMarketplace()
        {
            var marketPlace = await _marketplaceService.GetAllAsync();
            var result = marketPlace.Select(b => new CommonDDLModel
            {
                id = b.MarketplaceId,
                label = b.MarketPalceName
            });
            return Ok(result);
        }

        [HttpGet]
        [Route("GetProcurementForDDL")]
        public async Task<ActionResult<IEnumerable<TblProcurementType>>> GetProcurementFor()
        {
            var procurementType = await _procurementTypeService.GetAllAsync();
            var result = procurementType.Select(b => new CommonDDLModelProcurmentType
            {

                id = b.ProcurementTypeId,
                label = b.ProcurementTypeName,
                departmentId = b.DepartmentId
                
            });
            return Ok(result);
        }

        [HttpGet]
        [Route("GetItemGroupDDL")]
        public async Task<ActionResult<IEnumerable<TblItemGroup>>> GetItemGroup()
        {
            var itemGroup = await _itemGroupService.GetAllAsync();
            var result = itemGroup.Select(b => new CommonDDLModel
            {
                id = b.ItemGroupId,
                label = b.ItemGroupName
            });
            return Ok(result);
        }

        [HttpGet]
        [Route("GetItemCategoryDDL")]
        public async Task<ActionResult<IEnumerable<TblItemCategory>>> GetItemCategory()
        {
            var itemCategory = await _itemCategoryService.GetAllAsync();
            var result = itemCategory.Select(b => new CommonDDLModel
            {
                id = b.ItemCategoryId,
                label = b.ItemCategoryName
            });
            return Ok(result);
        }
    }
}



















