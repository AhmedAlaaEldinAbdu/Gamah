

namespace GradeX.Application.Features.StudentInterviews.Queries.GetById
{
    public class GetStudentInterviewByIdValidator : AbstractValidator<GetStudentInterviewByIdQuery>
    {
        public GetStudentInterviewByIdValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("StudentInterview.IdRequired");
        }
    }
}
