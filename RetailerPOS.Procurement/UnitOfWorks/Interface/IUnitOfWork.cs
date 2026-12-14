
using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.Procurment;
using AFP.Fusion.Procurment.Repository.Interface.IRepository;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.Fusion.Procurment.UnitOfWorks.Interface
{
    public interface IUnitOfWork : IDisposable
    {
        //IRepository<TblVendorSupplier__> VendorSupplierRepository { get; }
        //IRepository<TblContactPerson__> ContactPersonRepository { get; }
        //Task<IDbContextTransaction> BeginTransactionAsync(IsolationLevel isolationLevel);
        //Task SaveChangesAsync();
    }
}
