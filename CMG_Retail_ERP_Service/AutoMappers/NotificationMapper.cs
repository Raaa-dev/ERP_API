using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Enums;

using CMG_Retail_ERP_Service.Repositories.Notification.Dto;


namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class NotificationMapper : Profile
    {
        public NotificationMapper()
        {
            AllowNullDestinationValues = null;

            CreateMap<Models.Notification, NotificationReadDto>();
                
                

        }

    }
}
