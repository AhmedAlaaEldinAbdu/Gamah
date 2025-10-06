using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using GradeX.Application.Common.Models;
using GradeX.Application.Features.UserManagement.Users.Commands.Dto;
using GradeX.Domain.Entities.UserManagement;
using Rega.GradeX.Application.Common.Interfaces;

namespace GradeX.Application.Features.UserManagement.Roles.Queries;

public class GetAllRolesListQuery : IRequest<PagedResponse<RoleDto>>
{
    public string Search { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public class GetAllRolesListQueryHandler(RoleManager<ApplicationRole> roleManager, IGradeXDbContext context, IMapper mapper) : IRequestHandler<GetAllRolesListQuery, PagedResponse<RoleDto>>
{

    public async Task<PagedResponse<RoleDto>> Handle(GetAllRolesListQuery request, CancellationToken cancellationToken)
    {
        // جلب الـ roles مع الـ permissions
        var roles = await context.Roles
            .Include(r => r.RolePermissions)
                .ThenInclude(rp => rp.Permission)
            .Where(x =>
                string.IsNullOrEmpty(request.Search) ||
                x.Name.Contains(request.Search) ||
                x.Description.Contains(request.Search))
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        var totalCount = await context.Roles
            .Where(x =>
                string.IsNullOrEmpty(request.Search) ||
                x.Name.Contains(request.Search) ||
                x.Description.Contains(request.Search))
            .CountAsync(cancellationToken);

        // Mapping يدوي لكل role
        var items = roles.Select(role =>
        {
            var roleDto = mapper.Map<RoleDto>(role); // Mapping الأساسي
            roleDto.PermissionIds = role.RolePermissions.Select(rp => rp.PermissionId).ToList();
            roleDto.Permissions = role.RolePermissions.Select(rp => rp.Permission.Name).ToList();
            return roleDto;
        }).ToList();

        return new PagedResponse<RoleDto>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }
}