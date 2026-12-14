using AFP.DATA.DbContexts;
using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.Procurment;
using AFP.Fusion.Procurment.Repository.Interface.IRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.CompilerServices.RuntimeHelpers;

namespace AFP.Fusion.Procurment.Repository.Repository
{
    public class GRNRepository : IGRNRepository
    {
        private readonly ALFGRPDB _context;
        private readonly IProcurementBillGenerateApprovalRepository _procurementBillApprovalRepository;


        public GRNRepository(ALFGRPDB context, IProcurementBillGenerateApprovalRepository procurementBillApprovalRepository)
        {
            _context = context;
            _procurementBillApprovalRepository = procurementBillApprovalRepository;
        }

        public async Task CreateAsync(GRNDto grn)
        {
            var entity = ToEntity(grn);
            await _context.TblGoodsReciveNumber.AddAsync(entity);
            await _context.SaveChangesAsync();
            //var Bill = MapFromGrn(entity);
            var IntRequisitionTypeOrFor = await _context.TblRequisitionApproved.Where(r => r.StrRequisitionCode == grn.PrnoOrPrcode).Select(s => s.IntRequesitionTypeOrForId).FirstOrDefaultAsync();

            if (IntRequisitionTypeOrFor == 1 ) {
                _ = await _procurementBillApprovalRepository.CreateBillApprovalFlow("F106", entity);
            }
            else if (IntRequisitionTypeOrFor == 2) 
            {
                _ = await _procurementBillApprovalRepository.CreateBillApprovalFlow("F107", entity);
            }
            else if (IntRequisitionTypeOrFor == 3)
            {
                _ = await _procurementBillApprovalRepository.CreateBillApprovalFlow("F108", entity);
            }



        }

        public async Task UpdateAsync(GRNDto grn)
        {
            var entity = await _context.TblGoodsReciveNumber.FindAsync(grn.Grnid); 
            if (entity != null)
            {
                _context.TblGoodsReciveNumber.Update(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<GRNDto>?> GetAllAsync()
        {
            var entities = await _context.TblGoodsReciveNumber.ToListAsync();

            return entities == null || !entities.Any()
                ? null
                : entities.Select(ToDto).ToList();
        }

        public async Task<IEnumerable<GRNToBillDto>?> GetAllGRNTOBillAsync()
        {
            var entities = await _context.TblGoodsReciveNumber.ToListAsync();

            if (entities == null || !entities.Any())
                return null;

            return entities.Select(GRNToBillDto).ToList();
        }

        public async Task<GRNDto> GetByIdAsync(int id)
        {
            var entity = await _context.TblGoodsReciveNumber.FindAsync(id);

            return entity == null ? null : ToDto(entity);
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.TblGoodsReciveNumber.FindAsync(id);
            if (entity != null)
            {
                _context.TblGoodsReciveNumber.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }


        public static TblProcurementBillGenerate MapFromGrn(TblGoodsReciveNumber grn)
        {
            if (grn == null)
                return null;

            return new TblProcurementBillGenerate
            {
                StrGrncode = grn.Grncode,  // GRN কোড ম্যাপ করা হচ্ছে
                StrPrcode = grn.IntPrnoOrPrcode, // PR কোড
                DecReceivedQty = grn.StrReceivedQuantity, // প্রাপ্ত পরিমাণ
                DecReceivedAmount = grn.StrReceivedQuantityAmount, // মোট পরিমাণের মূল্য
                IsActive = grn.IsActive,
                CreateBy = grn.IntCreateBy,
                UpdateBy = grn.IntUpdateBy,
                CreateDate = grn.CreatedDate,
                UpdateDate = grn.UpdatedDate
            };
        }

        // Map from TblGoodsReciveNumber to GRNDto
        public  GRNDto ToDto(TblGoodsReciveNumber entity)
            {
                if (entity == null)
                    return null;

                return new GRNDto
                {
                    Grnid = entity.IntGrnid,
                    Grncode= entity.Grncode,
                    CsId = entity.IntCsId,
                    PoNumberOrPocode = entity.IntPoNumberOrPocode,
                    PrnoOrPrcode = entity.IntPrnoOrPrcode,
                    Qastatus = entity.IntQastatus,
                    ReceivedQuantity = entity.StrReceivedQuantity,
                    ReceivedQuantityAmount = entity.StrReceivedQuantityAmount,
                    Rfqid = entity.IntRfqid,
                    IsActive = entity.IsActive,
                    Cscode = entity.Cscode,
                    Rfqcode = entity.Rfqcode,
                    UpdateBy = entity.IntUpdateBy ?? 0 
                };
            }

            
            public  TblGoodsReciveNumber ToEntity(GRNDto dto)
            {
                if (dto == null)
                    return null;

                return new TblGoodsReciveNumber
                {
                    IntGrnid = dto.Grnid,
                    Grncode = dto.Grncode,
                    IntCsId = dto.CsId,
                    IntPoNumberOrPocode = dto.PoNumberOrPocode,
                    IntPrnoOrPrcode = dto.PrnoOrPrcode,
                    IntQastatus = dto.Qastatus,
                    StrReceivedQuantity = dto.ReceivedQuantity,
                    StrReceivedQuantityAmount = dto.ReceivedQuantityAmount,
                    IntRfqid = dto.Rfqid,
                    IsActive = dto.IsActive,
                    Cscode = dto.Cscode,
                    Rfqcode = dto.Rfqcode,
                    IntUpdateBy = dto.UpdateBy
                };
            }

        public TblGoodsReciveNumber GRNToBill(GRNDto dto)
        {
            if (dto == null)
                return null;

            return new TblGoodsReciveNumber
            {
                IntGrnid = dto.Grnid,
                Grncode = dto.Grncode,
                IntCsId = dto.CsId,
                IntPoNumberOrPocode = dto.PoNumberOrPocode,
                IntPrnoOrPrcode = dto.PrnoOrPrcode,
                IntQastatus = dto.Qastatus,
                StrReceivedQuantity = dto.ReceivedQuantity,
                StrReceivedQuantityAmount = dto.ReceivedQuantityAmount,
                IntRfqid = dto.Rfqid,
                IsActive = dto.IsActive,
                Cscode = dto.Cscode,
                Rfqcode = dto.Rfqcode,
                IntUpdateBy = dto.UpdateBy
            };
        }

        public  GRNToBillDto GRNToBillDto(TblGoodsReciveNumber entity)
        {
            if (entity == null)
                return null;

            return new GRNToBillDto
            {
                Grnid = entity.IntGrnid,
                Grncode = entity.Grncode,
                CsId = entity.IntCsId,
                Cscode = entity.Cscode,
                Poid = entity.Poid,
                PoNumberOrPocode = entity.IntPoNumberOrPocode,
                Prid = entity.Prid,
                PrnoOrPrcode = entity.IntPrnoOrPrcode,
                Qastatus = entity.IntQastatus,
                ReceivedQuantity = entity.StrReceivedQuantity,
                ReceivedQuantityAmount = entity.StrReceivedQuantityAmount,
                Rfqid = entity.IntRfqid,
                Rfqcode = entity.Rfqcode,
                UpdateBy = entity.IntUpdateBy,
                IsActive = entity.IsActive
            };
        }

     
        public  TblGoodsReciveNumber GRNBillToEntity(GRNToBillDto dto)
        {
            if (dto == null)
                return null;

            return new TblGoodsReciveNumber
            {
                IntGrnid = dto.Grnid,
                Grncode = dto.Grncode,
                IntCsId = dto.CsId,
                Cscode = dto.Cscode,
                Poid = dto.Poid,
                IntPoNumberOrPocode = dto.PoNumberOrPocode,
                Prid = dto.Prid,
                IntPrnoOrPrcode = dto.PrnoOrPrcode,
                IntQastatus = dto.Qastatus,
                StrReceivedQuantity = dto.ReceivedQuantity,
                StrReceivedQuantityAmount = dto.ReceivedQuantityAmount,
                IntRfqid = dto.Rfqid,
                Rfqcode = dto.Rfqcode,
                IntUpdateBy = dto.UpdateBy,
                IsActive = dto.IsActive
            };
        }


    }
}
