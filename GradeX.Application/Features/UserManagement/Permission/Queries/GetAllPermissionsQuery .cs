using Ardalis.Result;
using AutoMapper;
using GradeX.Application.Features.UserManagement.Permission.Dtos;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace GradeX.Application.Features.UserManagement.Permission.Queries;

public class GetAllPermissionsQuery : IRequest<Result<List<PermissionGroupDto>>>
{
    public string SearchName { get; set; }

}

public class GetAllPermissionsQueryHandler(IGradeXDbContext context, IMapper mapper) : IRequestHandler<GetAllPermissionsQuery, Result<List<PermissionGroupDto>>>
{

    public async Task<Result<List<PermissionGroupDto>>> Handle(GetAllPermissionsQuery request, CancellationToken cancellationToken)
    {
        var query = context.Permissions
            .Where(x => string.IsNullOrEmpty(request.SearchName) || x.code.Contains(request.SearchName));

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .GroupBy(x => x.Category)
            .Select(g => new PermissionGroupDto
            {
                Module = g.Key.ToString(),
                Permissions =  g.Select(p => new PermissionDto {Code = p.code ,Id = p.Id ,Category =p.Category.ToString()} ).ToList()
            })
            .ToListAsync(cancellationToken);

        return items;
    }
}