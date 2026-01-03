

namespace GradeX.Application.Features.Messages.Queries.GetById
{
    public class GetMessageByIdValidator : AbstractValidator<GetMessageByIdQuery>
    {
        public GetMessageByIdValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("Message.IdRequired");
        }
    }
}
