

namespace GradeX.Application.Features.Leaves.Queries.GetById
{
    public class GetLeaveByIdValidator : AbstractValidator<GetLeaveByIdQuery>
    {
        public GetLeaveByIdValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("Leave.IdRequired");
        }
    }
}
