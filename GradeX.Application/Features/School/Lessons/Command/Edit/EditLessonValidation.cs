namespace GradeX.Application.Features.School.Lessons.Command.Edit
{
    public class EditLessonValidation : AbstractValidator<EditLessonCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public EditLessonValidation(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> _localizer)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.Lessons)
                .NotEmpty()
                .WithMessage(_localizer["LESSONS_REQUIRED"]);

            RuleForEach(x => x.Lessons).ChildRules(lesson =>
            {
                lesson.RuleFor(x => x.Id)
                    .NotEmpty()
                    .WithMessage(_localizer["LESSON_REQUIRED"]);

                lesson.RuleFor(x => x.GradeId)
                    .MustAsync(GradeExists)
                    .WithMessage(_localizer["GRADE_NOT_FOUND"]);

                lesson.RuleFor(x => x.MaterialId)
                    .MustAsync(MaterialExists)
                    .WithMessage(_localizer["MATERIAL_NOT_FOUND"]);

                lesson.RuleFor(x => x.BookId)
                    .MustAsync(BookExists)
                    .WithMessage(_localizer["BOOK_NOT_FOUND"]);

                lesson.RuleFor(x => x.SchoolBranchesId)
                    .MustAsync(SchoolBranchExists)
                    .WithMessage(_localizer["SCHOOL_BRANCH_NOT_FOUND"]);

                lesson.RuleFor(x => x.ClassroomId)
                    .MustAsync(ClassroomExists)
                    .WithMessage(_localizer["CLASSROOM_NOT_FOUND"]);

                lesson.RuleFor(x => x.TeacherId)
                    .MustAsync(TeacherExists)
                    .WithMessage(_localizer["TEACHER_NOT_FOUND"]);
            });
        }

        #region Exists Checks

        private async Task<bool> GradeExists(Guid id, CancellationToken cancellationToken)
        {
            return await _unitOfWork
                .Repository<Domain.Entities.Education.Grade>()
                .GetAllNoTracking()
                .AnyAsync(x => x.Id == id && !x.IsDeleted, cancellationToken);
        }

        private async Task<bool> BookExists(Guid? id, CancellationToken cancellationToken)
        {
            if (!id.HasValue)
                return false;

            return await _unitOfWork
                .Repository<Domain.Entities.Books.Book>()
                .GetAllNoTracking()
                .AnyAsync(x => x.Id == id.Value && !x.IsDeleted, cancellationToken);
        }

        private async Task<bool> MaterialExists(Guid id, CancellationToken cancellationToken)
        {
            return await _unitOfWork
                .Repository<Domain.Entities.Education.Material>()
                .GetAllNoTracking()
                .AnyAsync(x => x.Id == id && !x.IsDeleted, cancellationToken);
        }

        private async Task<bool> ClassroomExists(Guid id, CancellationToken cancellationToken)
        {
            return await _unitOfWork
                .Repository<Domain.Entities.Education.Classroom>()
                .GetAllNoTracking()
                .AnyAsync(x => x.Id == id && !x.IsDeleted, cancellationToken);
        }

        private async Task<bool> TeacherExists(Guid id, CancellationToken cancellationToken)
        {
            return await _unitOfWork
                .Repository<Domain.Entities.Teachers.Teacher>()
                .GetAllNoTracking()
                .AnyAsync(x => x.Id == id && !x.IsDeleted, cancellationToken);
        }

        private async Task<bool> SchoolBranchExists(Guid id, CancellationToken cancellationToken)
        {
            return await _unitOfWork
                .Repository<Domain.Entities.School.SchoolBranches>()
                .GetAllNoTracking()
                .AnyAsync(x => x.Id == id && !x.IsDeleted, cancellationToken);
        }

        #endregion
    }
}