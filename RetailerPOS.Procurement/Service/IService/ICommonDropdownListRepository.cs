using AFP.DTOS.DTOs.CommonDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.Fusion.Procurment.Service.IService
{
    public interface ICommonDropdownListService
    {
        Task<List<CommonProcurmentDDLDto>> GetCommonDropdownDataAsync();
    }
}
