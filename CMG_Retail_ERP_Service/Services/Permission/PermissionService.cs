using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Services.Permission;
using CMG_Retail_ERP_Service.Services;
using Microsoft.EntityFrameworkCore;
using CMG_Retail_ERP_Service.Models;

public class PermissionService : IPermissionService
{
    private readonly RetailErpContext _context;
    private readonly ICurrentUserService _currentUserService;

    public PermissionService(
        RetailErpContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<bool> HasPermissionAsync(string groupName, string permissionName)
    {
        var employeeId = _currentUserService.UserId;

        if (string.IsNullOrEmpty(employeeId))
            return false;

        return await _context.UserMasters
            .Where(u => u.EmployeeId == employeeId)
            .AnyAsync(u =>

                // ✅ Direct user permission
                u.Permissions.Any(p =>
                    p.PermissionGroup.NameEn == groupName &&
                    p.NameEn == permissionName &&
                    p.IsActive
                )

                ||

                // ✅ Role-based permission
                u.Roles.Any(r =>
                    r.Permissions.Any(p =>
                        p.PermissionGroup.NameEn == groupName &&
                        p.NameEn == permissionName &&
                        p.IsActive
                    )
                )
            );


    }
}