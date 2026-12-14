using AFP.DTOS.DTOs.CommonDtos;
using AFP.Fusion.Procurment.Service.IService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.Fusion.Procurment.Service.Services
{
    public class CommonDropdownListService : ICommonDropdownListService
    {
        public Task<List<CommonProcurmentDDLDto>> GetCommonDropdownDataAsync()
        {
            throw new NotImplementedException();
        }
    }
}
