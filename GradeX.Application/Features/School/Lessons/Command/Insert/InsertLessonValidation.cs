namespace GradeX.Application.Features.School.Lessons.Command.Insert
{
    public class InsertLessonValidation : AbstractValidator<InsertLessonCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public InsertLessonValidation(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> _localizer)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.LessonDto.GradeId)
                .MustAsync(GradeExists)
                .WithMessage(x => "GRADE_NOT_FOUND");

            RuleFor(x => x.LessonDto.MaterialId)
                .MustAsync(MaterialExists)
                .WithMessage(x => _localizer["MATERIAL_NOT_FOUND"]);

            RuleFor(x => x.LessonDto.BookId)
                .NotNull()
                .MustAsync(BookExists)
                .WithMessage(x => _localizer["BOOK_NOT_FOUND"]);

            RuleFor(x => x.LessonDto.SchoolBranchesId)
                .MustAsync(SchoolBranchExists)
                .WithMessage(x => _localizer["SCHOOL_BRANCH_NOT_FOUND"]);

            RuleFor(x => x.LessonDto.ClassroomId)
                .MustAsync(ClassroomExists)
                .WithMessage(x => _localizer["CLASSROOM_NOT_FOUND"]);

            RuleFor(x => x.LessonDto.TeacherId)
                .MustAsync(TeacherExists)
                .WithMessage(x => _localizer["TEACHER_NOT_FOUND"]);

        }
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
    }
}
