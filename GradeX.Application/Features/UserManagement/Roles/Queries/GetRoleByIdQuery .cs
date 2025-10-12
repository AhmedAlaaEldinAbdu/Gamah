using MediatR;
using Microsoft.AspNetCore.Identity;
using GradeX.Domain.Entities.UserManagement;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using GradeX.Application.Common.Exceptions;
using Microsoft.AspNetCore.Http.HttpResults;
using Ardalis.Result;
using GradeX.Application.Features.UserManagement.Permission.Dtos;

namespace GradeX.Application.Features.UserManagement.Roles.Queries;

public class GetRoleByIdQuery : IRequest<Result<RoleDto>>
{
    public string RoleId { get; set; }
}

public class GetRoleByIdQueryHandler(RoleManager<ApplicationRole> roleManager ,IMapper mapper ) : IRequestHandler<GetRoleByIdQuery, Result<RoleDto>>
{

    public async Task<Result<RoleDto>> Handle(GetRoleByIdQuery request, CancellationToken cancellationToken)
    {
        var role = await roleManager.Roles.Include(r => r.RolePermissions)
            .ThenInclude(x=>x.Permission)  // 🔹 Include RolePermissions
            .FirstOrDefaultAsync(r => r.Id == request.RoleId, cancellationToken);
        if (role == null)
            return Result.Error("Role not found");

        var roleDto = mapper.Map<RoleDto>(role);
        // 🔹 Assign Permission IDs
        roleDto.Permissions = role.RolePermissions
            .Select(rp => new PermissionDto
            {
                Id=rp.Permission.Id,
                ArabicName=rp.Permission.ArabicName,
                EnglishName=rp.Permission.EnglishName,
                Category=rp.Permission.Category.ToString(),
                Code=rp.Permission.code,
            }
           ).ToList();


        return Result.Success( roleDto,"RETRIEVES_SUCCESSFULLY"); 
    }
}