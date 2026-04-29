using System.Text.RegularExpressions;

namespace GradeX.Application.Features.School.Contract.Command.Create
{
    public class CreateSchoolContractValidation : AbstractValidator<CreateSchoolContractCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateSchoolContractValidation(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> localizer)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.Dto.SchoolBranchId)
                .NotEmpty().WithMessage(localizer["SCHOOL_BRANCH_REQUIRED"])
                .MustAsync(SchoolBranchExists)
                .WithMessage(localizer["SCHOOL_BRANCH_NOT_FOUND"]);

            RuleFor(x => x.Dto.PhoneNumber)
                .MustAsync(ValidatePhoneByBranch)
                .WithMessage(localizer["PHONE_NUMBER_INVALID_FORMAT"])
                .When(x => !string.IsNullOrWhiteSpace(x.Dto.PhoneNumber));

            RuleFor(x => x.Dto.MobileNumber)
                .NotEmpty().WithMessage(localizer["PHONE_REQUIRED"])
                .MustAsync(ValidatePhoneByBranch)
                .WithMessage(localizer["PHONE_NUMBER_INVALID_FORMAT"]);

            RuleFor(x => x.Dto.Email)
                .EmailAddress().WithMessage(localizer["InvalidEmailFormat"])
                .When(x => !string.IsNullOrWhiteSpace(x.Dto.Email));

            RuleFor(x => x.Dto.RepresentativeName)
                .NotEmpty().WithMessage(localizer["REPRESENTATIVE_NAME_REQUIRED"]);

            RuleFor(x => x.Dto.RepresentativePosition)
                .NotEmpty().WithMessage(localizer["REPRESENTATIVE_PPOSITION_REQUIRED"]);

            RuleFor(x => x.Dto.CommercialRegister)
                .NotEmpty().WithMessage(localizer["COMMERCIAL_REGISTER_REQUIRED"]);

            RuleFor(x => x.Dto.NationalAddress)
                .NotEmpty().WithMessage(localizer["NATIONAL_ADDRESS_REQUIRED"]);

            RuleFor(x => x.Dto.NationalityId)
                .NotEmpty().WithMessage(localizer["NATIONALITY_REQUIRED"]);

            RuleFor(x => x.Dto.WithdrawalPeriods)
                .NotNull().WithMessage(localizer["WITHDRAWAL_PERIODS_REQUIRED"])
                .Must(w => w != null && w.Any()).WithMessage(localizer["WITHDRAWAL_PERIODS_REQUIRED"]);

            RuleForEach(x => x.Dto.WithdrawalPeriods)
                .ChildRules(period =>
                {
                    period.RuleFor(p => p.WithdrawalPeriodText)
                        .NotEmpty().WithMessage(localizer["WITHDRAWAL_PERIOD_TEXT_REQUIRED"]);

                    period.RuleFor(p => p.AdminFeeDiscountPercentage)
                        .InclusiveBetween(0, 100)
                        .WithMessage(localizer["INVALID_DISCOUNT_PERCENTAGE"]);

                    period.RuleFor(p => p.TotalFees)
                        .GreaterThanOrEqualTo(0)
                        .WithMessage(localizer["INVALID_TOTAL_FEES"]);
                });
        }
        private async Task<bool> SchoolBranchExists(Guid branchId, CancellationToken cancellationToken)
        {
            return await _unitOfWork
                .Repository<Domain.Entities.School.SchoolBranches>()
                .GetAllNoTracking()
                .AnyAsync(b => b.Id == branchId && !b.IsDeleted, cancellationToken);
        }
        private async Task<bool> ValidatePhoneByBranch(CreateSchoolContractCommand command, string phone, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return false;

            var countryCode = await _unitOfWork
                .Repository<Domain.Entities.School.SchoolBranches>()
                .GetAllNoTracking()
                .Where(b => b.Id == command.Dto.SchoolBranchId && !b.IsDeleted)
                .Select(b => b.LKCountry.CountryCode)
                .FirstOrDefaultAsync(cancellationToken);

            if (countryCode == null)
                return false;

            return IsValidPhoneForCountry(countryCode, phone);
        }
        private bool IsValidPhoneForCountry(string countryCode, string phone)
        {
            phone = phone.Replace(" ", "").Trim();

            return countryCode switch
            {
                "EGY" => Regex.IsMatch(phone, @"^(\+20|0)?1[0-2,5]\d{8}$"),  // مصر
                "KSA" => Regex.IsMatch(phone, @"^(\+966|0)?5\d{8}$"),         // السعودية
                _ => Regex.IsMatch(phone, @"^\+?\d{7,15}$")               // باقي الدول
            };
        }
    }
}