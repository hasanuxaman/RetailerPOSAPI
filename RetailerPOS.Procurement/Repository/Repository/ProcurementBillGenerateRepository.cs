using AFP.DATA.DbContexts;
using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.Procurment;
using AFP.Fusion.Procurment.Repository.Interface.IRepository;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AFP.Fusion.Procurment.Repository.Repository
{
    public class ProcurementBillGenerateRepository : IProcurementBillGenerateRepository
    {
        private readonly ALFGRPDB _context;

        public ProcurementBillGenerateRepository(ALFGRPDB context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProcurementBillGenerateDto>> GetAll()
        {
            var data = await _context.TblProcurementBillGenerate.ToListAsync();
            return data.Select(d => new ProcurementBillGenerateDto
            {
                BillId = d.IntBillId,
                BillCode = d.StrBillCode,
                VendorName = d.StrVendorName,
                ReceivedQty = (decimal)d.DecReceivedQty,
                ReceivedAmount = (decimal)d.DecReceivedAmount,
                IsActive = (bool)d.IsActive
            });
        }

        public async Task<ProcurementBillGenerateDto> GetById(int id)
        {
            var data = await _context.TblProcurementBillGenerate
                .FirstOrDefaultAsync(x => x.IntBillId == id);
            if (data == null) return null;

            return new ProcurementBillGenerateDto
            {
                BillId = data.IntBillId,
                BillCode = data.StrBillCode,
                VendorName = data.StrVendorName,
                ReceivedQty = (decimal)data.DecReceivedQty,
                ReceivedAmount = (decimal)data.DecReceivedAmount,
                IsActive = (bool)data.IsActive
            };
        }

        public async Task Add(ProcurementBillGenerateDto entity)
        {
            var model = new TblProcurementBillGenerate
            {
                IntBillId = entity.BillId,
                StrBillCode = entity.BillCode,
                StrVendorName = entity.VendorName,
                DecReceivedQty = entity.ReceivedQty,
                DecReceivedAmount = entity.ReceivedAmount,
                IsActive = entity.IsActive
            };

            await _context.TblProcurementBillGenerate.AddAsync(model);
            var result = await _context.SaveChangesAsync();

            //if (result > 0)
            //{
            //    switch (model.IntRequisitionTypeOrFor)
            //    {
            //        case 1:
            //            await _storeOrGodownApprovalRepository.CreateStoreApprovalFlow("F112", entity);
            //            break;
            //        case 2:
            //            await _storeOrGodownApprovalRepository.CreateStoreApprovalFlow("F113", entity);
            //            break;
            //        case 3:
            //            await _storeOrGodownApprovalRepository.CreateStoreApprovalFlow("F114", entity);
            //            break;
            //        default:
            //            throw new InvalidOperationException("Invalid RequisitionTypeId.");
            //    }
            //}


        }

        public async Task Update(ProcurementBillGenerateDto entity)
        {
            var model = await _context.TblProcurementBillGenerate
                .FirstOrDefaultAsync(x => x.IntBillId == entity.BillId);

            if (model != null)
            {
                model.StrBillCode = entity.BillCode;
                model.StrVendorName = entity.VendorName;
                model.DecReceivedQty = entity.ReceivedQty;
                model.DecReceivedAmount = entity.ReceivedAmount;
                model.IsActive = entity.IsActive;

                _context.Entry(model).State = EntityState.Modified;
                await _context.SaveChangesAsync();
            }
        }

        public async Task Delete(int id)
        {
            var entity = await _context.TblProcurementBillGenerate
                .FirstOrDefaultAsync(x => x.IntBillId == id);

            if (entity != null)
            {
                _context.TblProcurementBillGenerate.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
