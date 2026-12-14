using AFP.DATA.DbContexts.Models;
using AFP.DATA.DbContexts;
using AFP.Fusion.Procurment.Repository.Interface.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.Fusion.Procurment.Repository.Repository
{
    public class BusinessTypeRepository : Repository<TblBusinessTypes>, IRepository<TblBusinessTypes>
    {
        public BusinessTypeRepository(ALFGRPDB context) : base(context)
        {
        }
    }
}
