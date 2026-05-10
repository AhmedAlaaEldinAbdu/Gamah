using FluentValidation;
using GradeX.Domain.Entities.UserManagement;
using GradeX.Infrastructure.Data;
using GradeX.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GradeX.Application.Features.UserManagement.Users.Commands.CreateUser
{
    public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly IUnitOfWork _unitOfWork;

        public CreateUserCommandValidator(
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager,
            IUnitOfWork unitOfWork)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _unitOfWork = unitOfWork;

            // ✅ الاسم الكامل
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Full name is required.")
                .MaximumLength(100).WithMessage("Full name cannot exceed 100 characters.")
                 .Must(BeAtLeastThreeNames)
                 .WithMessage("Full name must contain at least three names.");

            // ✅ البريد الإلكتروني
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email format.")
                .MustAsync(BeUniqueEmail).WithMessage("Email is already in use.");

            RuleFor(x => x.SchoolBrancheId)
                .MustAsync(SchoolBranchExists)
                .When(x => x.SchoolBrancheId.HasValue)
                .WithMessage("The specified School branch does not exist.");

            RuleFor(x => x.CountryCode)
                .NotEmpty().WithMessage("Country code is required.")
                .MaximumLength(5).WithMessage("Country code cannot exceed 5 characters.");


            // ✅ رقم الهاتف
            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("Phone number is required.")
                //.Matches(@"^\+?[0-9]{10,15}$").WithMessage("Invalid phone number format.")
                .MustAsync(BeUniquePhoneNumber).WithMessage("Phone number is already in use.");

            // ✅ الدور (RoleId)
            RuleFor(x => x.RoleId)
                .MustAsync(RoleExists).WithMessage("The specified Role does not exist.");

            // ✅ الدولة (LKCountryId)
            RuleFor(x => x.LKCountryId)
                .NotEmpty().WithMessage("Country is required.")
                .MustAsync(CountryExists).WithMessage("The specified Country does not exist.");
        }

        // 🔹 تحقق من أن البريد الإلكتروني غير مكرر
        private async Task<bool> BeUniqueEmail(string email, CancellationToken cancellationToken)
        {
            var existingUser = await _userManager.FindByEmailAsync(email);
            return existingUser == null;
        }

        // 🔹 تحقق من أن رقم الهاتف غير مكرر
        private async Task<bool> BeUniquePhoneNumber(string phone, CancellationToken cancellationToken)
        {
            var existingUser = await _userManager.Users
                .FirstOrDefaultAsync(u => u.PhoneNumber == phone, cancellationToken);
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

        // 🔹 تحقق من أن الـ RoleId موجود
        private async Task<bool> RoleExists(string roleId, CancellationToken cancellationToken)
        {
            var role = await _roleManager.FindByIdAsync(roleId);
            return role != null;
        }

        // 🔹 تحقق من أن الدولة LKCountryId موجودة
        private async Task<bool> CountryExists(Guid countryId, CancellationToken cancellationToken)
        {
            return await _unitOfWork.LKRepository<Domain.Entities.LookUps.LKCountries>().GetAllNoTracking()
                .AnyAsync(c => c.Id == countryId, cancellationToken);
        }
        private bool BeAtLeastThreeNames(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                return false;

            var names = fullName
                .Trim()
                .Split(' ', StringSplitOptions.RemoveEmptyEntries);

            return names.Length >= 3;
        }
    }
}
