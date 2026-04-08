namespace GradeX.Application.Features.TeacherMessages.Commands.Create
{
    public class CreateTeacherMessageValidator
        : AbstractValidator<CreateTeacherMessageCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateTeacherMessageValidator(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> _localizer)
        {
            _unitOfWork = unitOfWork;

            // ===============================
            // Basic Required Fields
            // ===============================

            RuleFor(x => x.TeacherId)
                .NotEmpty()
                .WithMessage(_localizer["TEACHER_REQUIRED"]);

            RuleFor(x => x.message)
                .NotEmpty()
                .WithMessage(_localizer["MESSAGE_REQUIRED"])
                .MaximumLength(2000)
                .WithMessage(_localizer["MESSAGE_TOO_LONG"]);

            RuleFor(x => x.SendType)
                .NotNull()
                .IsInEnum()
                .WithMessage(_localizer["INVALID_MESSAGE_TYPE"]);



            // ===============================
            // Selected Students
            // ===============================
            When(x => x.SendType == SendType.SelectedStudents, () =>
            {
                RuleFor(x => x.StudentIds)
                    .NotNull()
                    .WithMessage(_localizer["STUDENTS_REQUIRED"])
                    .Must(ids => ids.Any(id => id != Guid.Empty))
                    .WithMessage(_localizer["STUDENTS_REQUIRED"]);

            });

            // ===============================
            // All Classroom Students
            // ===============================
            When(x => x.SendType == SendType.AllClassroomStudents, () =>
            {
                RuleFor(x => x.ClassroomId)
                    .NotEmpty()
                    .WithMessage(_localizer["CLASSROOM_REQUIRED"]);

                RuleFor(x => x.GradeId)
                    .NotEmpty()
                    .WithMessage(_localizer["GRADE_REQUIRED"]);

                RuleFor(x => x.StudentIds)
                    .Empty()
                    .WithMessage(_localizer["STUDENTS_NOT_ALLOWED"]);
            });

            // ===============================
            // School Message
            // ===============================
            When(x => x.SendType == SendType.School, () =>
            {
                RuleFor(x => x.ClassroomId)
                    .Empty()
                    .WithMessage(_localizer["CLASSROOM_NOT_ALLOWED"]);

                RuleFor(x => x.GradeId)
                    .Empty()
                    .WithMessage(_localizer["GRADE_NOT_ALLOWED"]);

                RuleFor(x => x.StudentIds)
                    .Empty()
                    .WithMessage(_localizer["STUDENTS_NOT_ALLOWED"]);
            });
        }
    }
}
