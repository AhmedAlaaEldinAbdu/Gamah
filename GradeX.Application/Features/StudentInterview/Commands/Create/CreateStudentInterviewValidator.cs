using GradeX.Infrastructure.Migrations;
using static GradeX.Domain.Constants.PermissionConstants;

namespace GradeX.Application.Features.StudentInterviews.Commands.Create
{
    public class CreateStudentInterviewValidator : AbstractValidator<CreateStudentInterviewCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateStudentInterviewValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.Dto)
                .NotNull().WithMessage("Dto is required.")
                .SetValidator(new CreateStudentInterviewDtoValidator(_unitOfWork));
        }
    }

    // 👇 Validator للـ Dto نفسه
    public class CreateStudentInterviewDtoValidator : AbstractValidator<CreateStudentInterviewDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateStudentInterviewDtoValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.StudentId)
                .NotEmpty().WithMessage("StudentId is required.")
                .MustAsync(StudentExists).WithMessage("Student not found.");


            RuleFor(x => x.InterviewDate)
                .NotEmpty().WithMessage("InterviewDate is required.")
                .LessThanOrEqualTo(DateTime.UtcNow.AddDays(7))
                .WithMessage("InterviewDate is not valid.");


            RuleFor(x => x.SupervisorId)
                .NotEmpty().WithMessage("InterviewerId is required.")
                .MustAsync(UserExists).WithMessage("Interviewer not found.");
            // مثال: منع تكرار مقابلة بنفس اليوم لنفس الطالب
            RuleFor(x => x)
                .MustAsync(NoDuplicateInterviewSameDay)
                .WithMessage("Student already has an interview on the same day.");
        }

        private async Task<bool> StudentExists(Guid studentId, CancellationToken ct)
        {
            return await _unitOfWork.Repository<Domain.Entities.Students.Student>()
                .ExistsAsync(s => s.Id == studentId);
        }

        private async Task<bool> UserExists(Guid userId, CancellationToken ct)
        {
            return await _unitOfWork.Repository<Domain.Entities.Teachers.Teacher>()
                .ExistsAsync(u => u.Id == userId);
        }

        private async Task<bool> NoDuplicateInterviewSameDay(CreateStudentInterviewDto dto, CancellationToken ct)
        {
            var day = dto.InterviewDate.Date;
            return !await _unitOfWork.Repository<StudentInterview>()
                .ExistsAsync(i => i.StudentId == dto.StudentId && i.InterviewDate.Date == day);
        }
    }
}


