using AFP.DATA.DbContexts;
using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.Procurment;
using AFP.Fusion.Procurment.Repository.Interface.IRepository;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Ocsp;
using System.Runtime.Intrinsics.Arm;

namespace AFP.Fusion.Procurment.Repository.Repository
{
    public class PORepository : IPORepository
    {
        private readonly ALFGRPDB _context;

        public PORepository(ALFGRPDB context)
        {
            _context = context;
        }

        public async Task<VendorSupplierDtoForPO> GetAllVendorAsync(string CSCode)
        {

            var CSVendorCodes = await _context.TblCsflowInstance
                .Where(cs => cs.StrCscode == CSCode && cs.FinalVendor == true)
                .Select(s => s.VendorCode).FirstOrDefaultAsync();
                //.ToListAsync();

           
            if (!CSVendorCodes.Any()) return new VendorSupplierDtoForPO();

            var VendorDetails = await _context.TblComparativeStatements
    .Where(cs => cs.StrVendorCode== CSVendorCodes)
    .Select(s => new
    {
        s.StrVendorName,
        DecDiscount = (decimal?)s.DecDiscount,
        DecTotalPrice = (decimal?)s.DecTotalPrice,
        DecVatAmount = (decimal?)s.DecVatAmount,
        IntPaymentMode = (int?)s.IntPaymentMode,
        DecUnitRate = (decimal?)s.DecUnitRate,
        DecAdditionalCost = (decimal?)s.DecAdditionalCost
    })
    .FirstOrDefaultAsync();

            
            if (VendorDetails == null)
            {
                VendorDetails = new
                {
                    StrVendorName = "",
                    DecDiscount = (decimal?)0,
                    DecTotalPrice = (decimal?)0,
                    DecVatAmount = (decimal?)0,
                    IntPaymentMode = (int?)0,
                    DecUnitRate = (decimal?)0,
                    DecAdditionalCost = (decimal?)0
                };
            }

          
            var businessTypes = await _context.TblBusinessTypes
                .ToDictionaryAsync(bt => bt.BusinessTypeId, bt => bt.BusinessTypeName);


            var vendors = await _context.TblApprovedVendorSuppliers
                .Where(v => v.StrVendorCode == CSVendorCodes)
                .Select(v => new VendorSupplierDtoForPO
                {
                    Id = v.IntId,
                    VendorCode = v.StrVendorCode,
                    BusinessName = v.StrBusinessName,
                    BusinessType = v.IntBusinessType,
                    BusinessTypeName = businessTypes.ContainsKey(v.IntBusinessType) ? businessTypes[v.IntBusinessType] : null,
                    AditionalCost = VendorDetails.DecAdditionalCost,
                    Discount = VendorDetails.DecDiscount,
                    UnitRate = VendorDetails.DecTotalPrice,
                    TotalPrice = VendorDetails.DecVatAmount,
                    VatAmount = VendorDetails.DecVatAmount,
                    PaymentMode = VendorDetails.IntPaymentMode,
                }).FirstOrDefaultAsync();
                //.ToListAsync();

            return vendors;
        }

        public async Task<IEnumerable<PurchaseOrderDto>> GetAllAsync()
        {
            try
            {
                return await (from po in _context.TblPurchaseOrder
                              join req in _context.TblRequisition on po.RequsitionId equals req.IntRequisitionId 
                             

                              join dep in _context.TblProcurementType on (int)req.IntRequesitionTypeOrForId equals dep.ProcurementTypeId 
                              

                              join bt in _context.TblBusinessTypes on po.IntBusinessType equals bt.BusinessTypeId 
                            

                              //join store in _context.TblStoreOrGodown on req.IntStoreNameId equals store.IntStoreOrGodownId 
                            

                                 
                              join bu in _context.TblBusinessUnit on (int)req.IntBusinessUnitId equals bu.IntBusinessUnitId 
                              

                              select new PurchaseOrderDto
                              {
                                  POId = po.IntId,
                                  RequsitionId= (int)po.RequsitionId,
                                  RequsitionCode=  _context.TblRequisitionApproved.Where(r=>r.IntRequisitionId==po.RequsitionId).Select(s=>s.StrRequisitionCode).FirstOrDefault(),
                                  RFQCode=  _context.TblRequestForQuotation.Where(r=>r.IntRequisitionId == po.RequsitionId).Select(s=>s.StrRfqcode).FirstOrDefault(),
                                  RFQId=  _context.TblRequestForQuotation.Where(r=>r.IntRequisitionId == po.RequsitionId).Select(s=>s.Rfqid).FirstOrDefault(),
                                  CSId = po.Csid,
                                  RequsitionDate = req.CreateDate,
                                  BusinessUnitId = req.IntBusinessUnitId,
                                  BusinessUnitName = bu != null ? bu.StrCompanyName : null, 
                                  CSCode = po.Cscode,
                                  POCode = po.Pocode,
                                  VendorCode = po.StrVendorCode,
                                  RequsitionType = dep != null ? dep.ProcurementTypeName : null,
                                  BusinessType = po.IntBusinessType ?? 0,
                                  BusinessTypeName = bt != null ? bt.BusinessTypeName : null,
                                  VendorName = po.StrVendorName,
                                  UnitRate = po.DecUnitRate ?? 0,
                                  TotalPrice = po.DecTotalPrice ?? 0,
                                  AdditionalCost = po.DecAdditionalCost ?? 0,
                                  Discount = po.DecDiscount ?? 0,
                                  Vat = po.DecVat ?? 0,
                                  VatAmount = po.DecVatAmount ?? 0,
                                  NetPrice = po.DecNetPrice ?? 0,
                                  PaymentMode = po.IntPaymentMode ?? 0,
                                  SupplierDeliveryDate = po.DeliveryDate,
                                  Note = po.StrNote,
                                  //StroeName = store != null ? store.StrStoreName : null
                              }).ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                throw;
            }
        }
        public async Task<IEnumerable<PurchaseOrderDto>> GetMyAsync(int userId)
        {
            
            var requisitions = await _context.TblRequisition
                .ToDictionaryAsync(r => r.IntRequisitionId, r => new {
                    r.UpdateDate,
                    r.CreateDate,
                    r.IntRequesitionTypeOrForId,
                    r.IntStoreNameId,
                    BusinessUnitId = r.IntBusinessUnitId
                });

            
            var departments = await _context.TblProcurementType
                .ToDictionaryAsync(d => d.ProcurementTypeId, d => d.ProcurementTypeName ?? "N/A");

            var stores = await _context.TblStoreOrGodown
                .ToDictionaryAsync(s => s.IntStoreOrGodownId, s => s.StrStoreName ?? "N/A");

            var businessTypes = await _context.TblBusinessTypes
                .ToDictionaryAsync(b => b.BusinessTypeId, b => b.BusinessTypeName ?? "N/A");

            var businessUnits = await _context.TblBusinessUnit
                .ToDictionaryAsync(bu => bu.IntBusinessUnitId, bu => bu.StrCompanyName ?? "N/A");

            
            var purchaseOrders = await _context.TblPurchaseOrder
                .Where(p => p.CreateBy == userId || p.UpdateBy == userId)
                .ToListAsync();

          
            var result = purchaseOrders.Select(po =>
            {
                
                var req = (po.RequsitionId.HasValue && requisitions.TryGetValue(po.RequsitionId.Value, out var r))
                    ? r
                    : new { UpdateDate = (DateTime?)null, CreateDate = (DateTime?)null, IntRequesitionTypeOrForId = (int?)null, IntStoreNameId = (int?)null, BusinessUnitId = (int?)null };

                
                departments.TryGetValue(req.IntRequesitionTypeOrForId ?? 0, out var departmentName);
                stores.TryGetValue(req.IntStoreNameId ?? 0, out var storeName);
                businessTypes.TryGetValue(po.IntBusinessType ?? 0, out var businessTypeName);
                businessUnits.TryGetValue(req.BusinessUnitId ?? 0, out var businessUnitName);

                return new PurchaseOrderDto
                {
                    POId = po.IntId,
                    RequsitionId = (int)po.RequsitionId,
                    CSId = po.Csid,
                    RequsitionDate = req.CreateDate,
                    BusinessUnitId = req.BusinessUnitId,
                    BusinessUnitName = businessUnitName,  
                    CSCode = po.Cscode,
                    POCode = po.Pocode,
                    VendorCode = po.StrVendorCode,
                    BusinessType = po.IntBusinessType ?? 0,
                    BusinessTypeName = businessTypeName,
                    VendorName = po.StrVendorName,
                    UnitRate = po.DecUnitRate ?? 0,
                    TotalPrice = po.DecTotalPrice ?? 0,
                    AdditionalCost = po.DecAdditionalCost ?? 0,
                    Discount = po.DecDiscount ?? 0,
                    Vat = po.DecVat ?? 0,
                    VatAmount = po.DecVatAmount ?? 0,
                    NetPrice = po.DecNetPrice ?? 0,
                    PaymentMode = po.IntPaymentMode ?? 0,
                    SupplierDeliveryDate = po.DeliveryDate,
                    Note = po.StrNote,
                    StroeName = storeName
                };
            }).ToList();

            return result;
        }





        public async Task<PurchaseOrderDto> GetByIdAsync(int id)
        {
            var po = await _context.TblPurchaseOrder
                .FirstOrDefaultAsync(p => p.IntId == id);

            if (po == null) return null;

            var termsAndConditions = await _context.TblPovendorTermsAndConditions
                .Where(tc => tc.IntPoid == po.IntId)
                .Select(tc => new DTOS.DTOs.Procurment.PovendorTermsAndConditionsDto
                {
                    Poid = tc.IntId,
                    TermAndCondition = tc.TermAndCondition,
                    UpdateBy = tc.UpdateBy,
                })
                .ToListAsync();

            var poFiles = await _context.TblPofiles
                .Where(tc => tc.IntPoid == po.IntId)
                .Select(pf => new DTOS.DTOs.Procurment.POfilesDto
                {
                    IntPoid = pf.IntId,
                    FileName = pf.FileName,
                    FilePath = pf.FilePath,
                    UpdatedBy = pf.UpdatedBy
                })
                .ToListAsync();

            var businessTypeName = await _context.TblBusinessTypes
                .Where(t => t.BusinessTypeId == po.IntBusinessType)
                .Select(s => s.BusinessTypeName)
                .FirstOrDefaultAsync();

            return new PurchaseOrderDto
            {
                POId = po.IntId,
                RequsitionId = (int)po.RequsitionId,
                RequsitionDate =await _context.TblRequisitionApproved.Where(r => r.IntRequisitionId == po.RequsitionId).Select(s => s.CreateDate).FirstOrDefaultAsync(),
                CSId = po.Csid,
                CSCode = po.Cscode,
                POCode = po.Pocode,
                VendorCode = po.StrVendorCode,
                BusinessType = po.IntBusinessType ?? 0,
                BusinessTypeName = businessTypeName,
                VendorName = po.StrVendorName,
                UnitRate = po.DecUnitRate ?? 0,
                TotalPrice = po.DecTotalPrice ?? 0,
                AdditionalCost = po.DecAdditionalCost ?? 0,
                Discount = po.DecDiscount ?? 0,
                Vat = po.DecVat ?? 0,
                VatAmount = po.DecVatAmount ?? 0,
                NetPrice = po.DecNetPrice ?? 0,
                PaymentMode = po.IntPaymentMode ?? 0,
                SupplierDeliveryDate = po.DeliveryDate ?? DateTime.MinValue,
                Note = po.StrNote,
                TermsAndConditions = termsAndConditions,
                File = poFiles,
                UpdateBy = po.UpdateBy ?? 0,
            };
        }
        public async Task AddAsync(PurchaseOrderDto dto)
        {
            var po = new TblPurchaseOrder
            {
                RequsitionId=dto.RequsitionId,
                StrVendorCode = dto.VendorCode,
                Pocode = dto.POCode,
                Cscode=dto.CSCode,
                Csid=dto.CSId,
                StrVendorName = dto.VendorName,
                IntBusinessType=dto.BusinessType,
                DecUnitRate = dto.UnitRate,
                DecTotalPrice = dto.TotalPrice,
                DecAdditionalCost = dto.AdditionalCost,
                DecDiscount = dto.Discount,
                DecVat = dto.Vat,
                DecVatAmount = dto.VatAmount,
                DecNetPrice = dto.NetPrice,
                IntPaymentMode = dto.PaymentMode,
                DeliveryDate = dto.SupplierDeliveryDate,
                StrNote = dto.Note,
                CreateBy = dto.UpdateBy,
                UpdateBy = dto.UpdateBy,
                CreatedDate = DateTime.Now,
                UpdatedDate = DateTime.Now
            };
            await _context.TblPurchaseOrder.AddAsync(po);
            await _context.SaveChangesAsync();


            if (dto.TermsAndConditions != null && dto.TermsAndConditions.Any())
            {
                var terms = dto.TermsAndConditions.Select(term => new TblPovendorTermsAndConditions
                {
                    IntPoid = po.IntId,
                    TermAndCondition = term.TermAndCondition,
                    CreateBy = term.UpdateBy,
                    UpdateBy = term.UpdateBy,
                    CreateDate = DateTime.Now,
                    UpdateDate = DateTime.Now
                }).ToList();

                await _context.TblPovendorTermsAndConditions.AddRangeAsync(terms);
            }

            if (dto.File != null && dto.File.Any())
            {
                var files = dto.File.Select(file => new TblPofiles
                {
                    IntPoid = po.IntId,
                    
                    FileName = file.FileName,
                    FilePath = file.FilePath,
                    CreateBy = file.UpdatedBy,
                    UpdatedBy = file.UpdatedBy,
                    IsActive = file.IsActive,
                    CreateDate = DateTime.Now,
                    UpdateDate = DateTime.Now
                }).ToList();

                await _context.TblPofiles.AddRangeAsync(files);
            }

            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(PurchaseOrderDto dto)
        {

            var po = await _context.TblPurchaseOrder
                .FirstOrDefaultAsync(p => p.IntId == dto.POId);

            if (po == null) return;


            po.StrVendorCode = dto.VendorCode;
            po.IntBusinessType = dto.BusinessType;
            po.StrVendorName = dto.VendorName;
            po.DecUnitRate = dto.UnitRate;
            po.DecTotalPrice = dto.TotalPrice;
            po.DecAdditionalCost = dto.AdditionalCost;
            po.DecDiscount = dto.Discount;
            po.DecVat = dto.Vat;
            po.DecVatAmount = dto.VatAmount;
            po.DecNetPrice = dto.NetPrice;
            po.IntPaymentMode = dto.PaymentMode;
            po.DeliveryDate = dto.SupplierDeliveryDate;
            po.StrNote = dto.Note;
            po.UpdateBy = dto.UpdateBy;
            po.UpdatedDate = DateTime.Now;


            _context.TblPurchaseOrder.Update(po);


            if (dto.TermsAndConditions != null)
            {

                var existingTerms = await _context.TblPovendorTermsAndConditions
                    .Where(tc => tc.IntPoid == po.IntId)
                    .ToListAsync();


                _context.TblPovendorTermsAndConditions.RemoveRange(existingTerms);


                var newTerms = dto.TermsAndConditions.Select(term => new TblPovendorTermsAndConditions
                {
                    IntPoid = po.IntId,
                    TermAndCondition = term.TermAndCondition,
                    //CreateBy = term.CreateBy,
                    UpdateBy = term.UpdateBy,
                    //CreateDate = term.CreateDate ?? DateTime.Now,
                    UpdateDate =  DateTime.Now
                }).ToList();

                await _context.TblPovendorTermsAndConditions.AddRangeAsync(newTerms);
            }
            if (dto.File.Count != 0)
            {

                var existingFile = await _context.TblPofiles
                    .Where(pf => pf.IntPoid == po.IntId)
                    .ToListAsync();


                _context.TblPofiles.RemoveRange(existingFile);

                var newFile = dto.File.Select(pf => new TblPofiles
                {
                    IntPoid = po.IntId,
                    FileName = pf.FileName,
                    FilePath = pf.FilePath,
                    //CreateBy = pf.UpdatedBy,
                    UpdatedBy = pf.UpdatedBy,
                    //CreateDate = term.CreateDate ?? DateTime.Now,
                    UpdateDate = DateTime.Now
                }).ToList();

                await _context.TblPofiles.AddRangeAsync(newFile);
            }


            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {

            var po = await _context.TblPurchaseOrder
                .FirstOrDefaultAsync(p => p.IntId == id);

            if (po != null)
            {

                var existingTerms = await _context.TblPovendorTermsAndConditions
                    .Where(tc => tc.IntPoid == po.IntId)
                    .ToListAsync();

                _context.TblPovendorTermsAndConditions.RemoveRange(existingTerms);


                _context.TblPurchaseOrder.Remove(po);


                await _context.SaveChangesAsync();
            }
        }
    }
}
