using AutoMapper;
using CMG_Retail_ERP_Service.Repositories.InvoiceFormMaster.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class InvoiceFormMasterMapper : Profile
    {
        public InvoiceFormMasterMapper()
        {
            AllowNullDestinationValues = null;
            CreateMap<Models.CompanyMaster, InvoiceFormCompanyReadDto>().ReverseMap();

            CreateMap<Models.StoreMaster, InvoiceFormStoreReadDto>().ReverseMap();

            CreateMap<InvoiceFormMasterReadDto, Models.InvoiceFormMaster>().ReverseMap();
            CreateMap<Models.InvoiceFormMaster, InvoiceFormMasterReadDto>().ReverseMap();

            CreateMap<InvoiceFormMasterWriteDto, Models.InvoiceFormMaster>().ReverseMap();
            CreateMap<Models.InvoiceFormMaster, InvoiceFormMasterWriteDto>().ReverseMap();

        }
    }
}
