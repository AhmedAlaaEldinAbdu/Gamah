

namespace GradeX.Application.Features.Interviews.Queries.GetById
{
    public class GetInterviewByIdValidator : AbstractValidator<GetInterviewByIdQuery>
    {
        public GetInterviewByIdValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("Interview.IdRequired");
        }
    }
}
