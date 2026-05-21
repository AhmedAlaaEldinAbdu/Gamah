using Ardalis.Result;
using AutoMapper;
using GradeX.Application.Features.UserManagement.Permission.Dtos;
using GradeX.Domain.Entities.UserManagement;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GradeX.Application.Features.UserManagement.Roles.Queries;

public class GetAllRolesQuery : IRequest<Result<List<RoleDto>>> { }

public class GetAllRolesQueryHandler(ICurrentUser _currentUser, RoleManager<ApplicationRole> roleManager,IMapper mapper ,IGradeXDbContext context) : IRequestHandler<GetAllRolesQuery, Result<List<RoleDto>>>
{
  
    public async Task<Result<List<RoleDto>>> Handle(GetAllRolesQuery request, CancellationToken cancellationToken)
    {

        var SchoolBranchId = _currentUser.SchoolBranchId;
        var roles = await context.Roles
            .Where(r => r.SchoolBranchId == SchoolBranchId)
               .Include(r => r.RolePermissions)
                   .ThenInclude(rp => rp.Permission)
               .ToListAsync(cancellationToken);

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
            }).ToList(); return roleDto;
        }).ToList();

        return Result.Success( items,"RETRIEVED_SUCCESSFULLY");
    }
}