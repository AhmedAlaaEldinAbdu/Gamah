using GradeX.Application.Features.Education.Grade.Command.UpdateGrade;

namespace GradeX.Application.Features.Education.Grade.Validation
{
    public class UpdateGradeCommandValidator : AbstractValidator<UpdateGradeCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateGradeCommandValidator(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> _localizer)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.Id)
                .NotEmpty().WithMessage(_localizer["GRADE_ID_REQUIRED"])
                .MustAsync(GradeExists).WithMessage(_localizer["NOT_FOUND"]);

            RuleFor(x => x.NameAr)
                .NotEmpty().WithMessage(_localizer["NAME_AR_REQUIRED"])
                .Matches(@"^[\u0600-\u06FF\s]+$").WithMessage(_localizer["NAME_AR_INVALID_FORMAT"]);

            RuleFor(x => x.NameEn)
                .NotEmpty().WithMessage(_localizer["NAME_EN_REQUIRED"])
                .Matches(@"^[A-Za-z\s]+$").WithMessage(_localizer["NAME_EN_INVALID_FORMAT"]);

            RuleFor(x => x.age)
                .NotNull().WithMessage(_localizer["AGE_REQUIRED"]);

            RuleFor(x => x.AcademicSubSystemId)
                .NotEmpty().WithMessage(_localizer["ACADEMIC_SUBSYSTEM_ID_REQUIRED"])
                .MustAsync(AcademicSubSystemExists).WithMessage(_localizer["ACADEMIC_SUBSYSTEM_NOT_FOUND"]);
        }

        private async Task<bool> GradeExists(Guid gradeId, CancellationToken cancellationToken)
        {
            var repo = _unitOfWork.Repository<Domain.Entities.Education.Grade>();
            return await repo.GetAllNoTracking().AnyAsync(x => x.Id == gradeId, cancellationToken);
        }

        private async Task<bool> AcademicSubSystemExists(Guid academicSubSystemId, CancellationToken cancellationToken)
        {
            var repo = _unitOfWork.Repository<Domain.Entities.Education.AcademicSubSystem>();
            return await repo.GetAllNoTracking().AnyAsync(x => x.Id == academicSubSystemId, cancellationToken);
        }
    }
}

