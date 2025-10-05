using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using GradeX.Domain.Entities.UserManagement;

namespace GradeX.Application.Features.UserManagement.Roles.Queries;

public class GetAllRolesQuery : IRequest<List<RoleDto>> { }

public class GetAllRolesQueryHandler(RoleManager<ApplicationRole> roleManager,IMapper mapper) : IRequestHandler<GetAllRolesQuery, List<RoleDto>>
{
  
    public async Task<List<RoleDto>> Handle(GetAllRolesQuery request, CancellationToken cancellationToken)
    {
        return await roleManager.Roles.ProjectTo<RoleDto>(mapper.ConfigurationProvider).ToListAsync();
    }
}