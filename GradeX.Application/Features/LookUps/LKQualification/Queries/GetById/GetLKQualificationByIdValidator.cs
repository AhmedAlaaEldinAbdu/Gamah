

namespace GradeX.Application.Features.LKQualifications.Queries.GetById
{
    public class GetLKQualificationByIdValidator : AbstractValidator<GetLKQualificationByIdQuery>
    {
        public GetLKQualificationByIdValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("LKQualification.IdRequired");
        }
    }
}
