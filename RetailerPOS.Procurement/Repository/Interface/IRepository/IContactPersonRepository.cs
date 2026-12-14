using AFP.DATA.DbContexts.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.Fusion.Procurment.Repository.Interface.IRepository
{
    public interface IContactPersonRepository
    {
        Task AddRangeAsync(List<TblContactPerson> contactPersons);
    }
}
