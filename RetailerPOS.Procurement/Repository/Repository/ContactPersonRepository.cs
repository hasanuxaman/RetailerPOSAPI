using AFP.DATA.DbContexts;
using AFP.DATA.DbContexts.Models;
using AFP.Fusion.Procurment.Repository.Interface.IRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.AspNetCore.Hosting.Internal.HostingApplication;

namespace AFP.Fusion.Procurment.Repository.Repository
{
    public class ContactPersonRepository :IContactPersonRepository
    {
        private readonly ALFGRPDB _context;

        public ContactPersonRepository(ALFGRPDB context)
        {
            _context = context;
        }

        public async Task AddRangeAsync(List<TblContactPerson> contactPersons)
        {
            
            await _context.TblContactPerson.AddRangeAsync(contactPersons);
            await _context.SaveChangesAsync();
        }
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync(); 
        }
    }
}
