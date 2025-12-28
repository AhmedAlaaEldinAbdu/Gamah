namespace GradeX.Application.Features.School.Lessons.Command.Insert
{
    public class InsertLessonValidation : AbstractValidator<InsertLessonCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public InsertLessonValidation(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.LessonDto.GradeId)
                .MustAsync(GradeExists)
                .WithMessage(x => "GradeIdNOT_FOUND");

            RuleFor(x => x.LessonDto.MaterialId)
                .MustAsync(MaterialExists)
                .WithMessage(x => "MaterialIdNOT_FOUND");

            RuleFor(x => x.LessonDto.BookId)
                .NotNull()
                .MustAsync(BookExists)
                .WithMessage(x => "BookIdNOT_FOUND");

            RuleFor(x => x.LessonDto.SchoolBranchesId)
                .MustAsync(SchoolBranchExists)
                .WithMessage(x => "SchoolBranchIdNOT_FOUND");

            RuleFor(x => x.LessonDto.ClassroomId)
                .MustAsync(ClassroomExists)
                .WithMessage(x => "ClassroomIdNOT_FOUND");

            RuleFor(x => x.LessonDto.TeacherId)
                .MustAsync(TeacherExists)
                .WithMessage(x => "TeacherIdNOT_FOUND");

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
