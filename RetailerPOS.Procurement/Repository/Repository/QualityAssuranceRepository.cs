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
    public class QualityAssuranceRepository : IQualityAssuranceRepository
    {
        private readonly ALFGRPDB _context;

        public QualityAssuranceRepository(ALFGRPDB context)
        {
            _context = context;
        }

      
        public async Task<IEnumerable<QualityAssuranceDto>> GetAllAsync()
        {
            var entities = await _context.TblQualityAssurance.ToListAsync();

            
            var dtos = entities.Select(e => new QualityAssuranceDto
            {
                QAId = e.Qaid,
                RFQId = (int)e.Rfqid,
                CSId = (int)e.Csid,
                POId = (int)e.Poid,
                QAStatus = e.Qastatus,
                Comment = e.Comments,
                UpdateBy = (int)e.UpdateBy,
                IsActive = (bool)e.IsActive
            });

            return dtos;
        }

        public async Task<IEnumerable<QualityAssuranceDto>> GetAllByDepartmentAsync(int UserId)
        {
            // Check if the user is in group 36
            var userGroupExists = await _context.TblUserGroupRow
                .AnyAsync(ugr => ugr.IntUserId == UserId && ugr.IntUserGroupHeaderId == 36);

            if (!userGroupExists)
            {
                return Enumerable.Empty<QualityAssuranceDto>();
            }

            // Get PR IDs created by this user
            var prIds = await _context.TblQualityAssurance
                .Where(qa => qa.Createby == UserId)
                .ToListAsync();  // Load entire QA records

            if (!prIds.Any())
            {
                return Enumerable.Empty<QualityAssuranceDto>();
            }

            // Fetch related data in a single call (Batch Querying)
            var requisitions = await _context.TblRequisitionApproved
                .Where(r => prIds.Select(q => q.Prid).Contains(r.IntRequisitionId))
                .ToDictionaryAsync(r => r.IntRequisitionId);

            //        var requisitions = await _context.TblRequisitionApproved
            //.Where(r => prIds.Select(q => q.Prid).Contains(r.IntRequisitionId))
            //.ToDictionaryAsync(r => r.IntRequisitionId, r => r);

            var rfqCodes = await _context.TblRequestForQuotation
                .Where(rfq => prIds.Select(q => q.Rfqid).Contains(rfq.Rfqid))
                .ToDictionaryAsync(rfq => rfq.Rfqid, rfq => rfq.StrRfqcode);

            var csCodes = await _context.TblComparativeStatementsApproved
                .Where(cs => prIds.Select(q => q.Csid).Contains(cs.IntCsid))
                .ToDictionaryAsync(cs => cs.IntCsid, cs => cs.Cscode);

            var poCodes = await _context.TblPurchaseOrder
                .Where(po => prIds.Select(q => q.Poid).Contains(po.IntId))
                .ToDictionaryAsync(po => po.IntId, po => po.Pocode);

            var businessUnits = await _context.TblBusinessUnit
                .Where(bu => requisitions.Values.Select(r => (long)r.IntBusinessUnitId).Contains(bu.IntBusinessUnitId))
                .ToDictionaryAsync(bu => bu.IntBusinessUnitId, bu => bu.StrCompanyName);

            var products = await _context.TblProducts
                .Where(p => requisitions.Values.Select(r => r.IntProductId).Contains(p.ProductItemId))
                .ToDictionaryAsync(p => p.ProductItemId, p => p.ItemName);

            var dtos = prIds.Select(qaEntity =>
            {
                var pr = requisitions.GetValueOrDefault((int)qaEntity.Prid);

                return new QualityAssuranceDto
                {
                    QAId = qaEntity.Qaid,
                    RFQId = (int)qaEntity.Rfqid,
                    RFQCode = rfqCodes.GetValueOrDefault((int)qaEntity.Rfqid),
                    CSId = (int)qaEntity.Csid,
                    CSCode = csCodes.GetValueOrDefault((int)qaEntity.Csid),
                    POId = (int)qaEntity.Poid,
                    POCode = poCodes.GetValueOrDefault((int)qaEntity.Poid),
                    BusinessUnitName = pr != null ? businessUnits.GetValueOrDefault((long)pr.IntBusinessUnitId) : null,
                    ProductName = pr != null ? products.GetValueOrDefault((int)pr.IntProductId) : null,
                    QAStatus = qaEntity.Qastatus,
                    Comment = qaEntity.Comments,
                    UpdateBy = (int)qaEntity.UpdateBy,
                    IsActive = (bool)qaEntity.IsActive
                };
            }).ToList();

            return dtos;
        }

        public async Task<QualityAssuranceDto> GetByIdAsync(int id)
        {
            var entity = await _context.TblQualityAssurance.FindAsync(id);

            if (entity == null) return null;

           
            return new QualityAssuranceDto
            {
                QAId = entity.Qaid,
                RFQId = (int)entity.Rfqid,
                CSId = (int)entity.Csid,
                POId = (int)entity.Poid,
                QAStatus = entity.Qastatus,
                Comment = entity.Comments,
                UpdateBy = (int)entity.UpdateBy,
                IsActive = (bool)entity.IsActive
            };
        }

        
        public async Task AddAsync(QualityAssuranceDto qa)
        {
            
            var entity = new TblQualityAssurance
            {
                //Qaid = qa.QAId,
                Rfqid = qa.RFQId,
                Csid = qa.CSId,
                Prid=qa.
                POId = qa.POId,
                Qastatus = qa.QAStatus,
                Comments = qa.Comment,
                Createby = qa.UpdateBy,
                UpdateBy = qa.UpdateBy,
                CreateDate = DateTime.Now,
                UpdateDate = DateTime.Now,
                IsActive = qa.IsActive
            };

            await _context.TblQualityAssurance.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        
        public async Task UpdateAsync(QualityAssuranceDto qa)
        {
            var entity = await _context.TblQualityAssurance.FindAsync(qa.QAId);

            if (entity != null)
            {
                //entity.Rfqid = qa.RFQId;
                entity.Csid = qa.CSId;
                entity.Poid = qa.POId;
                entity.Prid = qa.PRId;
                entity.Qastatus = qa.QAStatus;
                entity.Comments = qa.Comment;
                entity.Createby = qa.UpdateBy;
                entity.UpdateBy = qa.UpdateBy;
                entity.CreateDate = DateTime.Now;
                entity.UpdateDate = DateTime.Now;
                entity.IsActive = qa.IsActive;
                _context.TblQualityAssurance.Update(entity);
                await _context.SaveChangesAsync();
            }
        }

       
        public async Task DeleteAsync(int id)
        {
            var entity = await _context.TblQualityAssurance.FindAsync(id);

            if (entity != null)
            {
                _context.TblQualityAssurance.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
