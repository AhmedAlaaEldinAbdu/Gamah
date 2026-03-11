namespace GradeX.Application.Features.StudentHomework.Command.Create
{
    public class CreateStudentHomeworkValidator : AbstractValidator<CreateStudentHomeworkCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateStudentHomeworkValidator(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> _localizer)
        {
            _unitOfWork = unitOfWork;
            RuleFor(x => x.Dto.SchoolBrancheId)
               .MustAsync(async (schoolId, cancellation) =>
               {
                   if (schoolId == null) return true; // لو مش محدد، يبقى اختياري
                   return await _unitOfWork.Repository<Domain.Entities.School.SchoolBranches>()
                       .GetAllNoTracking()
                       .AnyAsync(s => s.Id == schoolId, cancellationToken: cancellation);
               }).WithMessage(_localizer["SCHOOL_BRANCH_NOT_FOUND"]);

            RuleFor(x => x.Dto.MaterialId)
                .MustAsync(async (materialId, cancellation) =>
                {

                    return await _unitOfWork.Repository<Material>()
                        .GetAllNoTracking()
                        .AnyAsync(g => g.Id == materialId, cancellationToken: cancellation);
                }).WithMessage(_localizer["MATERIAL_NOT_FOUND"]);
            RuleFor(x => x.Dto.StudentId)
             .MustAsync(async (studentId, cancellation) =>
             {

                 return await _unitOfWork.Repository<Domain.Entities.Students.Student>()
                     .GetAllNoTracking()
                     .AnyAsync(g => g.Id == studentId, cancellationToken: cancellation);
             }).WithMessage(_localizer["StudentNotFound"]);
        }
    }
}
