namespace GradeX.Application.Features.LKQualifications.Commands.Update
{
    public class UpdateLKQualificationValidator : AbstractValidator<UpdateLKQualificationCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateLKQualificationValidator(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> _localizer)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.Dto.NameAr)
                .NotEmpty().WithMessage(_localizer["NAME_AR_REQUIRED"])
                .Matches(@"^[\u0600-\u06FF\s]+$")
                .WithMessage(_localizer["NAME_MUST_BE_ARABIC"]);

            RuleFor(x => x.Dto.NameEn)
                .NotEmpty().WithMessage(_localizer["NAME_EN_REQUIRED"])
                .Matches(@"^[A-Za-z\s]+$")
                .WithMessage(_localizer["NAME_MUST_BE_ENGLISH"]);

            RuleFor(x => x)
                .Must(IsUniqueNameCombination)
                .WithMessage(_localizer["THE_COMBINATION_OF_NAME-EN_AND_NAME-AR_MUST_BE_UNIQUE"]);
        }
        private bool IsUniqueNameCombination(UpdateLKQualificationCommand command)
        {
            var dto = command.Dto;

            var exists = _unitOfWork
                .LKRepository<Domain.Entities.LookUps.LKQualification>()
                .GetAllAsTracking(f =>
                    !f.IsDeleted &&
                    f.Id != command.Id && // تجاهل نفس العنصر
                    (f.ArabicName == dto.NameAr || f.EnglishName == dto.NameEn))
                .Any();

            return !exists;
        }
    }
}