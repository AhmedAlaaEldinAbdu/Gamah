using AutoMapper;
using AutoMapper.QueryableExtensions;
using GradeX.Domain.Entities.UserManagement;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Rega.GradeX.Application.Common.Interfaces;

namespace GradeX.Application.Features.UserManagement.Roles.Queries;

public class GetAllRolesQuery : IRequest<List<RoleDto>> { }

public class GetAllRolesQueryHandler(RoleManager<ApplicationRole> roleManager,IMapper mapper ,IGradeXDbContext context) : IRequestHandler<GetAllRolesQuery, List<RoleDto>>
{
  
    public async Task<List<RoleDto>> Handle(GetAllRolesQuery request, CancellationToken cancellationToken)
    {
        var roles = await context.Roles
               .Include(r => r.RolePermissions)
                   .ThenInclude(rp => rp.Permission)
               .ToListAsync(cancellationToken);

        // Mapping يدوي لكل role
        var items = roles.Select(role =>
        {
            var roleDto = mapper.Map<RoleDto>(role); // Mapping الأساسي
            roleDto.PermissionIds = role.RolePermissions.Select(rp => rp.PermissionId).ToList();
            roleDto.Permissions = role.RolePermissions.Select(rp => rp.Permission.Name).ToList();
            return roleDto;
        }).ToList();

        return items;
    }
}