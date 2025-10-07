using AutoMapper;
using AutoMapper.QueryableExtensions;
using GradeX.Application.Features.UserManagement.Permission.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
namespace GradeX.Application.Features.UserManagement.RolePermissions.Queries;

public class GetRolePermissionsQuery : IRequest<List<PermissionDto>>
{
    public string RoleId { get; set; }
}

public class GetRolePermissionsQueryHandler(IGradeXDbContext context,IMapper mapper) : IRequestHandler<GetRolePermissionsQuery, List<PermissionDto>>
{
 

    public async Task<List<PermissionDto>> Handle(GetRolePermissionsQuery request, CancellationToken cancellationToken)
    {
        return await context.RolePermissions
                
            .Where(rp => rp.RoleId == request.RoleId)
            .Select(rp => rp.Permission)
            .ProjectTo<PermissionDto>(mapper.ConfigurationProvider) 
            .ToListAsync(cancellationToken);
    }
}