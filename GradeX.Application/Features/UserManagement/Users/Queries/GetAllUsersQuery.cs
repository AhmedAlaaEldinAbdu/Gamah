using Ardalis.Result;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using GradeX.Application.Common.Models;
using GradeX.Application.Features.UserManagement.Users.Commands.Dto;
using GradeX.Domain.Entities.UserManagement;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GradeX.Application.Features.UserManagement.Users.Queries;

public class GetAllUsersQuery : IRequest <Result< PagedResponse<ApplicationUserDto>>>
{
    public string Search{ get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? RoleId {  get; set; }
}

public class GetAllUsersQueryHandler(UserManager<ApplicationUser> userManager,  ICurrentUser user, IGradeXDbContext context, IMapper mapper)
    : IRequestHandler<GetAllUsersQuery, Result<PagedResponse<ApplicationUserDto>>>
{
    public async Task<Result<PagedResponse<ApplicationUserDto>>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
    {
        var query = context.Users
       .Include(u => u.UserRoles)
           .ThenInclude(ur => ur.Role)
       .Where(x =>
           (
               string.IsNullOrEmpty(request.Search)
               || x.FullName.Contains(request.Search)
               || x.Email.Contains(request.Search)
           )
           &&
           (
               string.IsNullOrEmpty(request.RoleId)
               || x.UserRoles.Any(ur => ur.RoleId == request.RoleId)
           )
       );

        var totalCount = await query.CountAsync(cancellationToken);
         
        var items = await query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ProjectTo<ApplicationUserDto>(mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);

        return new PagedResponse<ApplicationUserDto>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }
}