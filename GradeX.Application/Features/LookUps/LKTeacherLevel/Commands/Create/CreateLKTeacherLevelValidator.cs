

using GradeX.Application.Features.LKQualifications.Commands.Create;

namespace GradeX.Application.Features.LKTeacherLevels.Commands.Create
{
    public class CreateLKTeacherLevelValidator : AbstractValidator<CreateLKTeacherLevelCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateLKTeacherLevelValidator(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> _localizer)
        {
                _unitOfWork = unitOfWork;
                RuleFor(x => x.Dto.ArabicName)
        .NotEmpty().WithMessage(_localizer["NAME_IS_REQUIRED"])
        .Matches(@"^[\u0600-\u06FF\s]+$")
        .WithMessage(_localizer["NAME_MUST_BE_ARABIC"]);

            RuleFor(x => x.Dto.EnglishName)
                .NotEmpty().WithMessage(_localizer["NAME_IS_REQUIRED"])
                .Matches(@"^[A-Za-z\s]+$")
                .WithMessage(_localizer["NAME_MUST_BE_ENGLISH"]);

            RuleFor(x => x)
                .Must(IsUniqueNameCombination)
                .WithMessage(_localizer["THE_COMBINATION_OF_NAME-EN_AND_NAME-AR_MUST_BE_UNIQUE"]);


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
