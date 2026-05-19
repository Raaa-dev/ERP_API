using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.Notification.Dto;
using CMG_Retail_ERP_Service.Repositories.PurchaseRequest.Dto;
using CMG_Retail_ERP_Service.Repositories.Response;

namespace CMG_Retail_ERP_Service.Repositories.Notification
{
    public interface INotificationRepository
    {
        Task<PagedResponse<IEnumerable<NotificationReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, NotificationFilterDto filter);

        Task<bool> PushAsync(NotificationWriteDto notification);

        Task<NotificationReadDto> ReadAsync(int id);

        Task<NotificationReadDto> ClearAsync(int id);

    }
}
