namespace GradeX.Application.Features.StudentInterviews.Commands.Create
{
    public class CreateStudentInterviewValidator : AbstractValidator<CreateStudentInterviewCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
    }

    // 👇 Validator للـ Dto نفسه
    public class CreateStudentInterviewDtoValidator : AbstractValidator<CreateStudentInterviewDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateStudentInterviewDtoValidator(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> _localizer)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.StudentId)
                .NotEmpty().WithMessage(_localizer["StudentIdRequired"])
                .MustAsync(StudentExists).WithMessage(_localizer["StudentNotFound"]);


            RuleFor(x => x.InterviewDate)
                .NotEmpty().WithMessage(_localizer["InterviewDateIsRequired"])
                .LessThanOrEqualTo(DateTime.UtcNow.AddDays(7))
                .WithMessage("InterviewDateIsn'tValid");


            // مثال: منع تكرار مقابلة بنفس اليوم لنفس الطالب
            RuleFor(x => x)
                .MustAsync(NoDuplicateInterviewSameDay)
                .WithMessage(_localizer["StudentAlreadyHasAnInterviewOnTheSameDay"]);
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


