

using GradeX.Application.Features.LKQualifications.Commands.Create;

namespace GradeX.Application.Features.LKTeacherLevels.Commands.Create
{
    public class CreateLKTeacherLevelValidator : AbstractValidator<CreateLKTeacherLevelCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateLKTeacherLevelValidator(IUnitOfWork unitOfWork)
        {
                _unitOfWork = unitOfWork;
                RuleFor(x => x.Dto.ArabicName)
        .NotEmpty().WithMessage("NAME_IS_REQUIRED")
        .Matches(@"^[\u0600-\u06FF\s]+$")
        .WithMessage("NAME_MUST_BE_ARABIC");

            RuleFor(x => x.Dto.EnglishName)
                .NotEmpty().WithMessage("NAME_IS_REQUIRED")
                .Matches(@"^[A-Za-z\s]+$")
                .WithMessage("NAME_MUST_BE_ENGLISH");

            RuleFor(x => x)
                .Must(IsUniqueNameCombination)
                .WithMessage("The combination of NameAr and NameEn must be unique.");


        }
        private bool IsUniqueNameCombination(CreateLKTeacherLevelCommand command)
        {
            var repository = _unitOfWork.LKRepository<Domain.Entities.LookUps.LKTeacherLevel>();

            var entities = repository.GetAllNoTracking()
                .Where(x => !x.IsDeleted)
                .AsEnumerable(); // هنا التحويل لل memory

            var duplicate = entities.FirstOrDefault(x =>
                command.Dto.ArabicName == x.ArabicName || command.Dto.EnglishName == x.EnglishName);

            return duplicate == null;
        }


    }
}
