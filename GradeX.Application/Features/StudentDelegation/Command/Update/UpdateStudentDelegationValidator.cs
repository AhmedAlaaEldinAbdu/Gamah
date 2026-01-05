
namespace GradeX.Application.Features.StudentDelegation.Command.Update
{
    public class UpdateStudentDelegationValidator : AbstractValidator<UpdateStudentDelegationCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateStudentDelegationValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.Dto.FullName)
              .NotEmpty();

            RuleFor(x => x.Dto.MobileNumber)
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
        }
    }
}
