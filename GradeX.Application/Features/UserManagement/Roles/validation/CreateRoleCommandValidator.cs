using FluentValidation;
using GradeX.Application.Features.UserManagement.Roles.Commands.CreateRole;
using GradeX.Domain.Entities.UserManagement;
using Microsoft.AspNetCore.Identity;

public class CreateRoleCommandValidator : AbstractValidator<CreateRoleCommand>
{
    private readonly RoleManager<ApplicationRole> _roleManager;
    private readonly IUnitOfWork _unitOfWork;

    public CreateRoleCommandValidator(RoleManager<ApplicationRole> roleManager, IUnitOfWork unitOfWork)
    {
        _roleManager = roleManager;
        _unitOfWork = unitOfWork;

        RuleFor(x => x.RoleName)
            .NotEmpty().WithMessage("Role name is required.")
            .MaximumLength(100).WithMessage("Role name must not exceed 100 characters.")
            .MustAsync(BeUniqueRoleName).WithMessage("Role name already exists.");



        RuleFor(x => x.Permissions)
           .MustAsync(AllPermissionsExist).WithMessage("INVALID_PERMISSION_ID_FOUND");
    }

    private async Task<bool> BeUniqueRoleName(string roleName, CancellationToken cancellationToken)
    {
        var role = await _roleManager.FindByNameAsync(roleName);
        return role == null; // true => valid (not found)
    }

    private async Task<bool> AllPermissionsExist(List<Guid> permissionIds, CancellationToken cancellationToken)
    {
        if (permissionIds == null || permissionIds.Count == 0)
            return false;

        var repo = _unitOfWork.Repository<GradeX.Domain.Entities.UserManagement.Permission>();
        var existingPermissions = await repo.GetAllNoTracking()
            .Where(p => permissionIds.Contains(p.Id))
            .Select(p => p.Id)
            .ToListAsync(cancellationToken);

        return existingPermissions.Count == permissionIds.Count;
    }

}
