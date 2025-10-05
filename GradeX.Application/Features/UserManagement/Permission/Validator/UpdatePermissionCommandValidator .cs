using FluentValidation;
using GradeX.Application.Features.UserManagement.Permission.Commands.UpdatePermission;

namespace GradeX.Application.Features.UserManagement.Permission.Validator;

public class UpdatePermissionCommandValidator : AbstractValidator<UpdatePermissionCommand>
{
    public UpdatePermissionCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Permission ID must be greater than 0.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Permission name is required")
            .MaximumLength(100).WithMessage("Permission name must be at most 100 characters.");

         
    }
}