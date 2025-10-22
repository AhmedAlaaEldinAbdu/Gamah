

namespace GradeX.Application.Features.SystemSettings.Queries.GetById
{
    public class GetSystemSettingByIdValidator : AbstractValidator<GetSystemSettingByIdQuery>
    {
        public GetSystemSettingByIdValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("SystemSetting.IdRequired");
        }
    }
}
