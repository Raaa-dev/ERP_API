using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Repositories.ImportLog.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class ImportLogMapper : Profile
    {
        public ImportLogMapper()
        {
            AllowNullDestinationValues = null;
            CreateMap<Models.ImportLog, ImportLogReadDto>().ReverseMap();
            CreateMap<Models.ImportLog, ImportLogWriteDto>().ReverseMap();

        }
    }
}
