using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.Procurment;
using AFP.Fusion.Procurment.Repository.Interface.IRepository;
using AFP.Fusion.Procurment.Service.IService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.Fusion.Procurment.Service.Services
{
    public class ContactPersonService : IContactPersonService
    {
        private readonly IContactPersonRepository _contactPersonRepository;

        public ContactPersonService(IContactPersonRepository contactPersonRepository)
        {
            _contactPersonRepository = contactPersonRepository;
        }

        public async Task AddContactPersonsAsync(List<ContactPersonDto> contactPersons, string vendorCode)
        {
            // Check if contactPersons is null or empty
            if (contactPersons == null || !contactPersons.Any())
            {
                throw new ArgumentException("No contact persons to add.");
            }

            
            var contactPersonEntities = contactPersons.Select(contact => new TblContactPerson
            {
               StrVendorSupplierCode = vendorCode,
                StrName = contact.Name,
                StrPhoneNumber = contact.PhoneNumber,
                StrEmail = contact.Email,
                StrDesignation=contact.Designation,
                IntCreateBy = 1,
                IntUpdateBy = 1,
                CreateDate = DateTime.Now,
                UpdateDate = DateTime.Now,
                IsActive = true

            }).ToList();

          
            await _contactPersonRepository.AddRangeAsync(contactPersonEntities);
        }
    }
}
