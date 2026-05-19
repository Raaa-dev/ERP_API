using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using DocumentFormat.OpenXml.InkML;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.RolePermission.Dto;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace CMG_Retail_ERP_Service.Repositories.RolePermission
{
    public class RolePermissionRepository : IRolePermissionRepository
    {
        private readonly RetailErpContext _context;
        public RolePermissionRepository(RetailErpContext context)
        {
            _context = context;
        }

        public async Task<List<RolePermissionReadDto>> ListRolePermissionAsync(int roleId)
        {
            try
            {
                var roleWithPermission = await _context.Roles.Include(p => p.Permissions).FirstOrDefaultAsync(x => x.Id == roleId);
                if (roleWithPermission == null)
                    throw new NotFoundException($"Role with ID {roleId} not found.");
                return roleWithPermission.Permissions.Select(p => new RolePermissionReadDto
                {
                    RoleId = roleWithPermission.Id,
                    PermissionId = p.Id,
                }).ToList();

            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }

        public async Task<bool> AssignRoleMultiPermissionAsync(RolePermissionWriteMultiDto writeDto)
        {
            try
            {
                var roleWithPermission = _context.Roles.Include(p => p.Permissions).FirstOrDefault(x => x.Id == writeDto.RoleId);
                if (roleWithPermission == null)
                    throw new NotFoundException($"Role with ID {writeDto.RoleId} not found.");

                if (writeDto.ClearExisting)
                {
                    roleWithPermission.Permissions.Clear();
                }

                var permissionsToAdds = await _context.Permissions.Where(p => writeDto.PermissionIdList.Contains(p.Id)).ToListAsync();

                var foundIds = permissionsToAdds.Select(p => p.Id).ToList();
                var missingIds = writeDto.PermissionIdList.Except(foundIds).ToList();

                if (missingIds.Any())
                    throw new KeyNotFoundException($"Permission IDs not found: {string.Join(", ", missingIds)}");

                foreach (var permissionToAdd in permissionsToAdds)
                {
                    if (!roleWithPermission.Permissions.Contains(permissionToAdd))
                    {
                        roleWithPermission.Permissions.Add(permissionToAdd);
                    }
                }
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
    }
}
