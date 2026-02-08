

namespace GradeX.Application.Features.TeacherMessages.Queries.GetById
{
    public class GetTeacherMessageByIdValidator : AbstractValidator<GetTeacherMessageByIdQuery>
    {
        public GetTeacherMessageByIdValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("TeacherMessage.IdRequired");
        }
    }
}
