using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Services.Permission
{
    public interface IPermissionService
    {
        Task<bool> HasPermissionAsync(string groupName, string permissionName);

    }
}
