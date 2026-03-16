namespace GradeX.Application.Features.StudentDelegation.Command.Create
{
    public class CreateStudentDelegationValidator : AbstractValidator<CreateStudentDelegationCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateStudentDelegationValidator(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> _localizer)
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

            .Matches(@"^\d{14}$")
            .WithMessage(_localizer["TheIdentityNumberMustbe14Digits"]);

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
