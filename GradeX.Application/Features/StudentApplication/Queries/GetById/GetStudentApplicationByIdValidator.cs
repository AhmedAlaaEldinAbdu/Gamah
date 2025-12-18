

namespace GradeX.Application.Features.StudentApplications.Queries.GetById
{
    public class GetStudentApplicationByIdValidator : AbstractValidator<GetStudentApplicationByIdQuery>
    {
        public GetStudentApplicationByIdValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("StudentApplication.IdRequired");
        }
    }
}
