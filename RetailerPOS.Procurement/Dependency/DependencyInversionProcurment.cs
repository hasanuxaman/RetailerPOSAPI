using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.Procurment;
using AFP.Fusion.Procurment.Repository.Interface.IRepository;
using AFP.Fusion.Procurment.Repository.Repository;
using AFP.Fusion.Procurment.Service.IService;
using AFP.Fusion.Procurment.Service.Service;
using AFP.Fusion.Procurment.Service.Services;
using AFP.Repository.IRepository.IUserRepository;
using AFP.Repository.IRepository.UserRepository;
using Microsoft.Extensions.DependencyInjection;

namespace AFP.Fusion.Procurment.Dependency
{
    public class DependencyInversionProcurment
    {
        public static void RegisterServices(IServiceCollection services)
        {

            #region Procurment Module

            // Register specific repositories
            services.AddScoped<IContactPersonRepository, ContactPersonRepository>();
            services.AddScoped<IUploderRepository, UploderRepository>();
            services.AddScoped<IAppFunctionsRepository, AppFunctionsRepository>();
            services.AddScoped<IVendorSupplierRepository, VendorSupplierRepository>();
            services.AddScoped<IVendorApprovallRepository, VendorApprovallRepository>();
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IRequisitionRepository, RequisitionRepository>();
            services.AddScoped<IRequisitionService, RequisitionService>();
            services.AddScoped<IQualityAssuranceRepository, QualityAssuranceRepository>();
            services.AddScoped<IQualityAssuranceService, QualityAssuranceService>(); 
            services.AddScoped<IStoreOrGodownApprovalRepository, StoreOrGodownApprovalRepository>(); 
            services.AddScoped<IUnitOfMeasurementService, UnitOfMeasurementService>(); 
            services.AddScoped<IUnitOfMeasurementRepository, UnitOfMeasurementRepository>();
            services.AddScoped<IGRNService, GRNService>();
            services.AddScoped<IGRNRepository, GRNRepository>();
            services.AddScoped<IProcurementBillGenerateRepository, ProcurementBillGenerateRepository>();
            services.AddScoped<IProcurementBillGenerateService, ProcurementBillGenerateService>(); 
            services.AddScoped<IProcurementBillGenerateApprovalRepository, ProcurementBillGenerateApprovalRepository>(); 
            services.AddScoped<ICommonDropdownListRepository, CommonDropdownRepository>();
            services.AddScoped<IAppFunctionsService, AppFuctionService>();
            services.AddScoped<IVendorSupplierService, VendorSupplierService>();
            services.AddScoped<IDDLProcurmentService, DDLProcurmentService>();
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IProductsEntryService, ProductsEntryService>();
            services.AddScoped<IProductItemEntryRepository, ProductItemEntryRepository>();
            services.AddScoped<IContactPersonService, ContactPersonService>();
            services.AddScoped<IRequsitionApprovallRepository, RequsitionApprovallRepository>();
            services.AddScoped<IStoreOrGodownService, StoreOrGodownService>();
            services.AddScoped<IStoreOrGodownRepository, StoreOrGodownRepository>();
            services.AddScoped<IRequestForQuotationRepository, RequestForQuotationRepository>();
            services.AddScoped<IRFQService, RFQService>();
            services.AddScoped<IComparativeStatementRepository, ComparativeStatementRepository>();
            services.AddScoped<IComparativeStatementService, ComparativeStatementService>(); 
            services.AddScoped<IComparativeStatementApprovalRepository, ComparativeStatementApprovalRepository>();
            services.AddScoped<IPOService, POService>();
            services.AddScoped<IPORepository, PORepository>(); 
            services.AddScoped<IBillPaymentRequestService, BillPaymentRequestService>(); 
            services.AddScoped<IBillPaymentRequestRepository, BillPaymentRequestRepository>(); 
            services.AddScoped<IItemMasterRepository, ItemMasterRepository>(); 
            services.AddScoped<IItemMasterService, ItemMasterService>();
            services.AddScoped<IPaymentRequistApprovalRepository, PaymentRequistApprovalRepository>();


            // Register generic repositories and services
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            services.AddScoped(typeof(IService<,>), typeof(Service<,>));
            services.AddScoped<ICodeGeneratorService, CodeGeneratorService>();
            // Register mapping functions (AutoMapper or manual mapping)
            RegisterMappingFunctions(services);

            #endregion

        }
        private static void RegisterMappingFunctions(IServiceCollection services)
        {
            // Example mapping functions (update with actual DTO/entity mapping logic)
            services.AddScoped<Func<TblBusinessTypes, TblBusinessTypes>>(provider => entity => entity);
            services.AddScoped<Func<TblMarketplace, TblMarketplace>>(provider => entity => entity);
            services.AddScoped<Func<TblProcurementType, TblProcurementType>>(provider => entity => entity);
            services.AddScoped<Func<TblItemGroup, TblItemGroup>>(provider => entity => entity);
            services.AddScoped<Func<TblItemCategory, TblItemCategory>>(provider => entity => entity);
            services.AddScoped<Func<TblProducts, TblProducts>>(provider => entity => entity); 
            services.AddScoped<Func<TblProduct, TblProduct>>(provider => entity => entity); 
            services.AddScoped<Func<TblProduct, TblProduct>>(provider => entity => entity);

            services.AddScoped<Func<TblVendSupplItemGroupDto, TblVendSupplItemGroupDto>>(provider => entity => entity);
            services.AddScoped<Func<TblVendorSupItemMasterDto, TblVendorSupItemMasterDto>>(provider => entity => entity); 
            services.AddScoped<Func<TblVendSuppProductDto, TblVendSuppProductDto>>(provider => entity => entity); 
            services.AddScoped<Func<TblVendSupplItemCetagoryDto, TblVendSupplItemCetagoryDto>>(provider => entity => entity);




        }
    }
}
