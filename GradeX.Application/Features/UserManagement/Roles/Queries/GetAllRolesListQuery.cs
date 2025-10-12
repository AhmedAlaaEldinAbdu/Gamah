using Ardalis.Result;
using AutoMapper;
using GradeX.Application.Common.Models;
using GradeX.Application.Features.UserManagement.Permission.Dtos;
using GradeX.Domain.Entities.UserManagement;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GradeX.Application.Features.UserManagement.Roles.Queries;

public class GetAllRolesListQuery : IRequest<Result< PagedResponse<RoleDto>>>
{
    public string Search { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public class GetAllRolesListQueryHandler(RoleManager<ApplicationRole> roleManager, IGradeXDbContext context, IMapper mapper) : IRequestHandler<GetAllRolesListQuery, Result<PagedResponse<RoleDto>>>
{

    public async Task<Result<PagedResponse<RoleDto>>> Handle(GetAllRolesListQuery request, CancellationToken cancellationToken)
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
            roleDto.Permissions = role.RolePermissions.Select(rp => new PermissionDto
            {
                Id = rp.Id,
                ArabicName = rp.Permission.ArabicName,
                EnglishName = rp.Permission.EnglishName,
                Category = rp.Permission.Category.ToString(),
                Code = rp.Permission.code,
            }).ToList();
            return roleDto;
        }).ToList();
            
        var respone = new PagedResponse<RoleDto>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
        return Result.Success(respone);
    }
}