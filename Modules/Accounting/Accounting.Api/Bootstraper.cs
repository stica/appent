using Accounting.Api.Contract.Requests;
using Accounting.Api.Contract.Responses;
using Accounting.Domain.Contract.Views;
using AutoMapper;

namespace Accounting.Api
{
    public static class Bootstraper
    {
        public static void AccountingModuleMaps(this IMapperConfigurationExpression cfg)
        {
            // User mappings
            cfg.CreateMap<UserView, UserResponse>()
                .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role.ToString()));

            // Invoice mappings
            cfg.CreateMap<InvoiceView, InvoiceResponse>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));

            cfg.CreateMap<LineItemView, LineItemResponse>();

            cfg.CreateMap<SupplierView, SupplierDto>();
            cfg.CreateMap<CustomerView, CustomerDto>();
            cfg.CreateMap<InvoiceDatesView, InvoiceDatesDto>();
            cfg.CreateMap<InvoiceTotalsView, InvoiceTotalsDto>();

            // Konto mappings
            cfg.CreateMap<KontoView, KontoResponse>();
            cfg.CreateMap<KontoView, KontoDto>();

            // KUF mappings
            cfg.CreateMap<KufEntryView, KufEntryResponse>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));

            // Supplier mappings
            cfg.CreateMap<SupplierView, SupplierResponse>();
        }
    }
}
