using Ardalis.Result;
using FluentValidation;
using GradeX.Application.Common.Exceptions;
using GradeX.Application.Features.UserManagement.Permission.Dtos;
using GradeX.Domain.Entities.UserManagement;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GradeX.Application.Features.UserManagement.Roles.Commands.CreateRole
{
    public class CreateRoleCommand : IRequest<Result<RoleDto>>
    {
        public string RoleName { get; set; }
        public string Description { get; set; }
        public List<Guid> Permissions { get; set; } = new();
    }

    public class CreateRoleCommandHandler : IRequestHandler<CreateRoleCommand, Result<RoleDto>>
    {
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly IGradeXDbContext _context;
        private readonly IMapper _mapper;

        public CreateRoleCommandHandler(RoleManager<ApplicationRole> roleManager, IGradeXDbContext context, IMapper mapper)
        {
            _roleManager = roleManager;
            _context = context;
            _mapper = mapper;
        }

        public async Task<Result<RoleDto>> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
        {
            // ✅ التحقق إن الدور موجود مسبقًا
            if (await _roleManager.RoleExistsAsync(request.RoleName))
                return Result.Error($"Role '{request.RoleName}' already exists.");

            // ✅ إنشاء الدور الجديد
            var role = new ApplicationRole
            {
                Name = request.RoleName,
                Description = request.Description
            };

            var roleResult = await _roleManager.CreateAsync(role);
            if (!roleResult.Succeeded)
                return Result.Error(string.Join("; ", roleResult.Errors.Select(e => e.Description)));
           
            // ✅ إضافة الصلاحيات إن وجدت
            if (request.Permissions.Any())
            {
                var permissions = await _context.Permissions
                    .Where(p => request.Permissions.Contains(p.Id))
                    .ToListAsync(cancellationToken);

                if (permissions.Count != request.Permissions.Count)
                    throw new NotFoundException("One or more permissions not found.");

                var rolePermissions = permissions.Select(permission => new RolePermission
                {
                    RoleId = role.Id,
                    PermissionId = permission.Id
                }).ToList();

                await _context.RolePermissions.AddRangeAsync(rolePermissions, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);
            }


            var roleDto = _mapper.Map<RoleDto>(role);
            roleDto.Permissions = role.RolePermissions.Select(rp => new PermissionDto
            {
                Id = rp.Permission.Id,
                ArabicName = rp.Permission.ArabicName,
                EnglishName = rp.Permission.EnglishName,
                Category = rp.Permission.Category.ToString(),
                Code =  rp.Permission.code,
            }).ToList();
            return Result.Success(roleDto);
        }
    }
}
