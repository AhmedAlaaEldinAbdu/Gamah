
using FluentValidation;

namespace GradeX.Application.Features.StudentDelegation.Command.Create
{
    public class CreateStudentDelegationValidator : AbstractValidator<CreateStudentDelegationCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateStudentDelegationValidator(IUnitOfWork unitOfWork)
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
            }).WithMessage("Student not found.");

            RuleFor(x => x.Dto.IdentityNumber)
            .NotEmpty()
            .WithMessage("IdentityNumberIsRequired")

            .Matches(@"^\d{14}$")
            .WithMessage("TheIdentityNumberMustbe14Digits.");

            When(x => x.Dto.DurationType == DelegationDurationType.Temporary, () =>
            {
                RuleFor(x => x.Dto.StartDate)
                    .NotNull()
                    .WithMessage("Start date is required for temporary delegation.");

                RuleFor(x => x.Dto.EndDate)
                    .NotNull()
                    .WithMessage("End date is required for temporary delegation.");

                RuleFor(x => x)
                    .Must(x => x.Dto.EndDate > x.Dto.StartDate)
                    .WithMessage("End date must be later than start date.");
            });

            When(x => x.Dto.DurationType == DelegationDurationType.Permanent, () =>
            {
                RuleFor(x => x.Dto.StartDate)
                    .Null()
                    .WithMessage("Start date should not be provided for permanent delegation.");

                RuleFor(x => x.Dto.EndDate)
                    .Null()
                    .WithMessage("End date should not be provided for permanent delegation.");
            });

        }
    }
}
