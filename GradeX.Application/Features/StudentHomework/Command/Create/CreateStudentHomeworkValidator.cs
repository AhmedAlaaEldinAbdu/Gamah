

using GradeX.Application.Features.StudentHomework.Dto;

namespace GradeX.Application.Features.StudentHomework.Command.Create
{
    public class CreateStudentHomeworkValidator : AbstractValidator<CreateStudentHomeworkCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateStudentHomeworkValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            RuleFor(x => x.Dto.SchoolBrancheId)
               .MustAsync(async (schoolId, cancellation) =>
               {
                   if (schoolId == null) return true; // لو مش محدد، يبقى اختياري
                   return await _unitOfWork.Repository<Domain.Entities.School.SchoolBranches>()
                       .GetAllNoTracking()
                       .AnyAsync(s => s.Id == schoolId, cancellationToken: cancellation);
               }).WithMessage("School branch not found.");

            RuleFor(x => x.Dto.MaterialId)
                .MustAsync(async (materialId, cancellation) =>
                {
                    
                    return await _unitOfWork.Repository<Material>()
                        .GetAllNoTracking()
                        .AnyAsync(g => g.Id == materialId, cancellationToken: cancellation);
                }).WithMessage("Material not found.");
            RuleFor(x => x.Dto.StudentId)
             .MustAsync(async (studentId, cancellation) =>
             {
                
                 return await _unitOfWork.Repository<Domain.Entities.Students.Student>()
                     .GetAllNoTracking()
                     .AnyAsync(g => g.Id == studentId, cancellationToken: cancellation);
             }).WithMessage("Student not found.");
        }
    }
}
