using AFP.DTOS.DTOs.Procurment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.Fusion.Procurment.Service.IService
{
    public interface IContactPersonService 
    {
        Task AddContactPersonsAsync(List<ContactPersonDto> contactPersons, string vendorCode);

    }
}
