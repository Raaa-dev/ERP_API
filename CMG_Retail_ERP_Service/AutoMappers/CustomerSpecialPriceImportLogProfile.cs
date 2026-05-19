using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.CustomerSpecialPrice.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class CustomerSpecialPriceImportLogProfile : Profile
    {
        public CustomerSpecialPriceImportLogProfile()
        {
            CreateMap<CustomerSpecialPriceImportLog, CustomerSpecialPriceImportLogReadDto>()
                .ForMember(dest => dest.Date,
                    opt => opt.MapFrom(src => DateOnly.FromDateTime(src.ImportedAt)))
                .ForMember(dest => dest.Time,
                    opt => opt.MapFrom(src => src.ImportedAt.ToString("HH:mm")))
                .ForMember(dest => dest.UploadBy,
                    opt => opt.MapFrom(src => src.ImportedByUser.Username));

            CreateMap<CustomerSpecialPriceImportLog, CustomerSpecialPriceImportLogFullReadDto>()
                .ForMember(dest => dest.Date,
                    opt => opt.MapFrom(src => DateOnly.FromDateTime(src.ImportedAt)))
                .ForMember(dest => dest.Time,
                    opt => opt.MapFrom(src => src.ImportedAt.ToString("HH:mm")))
                .ForMember(dest => dest.UploadBy,
                    opt => opt.MapFrom(src => src.ImportedByUser.Username))
                .ForMember(dest => dest.SuccessList,
                    opt => opt.MapFrom(src => src.CustomerSpecialPriceImportLogDetails.Where(d => d.Status == "SUCCESS")))
                .ForMember(dest => dest.FailedList,
                    opt => opt.MapFrom(src => src.CustomerSpecialPriceImportLogDetails.Where(d => d.Status == "FAILED")));

            CreateMap<CustomerSpecialPriceImportLogDetail, CustomerSpecialPriceImportLogDetailReadDto>();
        }
    }
}
