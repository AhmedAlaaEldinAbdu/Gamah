using System.Text.RegularExpressions;

namespace GradeX.Application.Features.StudentDelegation.Command.Update
{
    public class UpdateStudentDelegationValidator : AbstractValidator<UpdateStudentDelegationCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateStudentDelegationValidator(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> _localizer)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.Dto.FullName)
              .NotEmpty();

            RuleFor(x => x.Dto.OtherPersonName)
                .NotEmpty()
                .When(x => x.Dto.PersonType == DelegationPersonType.Other);

            RuleFor(x => x.Dto.CarPlateLetters)
                .NotEmpty()
                .When(x => x.Dto.PersonType == DelegationPersonType.Driver);

            RuleFor(x => x.Dto.CarPlateNumbers)
                .NotEmpty()
                .When(x => x.Dto.PersonType == DelegationPersonType.Driver);

            RuleFor(x => x.Dto.DrivingLicenseImagePath)
                .NotEmpty()
                .When(x => x.Dto.PersonType == DelegationPersonType.Driver);

            RuleFor(x => x.Dto.StudentId)
                .MustAsync(async (studentId, cancellation) =>
                {
                    return await _unitOfWork.Repository<Domain.Entities.Students.Student>()
                        .GetAllNoTracking()
                        .AnyAsync(g => g.Id == studentId, cancellationToken: cancellation);
                }).WithMessage(_localizer["StudentNotFound"]);

            RuleFor(x => x.Dto.IdentityNumber)
                .NotEmpty()
                .WithMessage(_localizer["IdentityNumberIsRequired"])
                .MustAsync(async (command, identityNumber, cancellation) =>
                {
                    var student = await _unitOfWork.Repository<Domain.Entities.Students.Student>()
                        .GetAllNoTracking()
                        .Include(s => s.Nationality)
                        .FirstOrDefaultAsync(s => s.Id == command.Dto.StudentId, cancellation);

                    if (student?.Nationality == null)
                        return true;

                    var countryCode = student.Nationality.CountryCode?.ToUpper();

                    return countryCode switch
                    {
                        "KSA" => Regex.IsMatch(identityNumber, @"^[12]\d{9}$"),
                        "EGY" => Regex.IsMatch(identityNumber, @"^\d{14}$"),
                        _ => Regex.IsMatch(identityNumber, @"^[a-zA-Z0-9]{5,20}$")
                    };
                })
                .WithMessage(_localizer["InvalidIdentityNumberForNationality"]);

            When(x => x.Dto.DurationType == DelegationDurationType.Temporary, () =>
            {
                RuleFor(x => x.Dto.StartDate)
                    .NotNull()
                    .WithMessage(_localizer["StartDateIsRequiredForTemporaryDelegation"]);

                RuleFor(x => x.Dto.EndDate)
                    .NotNull()
                    .WithMessage(_localizer["EndDateIsRequiredForTemporaryDelegation"]);

                RuleFor(x => x)
                    .Must(x => x.Dto.EndDate > x.Dto.StartDate)
                    .WithMessage(_localizer["EndDateMustBeLaterThanStartDate"]);
            });

            When(x => x.Dto.DurationType == DelegationDurationType.Permanent, () =>
            {
                RuleFor(x => x.Dto.StartDate)
                    .Null()
                    .WithMessage(_localizer["StartDateShouldn'tBeProvidedForPermanentDelegation"]);

                RuleFor(x => x.Dto.EndDate)
                    .Null()
                    .WithMessage(_localizer["EndDateShouldn'tBeProvidedForPermanentDelegation"]);
            });
        }
    }
}