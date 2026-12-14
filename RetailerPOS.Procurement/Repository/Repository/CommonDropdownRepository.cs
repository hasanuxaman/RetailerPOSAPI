using AFP.DATA.DbContexts;
using AFP.DTOS.DTOs.CommonDtos;
using AFP.Fusion.Procurment.Repository.Interface.IRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.Fusion.Procurment.Repository.Repository
{
    public class CommonDropdownRepository :ICommonDropdownListRepository
    {
        private readonly ALFGRPDB _context;
        public CommonDropdownRepository(ALFGRPDB context) 
        {
            _context=context;
        }

        public async Task<List<CommonProcurmentDDLDto>> GetCommonDropdownDataAsync()
        {
            // Fetch data using LINQ from multiple tables
            var DDLList = await (from req in _context.TblRequisitionApproved
                                 join vendor in _context.TblApprovedVendorSuppliers on req.IntBusinessUnitId equals vendor.IntBusinessUnit
                                 join rfq in _context.TblRequestForQuotation on req.IntRequisitionId equals rfq.IntRequisitionId into rfqs
                                 from rfq in rfqs.DefaultIfEmpty()
                                 join cs in _context.TblComparativeStatementsApproved on rfq.Rfqid equals cs.Rfqid into css
                                 from cs in css.DefaultIfEmpty()
                                 join po in _context.TblPurchaseOrder on cs.IntCsid equals po.Csid into pos
                                 from po in pos.DefaultIfEmpty()
                                 join store in _context.TblStoreOrGodownApproved on req.IntStoreNameId equals store.IntStoreOrGodownId into stores
                                 from store in stores.DefaultIfEmpty()
                                 select new CommonProcurmentDDLDto
                                 {
                                     VendorId = vendor.IntId,
                                     VendorCode = vendor.StrVendorCode,
                                     VendorName = vendor.StrBusinessName,
                                     PRId = req.IntRequisitionId,
                                     PRCode = req.StrRequisitionCode,
                                     PRTypeOrFor = req.IntRequesitionTypeOrForId,
                                     PRTypeOrForName = req.StrPurposeReasone,
                                     BusinessUnitId = (int)req.IntBusinessUnitId,
                                     BusinessUnitName = vendor.StrBusinessName,
                                     RFQId = rfq != null ? rfq.Rfqid : 0,
                                     RFQCode = rfq != null ? rfq.StrRfqcode : null,
                                     CSId = cs != null ? cs.IntCsid : 0,
                                     CSCode = cs != null ? cs.Cscode : null,
                                     POId = po != null ? po.IntId : 0,
                                     POCode = po != null ? po.Pocode : null,
                                     GRNId = 0, 
                                     GRNCode = null, 
                                     StoreId = store != null ? store.IntStoreOrGodownId : 0,
                                     StoreCode = store != null ? store.StrStoreCode : null,
                                     StroreName = store != null ? store.StrStoreName : null
                                 }).ToListAsync();

            return DDLList;
        }

    }
}
