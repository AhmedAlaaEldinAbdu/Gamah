using FluentValidation;
using GradeX.Application.Features.UserManagement.Roles.Commands.UpdateRole;
using GradeX.Domain.Entities.UserManagement;
using GradeX.Infrastructure.UnitOfWorks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GradeX.Application.Features.UserManagement.Roles.Validation
{
    public class UpdateRoleCommandValidator : AbstractValidator<UpdateRoleCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly RoleManager<ApplicationRole> _roleManager;

        public UpdateRoleCommandValidator(IUnitOfWork unitOfWork, RoleManager<ApplicationRole> roleManager)
        {
            _unitOfWork = unitOfWork;
            _roleManager = roleManager;

            RuleFor(x => x.RoleName)
                .NotEmpty().WithMessage("ROLE_NAME_REQUIRED")
                .Matches(@"^[A-Za-z\s]+$").WithMessage("ROLE_NAME_INVALID_FORMAT")
                .MustAsync(BeUniqueRoleName).WithMessage("ROLE_NAME_ALREADY_EXISTS");

            RuleFor(x => x.Description)
                .MaximumLength(250).WithMessage("DESCRIPTION_TOO_LONG")
                .When(x => !string.IsNullOrWhiteSpace(x.Description));

            RuleFor(x => x.Permissions)
                .MustAsync(AllPermissionsExist).WithMessage("INVALID_PERMISSION_ID_FOUND");
        }

        private async Task<bool> BeUniqueRoleName(UpdateRoleCommand command, string roleName, CancellationToken cancellationToken)
        {
            var existingRole = await _roleManager.Roles
                .FirstOrDefaultAsync(r => r.Name.ToLower() == roleName.ToLower(), cancellationToken);

            // لو نفس الـ Role، تمام
            if (existingRole == null || existingRole.Id == command.RoleId.ToString())
                return true;

            return false;
        }

        private async Task<bool> AllPermissionsExist(List<Guid> permissionIds, CancellationToken cancellationToken)
        {
            if (permissionIds == null || permissionIds.Count == 0)
                return false;

            var repo = _unitOfWork.Repository<Domain.Entities.UserManagement.Permission>();
            var existingPermissions = await repo.GetAllNoTracking()
                .Where(p => permissionIds.Contains(p.Id))
                .Select(p => p.Id)
                .ToListAsync(cancellationToken);

            return existingPermissions.Count == permissionIds.Count;
        }
    }
}
