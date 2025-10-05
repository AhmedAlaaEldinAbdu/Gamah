using MediatR;
using Microsoft.EntityFrameworkCore;
using GradeX.Application.Features.UserManagement.Permission.Dtos;
using GradeX.Domain.Enums;
using Rega.GradeX.Application.Common.Interfaces;

namespace GradeX.Application.Features.UserManagement.Permission.Queries;

public class GetUserPermissionsQuery : IRequest<List<PermissionGroupDto>>
{
    public string Auth0Id { get; set; }
}

public class GetUserPermissionsQueryHandler(IGradeXDbContext dbContext) : IRequestHandler<GetUserPermissionsQuery, List<PermissionGroupDto>>
{
   

    public async Task<List<PermissionGroupDto>> Handle(GetUserPermissionsQuery request, CancellationToken cancellationToken)
    {
        var user = await dbContext.Users
            .Include(u => u.UserRoles)
            .ThenInclude(ur => ur.Role)
            .ThenInclude(r => r.RolePermissions)
            .ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(u => u.Auth0Id == request.Auth0Id, cancellationToken);

        if (user == null)
        {
            throw new KeyNotFoundException("User not found.");
        }

        var permissions = user.UserRoles
            .SelectMany(ur => ur.Role.RolePermissions)
            .Select(rp => new { rp.Permission.Category, rp.Permission.Name ,rp.Permission.Id })
            .Distinct()
            .GroupBy(p => p.Category)
            .Select(g => new PermissionGroupDto
            {
                Module = g.Key.ToString(),
                Permissions =  g.Select(p => new PermissionDto {Name = p.Name ,Id = p.Id}).ToList()
            }).ToList();

        return permissions;
    }
}
