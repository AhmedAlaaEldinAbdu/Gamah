namespace GradeX.Application.Features.Students.Commands.Create
{
    public class CreateStudentValidator : AbstractValidator<CreateStudentCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateStudentValidator(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> _localizer)
        {
            _unitOfWork = unitOfWork;
            RuleFor(x => x.Dto)
                .NotNull()
                .WithMessage(_localizer["STUDENT_REQUIRED"]);


            RuleFor(x => x.Dto.FirstName)
                .NotEmpty().WithMessage(_localizer["FIRST_NAME_REQUIRED"])
                .MaximumLength(50);

            RuleFor(x => x.Dto.SecondName)
                .NotEmpty().WithMessage(_localizer["SECOND_NAME_REQUIRED"])
                .MaximumLength(50);

            RuleFor(x => x.Dto.ThirdName)
                .NotEmpty().WithMessage(_localizer["THIRD_NAME_REQUIRED"])
                .MaximumLength(50);

            RuleFor(x => x.Dto.FourthName)
                .NotEmpty().WithMessage(_localizer["FOURTH_NAME_REQUIRED"])
                .MaximumLength(50);

            RuleFor(x => x.Dto.LKCountryId)
                .NotEmpty().WithMessage(_localizer["COUNTRY_REQUIRED"])
                .MustAsync(async (countryId, cancellation) =>
                {
                    return await _unitOfWork.LKRepository<LKCountries>()
                        .GetAllNoTracking()
                        .AnyAsync(c => c.Id == countryId, cancellationToken: cancellation);
                }).WithMessage(_localizer["COUNTRY_NOT_FOUND"]);

            RuleFor(x => x.Dto.SchoolBrancheId)
                .MustAsync(async (schoolId, cancellation) =>
                {
                    if (schoolId == null) return true; // لو مش محدد، يبقى اختياري
                    return await _unitOfWork.Repository<Domain.Entities.School.SchoolBranches>()
                        .GetAllNoTracking()
                        .AnyAsync(s => s.Id == schoolId, cancellationToken: cancellation);
                }).WithMessage(_localizer["SCHOOL_BRANCH_NOT_FOUND"]);

            RuleFor(x => x.Dto.GradeId)
                .MustAsync(async (gradeId, cancellation) =>
                {
                    if (gradeId == null) return true; // لو مش محدد، يبقى اختياري
                    return await _unitOfWork.Repository<Grade>()
                        .GetAllNoTracking()
                        .AnyAsync(g => g.Id == gradeId, cancellationToken: cancellation);
                }).WithMessage(_localizer["GRADE_NOT_FOUND"]);
            RuleFor(x => x.Dto.ClassroomId)
             .MustAsync(async (ClassroomId, cancellation) =>
             {
                 if (ClassroomId == null) return true; // لو مش محدد، يبقى اختياري
                 return await _unitOfWork.Repository<Classroom>()
                     .GetAllNoTracking()
                     .AnyAsync(g => g.Id == ClassroomId, cancellationToken: cancellation);
             }).WithMessage(_localizer["CLASSROOM_NOT_FOUND"]);

            RuleFor(x => x.Dto.DateOfBirth)
                .NotEmpty().WithMessage(_localizer["BIRTH_DATE_REQUIRED"])
                .LessThan(DateTime.Now).WithMessage(_localizer["BirthDateMustBeinThePast"]);

            RuleFor(x => x.Dto.HasDisability)
                .NotNull().WithMessage(_localizer["HasDisabilityRequired"]);

            RuleFor(x => x.Dto.DisabilityType)
                .NotEmpty().When(x => x.Dto.HasDisability)
                .WithMessage(_localizer["DisabilityTypeIsRequiredIfHasDisabilityIsTrue"]);

            RuleFor(x => x.Dto.ParentId)
                .NotEmpty().WithMessage(_localizer["PARENT_REQUIRED"])
                .MustAsync(async (parentId, cancellation) =>
                {
                    return await _unitOfWork.Repository<Domain.Entities.Parents.Parent>()
                        .GetAllNoTracking()
                        .AnyAsync(p => p.Id == parentId, cancellationToken: cancellation);
                }).WithMessage(_localizer["PARENT_NOT_FOUND"]);
        }
    }
}
