using MediatR;
using Microsoft.AspNetCore.Identity;
using GradeX.Domain.Entities.UserManagement;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using GradeX.Application.Common.Exceptions;

namespace GradeX.Application.Features.UserManagement.Roles.Queries;

public class GetRoleByIdQuery : IRequest<RoleDto>
{
    public string RoleId { get; set; }
}

public class GetRoleByIdQueryHandler(RoleManager<ApplicationRole> roleManager ,IMapper mapper ) : IRequestHandler<GetRoleByIdQuery, RoleDto>
{

    public async Task<RoleDto> Handle(GetRoleByIdQuery request, CancellationToken cancellationToken)
    {
        var role = await roleManager.Roles.Include(r => r.RolePermissions)
            .ThenInclude(x=>x.Permission)  // 🔹 Include RolePermissions
            .FirstOrDefaultAsync(r => r.Id == request.RoleId, cancellationToken);
        if (role == null) throw new NotFoundException("Role not found");

        var roleDto = mapper.Map<RoleDto>(role);
        // 🔹 Assign Permission IDs
        roleDto.PermissionIds = role.RolePermissions.Select(rp => rp.PermissionId).ToList();
        roleDto.Permissions = role.RolePermissions.Select(rp => rp.Permission.code).ToList();


        return roleDto; 
    }
}