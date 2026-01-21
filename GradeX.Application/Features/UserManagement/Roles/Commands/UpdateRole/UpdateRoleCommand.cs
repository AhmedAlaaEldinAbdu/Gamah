using Ardalis.Result;
using AutoMapper;
using GradeX.Application.Common.Exceptions;
using GradeX.Application.Features.UserManagement.Permission.Dtos;
using GradeX.Domain.Entities.UserManagement;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GradeX.Application.Features.UserManagement.Roles.Commands.UpdateRole
{
    public class UpdateRoleCommand : IRequest<Result<RoleDto>>
    {
        public string RoleId { get; set; }
        public string RoleName { get; set; }
        public string Description { get; set; }
        public List<Guid> Permissions { get; set; } = new();
    }

    public class UpdateRoleCommandHandler : IRequestHandler<UpdateRoleCommand, Result<RoleDto>>
    {
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly IGradeXDbContext _context;
        private readonly IMapper _mapper;

        public UpdateRoleCommandHandler(RoleManager<ApplicationRole> roleManager, IGradeXDbContext context, IMapper mapper)
        {
            _roleManager = roleManager;
            _context = context;
            _mapper = mapper;
        }

        public async Task<Result<RoleDto>> Handle(UpdateRoleCommand request, CancellationToken cancellationToken)
        {
            var role = await _roleManager.Roles
                .Include(r => r.RolePermissions)
                .FirstOrDefaultAsync(r => r.Id == request.RoleId, cancellationToken);

            if (role == null)
                return Result.Error("Role not found.");

            role.Name = request.RoleName;
            role.Description = request.Description;

            var updateResult = await _roleManager.UpdateAsync(role);
            if (!updateResult.Succeeded)
                return Result.Error("Failed to update role.");

            var existingPermissions = await _context.Permissions
                .Where(p => request.Permissions.Contains(p.Id))
                .ToListAsync(cancellationToken);

            if (existingPermissions.Count != request.Permissions.Count)
                throw new NotFoundException("One or more permissions not found.");

            _context.RolePermissions.RemoveRange(role.RolePermissions);

            var newRolePermissions = existingPermissions.Select(permission => new RolePermission
            {
                RoleId = role.Id,
                PermissionId = permission.Id
            }).ToList();

            _context.RolePermissions.AddRange(newRolePermissions);
            await _context.SaveChangesAsync(cancellationToken);

            var roleDto = _mapper.Map<RoleDto>(role);
            roleDto.Permissions = existingPermissions.Select(rp => new PermissionDto
            {
                Id = rp.Id,
                ArabicName = rp.ArabicName,
                EnglishName = rp.EnglishName,
                Category = rp.Category.ToString(),
                Code = rp.code,
            }).ToList();

            return Result.Success(roleDto);
        }
    }
}
