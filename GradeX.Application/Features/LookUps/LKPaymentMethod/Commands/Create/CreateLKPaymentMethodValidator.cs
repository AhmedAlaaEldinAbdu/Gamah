

using FluentValidation;
using GradeX.Application.Features.LKLevels.Commands.Create;

namespace GradeX.Application.Features.LKPaymentMethods.Commands.Create
{
    public class CreateLKPaymentMethodValidator : AbstractValidator<CreateLKPaymentMethodCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateLKPaymentMethodValidator(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> _localizer)
        {
            _unitOfWork = unitOfWork;
            RuleFor(x => x.Dto.ArabicName)
    .NotEmpty().WithMessage(_localizer[_localizer["NAME_IS_REQUIRED"]])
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
        private bool IsUniqueNameCombination(CreateLKPaymentMethodCommand command)
        {
            var repository = _unitOfWork.LKRepository<Domain.Entities.LookUps.LKLevel>();

            var entities = repository.GetAllNoTracking()
                .Where(x => !x.IsDeleted)
                .AsEnumerable(); 

            var duplicate = entities.FirstOrDefault(x =>
                command.Dto.ArabicName == x.ArabicName || command.Dto.EnglishName == x.EnglishName);

            return duplicate == null;
        }


    }


}

