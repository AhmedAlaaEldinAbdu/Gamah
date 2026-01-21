using Ardalis.Result;
using GradeX.Application.Features.UserManagement.Permission.Dtos;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace GradeX.Application.Features.UserManagement.Permission.Queries;

public class GetUserPermissionsQuery : IRequest<Result< List<PermissionGroupDto>>>
{
    public string Auth0Id { get; set; }
}

public class GetUserPermissionsQueryHandler(IGradeXDbContext dbContext) : IRequestHandler<GetUserPermissionsQuery, Result<List<PermissionGroupDto>>>
{
   

    public async Task<Result<List<PermissionGroupDto>>> Handle(GetUserPermissionsQuery request, CancellationToken cancellationToken)
    {
        var user = await dbContext.Users
            .Include(u => u.UserRoles)
            .ThenInclude(ur => ur.Role)
            .ThenInclude(r => r.RolePermissions)
            .ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(u => u.Auth0Id == request.Auth0Id, cancellationToken);

        if (user == null)
        {
            return Result.Error("User not found.");

        }


        var permissions = user.UserRoles
            .SelectMany(ur => ur.Role.RolePermissions)
            .Select(rp => new { rp.Permission.Category, rp.Permission.code ,rp.Permission.Id ,rp.Permission.ArabicName ,rp.Permission.EnglishName })
            .Distinct()
            .GroupBy(p => p.Category)
            .Select(g => new PermissionGroupDto
            {
                Module = g.Key.ToString(),
                Permissions =  g.Select(p => new PermissionDto {Code = p.code ,Id = p.Id ,ArabicName=p.ArabicName ,EnglishName=p.EnglishName ,Category=p.Category.ToString()}).ToList()

            }).ToList();

        return Result.Success(permissions);
    }
}
