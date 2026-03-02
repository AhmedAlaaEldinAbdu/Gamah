namespace GradeX.Application.Features.Classrooms.Commands.Update
{
    public class UpdateClassroomValidator : AbstractValidator<UpdateClassroomCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateClassroomValidator(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> _localizer)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.Id)
                .NotEmpty().WithMessage(_localizer["CLASSROOM_ID_REQUIRED"])
                .MustAsync(async (id, cancellation) =>
                {
                    var exists = await _unitOfWork.Repository<Classroom>().ExistsAsync(id);
                    return exists;
                })
                .WithMessage(_localizer["CLASSROOM_NOT_FOUND"]);

            RuleFor(x => x.Dto)
                .NotNull().WithMessage(_localizer["CLASSROOM_DATA_REQUIRED"]);

            When(x => x.Dto != null, () =>
            {
                RuleFor(x => x.Dto.Name)
                    .NotEmpty().WithMessage(_localizer["CLASSROOM_NAME_REQUIRED"])
                    .MaximumLength(200).WithMessage("CLASSROOM_NAME_CANNOT_EXCEED_200_CHARACTERS");

                RuleFor(x => x.Dto.Alias)
                    .MaximumLength(100).WithMessage(_localizer["ALIAS_CANNOT_EXCEED_100_CHARACTERS"]);

                RuleFor(x => x.Dto.StudentNumber)
                    .GreaterThan(0).WithMessage(_localizer["STUDENT_NUMBER_MUST_BE_GREATER_THAN_ZERO"]);

                RuleFor(x => x.Dto.Note)
                    .MaximumLength(500).WithMessage(_localizer["NOTE_CANNOT_EXCEED_500_CHARACTERS"]);

                // التحقق من وجود AcademicSystemId
                RuleFor(x => x.Dto.AcademicSystemId)
                    .NotEmpty().WithMessage(_localizer["ACADEMIC_SYSTEM_REQUIRED"])
                    .MustAsync(async (id, cancellation) =>
                    {
                        var exists = await _unitOfWork.Repository<AcademicSystem>().ExistsAsync(id);
                        return exists;
                    }).WithMessage(_localizer["ACADEMIC_SYSTEM_DOSENT_EXSIT"]);

                // التحقق من أن الـ Grade يتبع نفس AcademicSystem
                RuleFor(x => x.Dto.GradeId)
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
