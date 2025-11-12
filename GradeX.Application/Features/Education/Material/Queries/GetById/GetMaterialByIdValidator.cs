

namespace GradeX.Application.Features.Materials.Queries.GetById
{
    public class GetMaterialByIdValidator : AbstractValidator<GetMaterialByIdQuery>
    {
        public GetMaterialByIdValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("Material.IdRequired");
        }
    }
}
