using FluentValidation;

namespace GradeX.Application.Features.TeacherMessages.Commands.Create
{
    public class CreateTeacherMessageValidator
        : AbstractValidator<CreateTeacherMessageCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateTeacherMessageValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            // ===============================
            // Basic Required Fields
            // ===============================

            RuleFor(x => x.TeacherId)
                .NotEmpty()
                .WithMessage("TEACHER_REQUIRED");

            RuleFor(x => x.message)
                .NotEmpty()
                .WithMessage("MESSAGE_REQUIRED")
                .MaximumLength(2000)
                .WithMessage("MESSAGE_TOO_LONG");

            RuleFor(x => x.SendType)
                .NotNull()
                .IsInEnum()
                .WithMessage("INVALID_MESSAGE_TYPE");

  

            // ===============================
            // Selected Students
            // ===============================
            When(x => x.    SendType == SendType.SelectedStudents, () =>
            {
                RuleFor(x => x.StudentIds)
                    .NotNull()
                    .WithMessage("STUDENTS_REQUIRED")
                    .Must(ids => ids.Any(id => id != Guid.Empty))
                    .WithMessage("STUDENTS_REQUIRED");

            });

            // ===============================
            // All Classroom Students
            // ===============================
            When(x => x.SendType == SendType.AllClassroomStudents, () =>
            {
                RuleFor(x => x.ClassroomId)
                    .NotEmpty()
                    .WithMessage("CLASSROOM_REQUIRED");

                RuleFor(x => x.GradeId)
                    .NotEmpty()
                    .WithMessage("GRADE_REQUIRED");

                RuleFor(x => x.StudentIds)
                    .Empty()
                    .WithMessage("STUDENTS_NOT_ALLOWED");
            });

            // ===============================
            // School Message
            // ===============================
            When(x => x.    SendType == SendType.School, () =>
            {
                RuleFor(x => x.ClassroomId)
                    .Empty()
                    .WithMessage("CLASSROOM_NOT_ALLOWED");

                RuleFor(x => x.GradeId)
                    .Empty()
                    .WithMessage("GRADE_NOT_ALLOWED");

                RuleFor(x => x.StudentIds)
                    .Empty()
                    .WithMessage("STUDENTS_NOT_ALLOWED");
            });

            // ===============================
            // Attachments (Optional)
            // ===============================
            RuleForEach(x => x.Attachments)
                .Must(file => file == null || file.Length <= 10 * 1024 * 1024)
                .WithMessage("FILE_SIZE_EXCEEDED");
        }
    }
}
