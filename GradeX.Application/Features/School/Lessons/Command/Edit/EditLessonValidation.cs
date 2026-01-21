namespace GradeX.Application.Features.School.Lessons.Command.Edit
{
    public class EditLessonValidation : AbstractValidator<EditLessonCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public EditLessonValidation(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.Lessons)
                .NotEmpty()
                .WithMessage("LESSONS_REQUIRED");

            RuleForEach(x => x.Lessons).ChildRules(lesson =>
            {
                lesson.RuleFor(x => x.Id)
                    .NotEmpty()
                    .WithMessage("LessonId_REQUIRED");

                lesson.RuleFor(x => x.GradeId)
                    .MustAsync(GradeExists)
                    .WithMessage("GradeIdNOT_FOUND");

                lesson.RuleFor(x => x.MaterialId)
                    .MustAsync(MaterialExists)
                    .WithMessage("MaterialIdNOT_FOUND");

                lesson.RuleFor(x => x.BookId)
                    .MustAsync(BookExists)
                    .WithMessage("BookIdNOT_FOUND");

                lesson.RuleFor(x => x.SchoolBranchesId)
                    .MustAsync(SchoolBranchExists)
                    .WithMessage("SchoolBranchIdNOT_FOUND");

                lesson.RuleFor(x => x.ClassroomId)
                    .MustAsync(ClassroomExists)
                    .WithMessage("ClassroomIdNOT_FOUND");

                lesson.RuleFor(x => x.TeacherId)
                    .MustAsync(TeacherExists)
                    .WithMessage("TeacherIdNOT_FOUND");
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