using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Repositories.FileLocation.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{

    public class FileLocationMapper : Profile
    {
        public FileLocationMapper()
        {
            AllowNullDestinationValues = null;
            CreateMap<Models.FileLocation, FileLocationReadDto>().ReverseMap();
            CreateMap<FileLocationWriteDto, Models.FileLocation>().ReverseMap();

        }
    }
}
