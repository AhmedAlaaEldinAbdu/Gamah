using FluentValidation;
using GradeX.Application.Features.UserManagement.Users.Commands.UpdateUser;
using GradeX.Domain.Entities.UserManagement;
using GradeX.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;

namespace GradeX.Application.Features.UserManagement.Users.Validation
{
    public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateUserCommandValidator(
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager,
            IUnitOfWork unitOfWork)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _unitOfWork = unitOfWork;

            // ✅ التحقق من أن المستخدم موجود
            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("User Id is required.")
                .MustAsync(UserExists).WithMessage("User not found.");

            // ✅ الاسم الكامل
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Full name is required.")
                .MaximumLength(100).WithMessage("Full name cannot exceed 100 characters.");

            // ✅ البريد الإلكتروني
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email format.")
                .MustAsync(BeUniqueEmail).WithMessage("Email is already in use by another user.");

            // ✅ رقم الهاتف
            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("Phone number is required.")
                //.Matches(@"^\+?[0-9]{10,15}$").WithMessage("Invalid phone number format.")
                .MustAsync(BeUniquePhoneNumber).WithMessage("Phone number is already in use by another user.");
            RuleFor(x => x.SchoolBrancheId)
    .MustAsync(SchoolBranchExists)
    .When(x => x.SchoolBrancheId.HasValue)
    .WithMessage("The specified School branch does not exist.");

            RuleFor(x => x.CountryCode)
                .NotEmpty().WithMessage("Country code is required.")
                .MaximumLength(5).WithMessage("Country code cannot exceed 5 characters.");
            // ✅ الدور
            RuleFor(x => x.RoleId)
                .NotEmpty().WithMessage("RoleId is required.")
                .MustAsync(RoleExists).WithMessage("The specified Role does not exist.");

            // ✅ الدولة
            RuleFor(x => x.LKCountryId)
                .NotEmpty().WithMessage("Country is required.")
                .MustAsync(CountryExists).WithMessage("The specified Country does not exist.");
        }

        // 🔹 تحقق من أن المستخدم موجود
        private async Task<bool> UserExists(string userId, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByIdAsync(userId);
            return user != null;
        }

        // 🔹 تحقق من أن البريد الإلكتروني فريد (مع استثناء المستخدم الحالي)
        private async Task<bool> BeUniqueEmail(UpdateUserCommand command, string email, CancellationToken cancellationToken)
        {
            var existingUser = await _userManager.Users
                .FirstOrDefaultAsync(u => u.Email == email && u.Id != command.UserId, cancellationToken);
            return existingUser == null;
        }

        // 🔹 تحقق من أن رقم الهاتف فريد (مع استثناء المستخدم الحالي)
        private async Task<bool> BeUniquePhoneNumber(UpdateUserCommand command, string phone, CancellationToken cancellationToken)
        {
            var existingUser = await _userManager.Users
                .FirstOrDefaultAsync(u => u.PhoneNumber == phone && u.Id != command.UserId, cancellationToken);
            return existingUser == null;
        }
        private async Task<bool> SchoolBranchExists(
    Guid? schoolBranchId,
    CancellationToken cancellationToken)
        {
            if (!schoolBranchId.HasValue)
                return false;

            return await _unitOfWork
                .Repository<Domain.Entities.School.SchoolBranches>()
                .GetAllNoTracking()
                .AnyAsync(x => x.Id == schoolBranchId.Value, cancellationToken);
        }
        // 🔹 تحقق من أن الدور موجود
        private async Task<bool> RoleExists(string roleId, CancellationToken cancellationToken)
        {
            var role = await _roleManager.FindByIdAsync(roleId);
            return role != null;
        }

        // 🔹 تحقق من أن الدولة موجودة
        private async Task<bool> CountryExists(Guid countryId, CancellationToken cancellationToken)
        {
            return await _unitOfWork.LKRepository<Domain.Entities.LookUps.LKCountries>().GetAllNoTracking()
                   .AnyAsync(c => c.Id == countryId, cancellationToken);
        }
    }
}
