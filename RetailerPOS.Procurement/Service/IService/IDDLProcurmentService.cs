using AFP.DATA.DbContexts.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.Fusion.Procurment.Service.IService
{
    public interface IDDLProcurmentService
    {
        Task<IEnumerable<TblProduct>> GetProductsAsync();
        Task<IEnumerable<TblBusinessTypes>> GetBusinessTypesAsync();
        Task<IEnumerable<TblMarketplace>> GetMarketplacesAsync();
        Task<IEnumerable<TblProcurementType>> GetProcurementTypesAsync();
        Task<IEnumerable<TblItemGroup>> GetItemGroupsAsync();
        Task<IEnumerable<TblItemCategory>> GetItemCategoriesAsync();
    }
}
