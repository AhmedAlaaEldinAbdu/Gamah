namespace GradeX.Application.Features.Classrooms.Commands.Create
{
    public class CreateClassroomValidator : AbstractValidator<CreateClassroomCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateClassroomValidator(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> _localizer)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.Dtos)
                .NotEmpty().WithMessage(_localizer["AT_LEAST_ONE_CLASSROOM_REQUIRED"]);

            RuleForEach(x => x.Dtos).ChildRules(classroom =>
            {
                classroom.RuleFor(x => x.Name)
                    .NotEmpty().WithMessage(_localizer["CLASSROOM_NAME_REQUIRED"])
                    .MaximumLength(200).WithMessage(_localizer["CLASSROOM_NAME_CANNOT_EXCEED_200_CHARACTERS"]);

                classroom.RuleFor(x => x.Alias)
                    .MaximumLength(100).WithMessage(_localizer["ALIAS_CANNOT_EXCEED_100_CHARACTERS"]);

                classroom.RuleFor(x => x.StudentNumber)
                    .GreaterThan(0).WithMessage(_localizer["STUDENT_NUMBER_MUST_BE_GREATER_THAN_ZERO"]);

                classroom.RuleFor(x => x.Note)
                    .MaximumLength(500).WithMessage(_localizer["NOTE_CANNOT_EXCEED_500_CHARACTERS"]);

                // التحقق من AcademicSystemId
                classroom.RuleFor(x => x.AcademicSystemId)
                    .NotEmpty().WithMessage(_localizer["ACADEMIC_SYSTEM_REQUIRED"])
                    .MustAsync(async (id, cancellation) =>
                    {
                        var exists = await _unitOfWork.Repository<AcademicSystem>().ExistsAsync(id);
                        return exists;
                    }).WithMessage(_localizer["ACADEMIC_SYSTEM_DOSENT_EXSIT"]);

                // التحقق من GradeId
                classroom.RuleFor(x => x.GradeId)
                    .NotEmpty().WithMessage(_localizer["GRADE_REQUIRED"])
                    .MustAsync(async (id, cancellation) =>
                    {
                        var exists = await _unitOfWork.Repository<Grade>().ExistsAsync(id);
                        return exists;
                    }).WithMessage(_localizer["GRADE_DOESNT_EXSIT"]);
            });
        }
    }
}
