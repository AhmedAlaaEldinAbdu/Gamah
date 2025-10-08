
using FluentValidation;
using GradeX.Application.Features.Education.Grade.Command.CreateGrade;
using GradeX.Application.Features.Education.Grade.Dtos;
using GradeX.Infrastructure.UnitOfWorks;
using Microsoft.EntityFrameworkCore;

namespace GradeX.Application.Features.Education.Grade.Validation
{
    public class CreateGradeListDtoValidator : AbstractValidator<CreateGradeCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateGradeListDtoValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.createGradeDtos)
                .NotEmpty().WithMessage("GRADES_LIST_REQUIRED");

            RuleForEach(x => x.createGradeDtos).SetValidator(new CreateGradeDtoValidator(_unitOfWork));
        }
    }

    public class CreateGradeDtoValidator : AbstractValidator<CreateGradeDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateGradeDtoValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.NameAr)
                .NotEmpty().WithMessage("NAME_AR_REQUIRED")
                .Matches(@"^[\u0600-\u06FF\s]+$").WithMessage("NAME_AR_INVALID_FORMAT");

            RuleFor(x => x.NameEn)
                .NotEmpty().WithMessage("NAME_EN_REQUIRED")
                .Matches(@"^[A-Za-z\s]+$").WithMessage("NAME_EN_INVALID_FORMAT");

            RuleFor(x => x.age)
                .NotNull().WithMessage("AGE_REQUIRED")
                .InclusiveBetween(3, 18).WithMessage("AGE_MUST_BE_BETWEEN_3_AND_18");
            RuleFor(x => x.AcademicSubSystemId)
                           .NotEmpty().WithMessage("ACADEMIC_SUBSYSTEM_ID_REQUIRED")
                           .MustAsync(AcademicSubSystemExists).WithMessage("ACADEMIC_SUBSYSTEM_NOT_FOUND");
        }
        private async Task<bool> AcademicSubSystemExists(Guid academicSubSystemId, CancellationToken cancellationToken)
        {
            var repo = _unitOfWork.Repository<Domain.Entities.Education.AcademicSubSystem>();
            return await repo.GetAllNoTracking().AnyAsync(x => x.Id == academicSubSystemId, cancellationToken);
        }
    }
}

