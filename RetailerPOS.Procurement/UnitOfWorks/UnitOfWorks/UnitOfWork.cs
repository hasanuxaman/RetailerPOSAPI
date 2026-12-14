using AFP.DATA.DbContexts;
using AFP.DATA.DbContexts.Models;
using AFP.Fusion.Procurment.Repository.Interface.IRepository;
using AFP.Fusion.Procurment.Repository.Repository;
using AFP.Fusion.Procurment.UnitOfWorks.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Data;

namespace AFP.Fusion.Procurment.UnitOfWorks.UnitOfWorks
{

    //public class UnitOfWork : IUnitOfWork, IDisposable
    //{
    //    private readonly ALFGRPDB _context;

    //    public IRepository<TblVendorSupplier__> VendorSupplierRepository { get; }
    //    public IRepository<TblContactPerson__> ContactPersonRepository { get; }

    //    public UnitOfWork(ALFGRPDB context, IRepository<TblVendorSupplier__> vendorSupplierRepository, IRepository<TblContactPerson__> contactPersonRepository)
    //    {
    //        _context = context;
    //        VendorSupplierRepository = vendorSupplierRepository;
    //        ContactPersonRepository = contactPersonRepository;
    //    }

    //    public async Task<int> SaveChanges()
    //    {
    //        return await _context.SaveChangesAsync();
    //    }

    //    public async Task<IDbContextTransaction> BeginTransactionAsync(IsolationLevel isolationLevel)
    //    {
            
    //        return await _context.Database.BeginTransactionAsync(isolationLevel);
    //    }

        

    //    public void Dispose()
    //    {
    //        _context?.Dispose();
    //    }

    //    public async Task SaveChangesAsync()
    //    {
    //        await _context.SaveChangesAsync();
    //    }
    //}



}
