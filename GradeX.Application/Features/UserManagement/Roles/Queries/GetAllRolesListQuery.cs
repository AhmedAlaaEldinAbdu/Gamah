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
        var query = context.Roles.Where(x =>
            string.IsNullOrEmpty(request.Search)
            || x.Name.Contains(request.Search)
            || x.Description.Contains(request.Search)
        );
        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ProjectTo<RoleDto>(mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);
        return new PagedResponse<RoleDto>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }
}