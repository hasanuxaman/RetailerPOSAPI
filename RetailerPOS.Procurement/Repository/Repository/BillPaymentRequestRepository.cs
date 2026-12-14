using AFP.DATA.DbContexts;
using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.Procurment;
using AFP.Fusion.Procurment.Repository.Interface.IRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AFP.Fusion.Procurment.Repository.Repository
{
    public class BillPaymentRequestRepository : IBillPaymentRequestRepository
    {
        private readonly ALFGRPDB _context;
        private readonly IPaymentRequistApprovalRepository _paymentRequistApprovalRepository;

        public BillPaymentRequestRepository(ALFGRPDB context, IPaymentRequistApprovalRepository paymentRequistApprovalRepository)
        {
            _context = context;
            _paymentRequistApprovalRepository = paymentRequistApprovalRepository;
        }

        public async Task<IEnumerable<BillPaymentRequestDto>> GetAllAsync()
        {
            return await _context.TblBillPaymentRequest
                                 .Select(entity => BillPaymentRequestMapper.ToDto(entity))
                                 .ToListAsync();
        }

        public async Task<BillPaymentRequestDto> GetByIdAsync(int id)
        {
            var entity = await _context.TblBillPaymentRequest.FindAsync(id);
            return entity != null ? BillPaymentRequestMapper.ToDto(entity) : null;
        }

        public async Task<BillPaymentRequestDto> CreateAsync(BillPaymentRequestDto dto)
        {
           
            var entity = BillPaymentRequestMapper.ToEntity(dto);
            _context.TblBillPaymentRequest.Add(entity);
            await _context.SaveChangesAsync();
           await _paymentRequistApprovalRepository.CreatePaymentRequistApprovalFlow("F106", entity);
            return dto;
        }

        public async Task<bool> UpdateAsync(BillPaymentRequestDto dto)
        {
            var existingItem = await _context.TblBillPaymentRequest.FindAsync(dto.PayReqId);
            if (existingItem == null) return false;

            BillPaymentRequestMapper.UpdateEntity(existingItem, dto);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.TblBillPaymentRequest.FindAsync(id);
            if (entity == null) return false;

            _context.TblBillPaymentRequest.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }

    public static class BillPaymentRequestMapper
    {
        public static BillPaymentRequestDto ToDto(TblBillPaymentRequest entity)
        {
            return new BillPaymentRequestDto
            {
                PayReqId = entity.PayReqId,
                VendorName = entity.VendorName,
                PaymentRequistCode = entity.PaymentRequistCode,
                ProposedAmount = entity.ProposedAmount ?? 0,
                BankName = entity.BankName,
                Comments = entity.Comments,
                UpdateBy = entity.UpdateBy,
                isStatus = entity.IsStatus ?? false,
                isActive = entity.IsActive ?? true
            };
        }

        public static TblBillPaymentRequest ToEntity(BillPaymentRequestDto dto)
        {
            return new TblBillPaymentRequest
            {
                PayReqId = dto.PayReqId,
                VendorName = dto.VendorName,
                PaymentRequistCode = dto.PaymentRequistCode,
                ProposedAmount = dto.ProposedAmount,
                BankName = dto.BankName,
                Comments = dto.Comments,
                UpdateBy = dto.UpdateBy,
                IsStatus = dto.isStatus,
                IsActive = dto.isActive,
                CreateDate = DateTime.Now
            };
        }

        public static void UpdateEntity(TblBillPaymentRequest entity, BillPaymentRequestDto dto)
        {
            entity.VendorName = dto.VendorName;
            entity.PaymentRequistCode = dto.PaymentRequistCode;
            entity.ProposedAmount = dto.ProposedAmount;
            entity.BankName = dto.BankName;
            entity.Comments = dto.Comments;
            entity.UpdateBy = dto.UpdateBy;
            entity.IsStatus = dto.isStatus;
            entity.IsActive = dto.isActive;
            entity.UpdateDate = DateTime.UtcNow;
        }
    }
}