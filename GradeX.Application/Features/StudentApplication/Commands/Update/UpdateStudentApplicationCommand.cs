
namespace GradeX.Application.Features.StudentApplications.Commands.Update
{
    public class UpdateStudentApplicationCommand : IRequest<ResponseResult<StudentApplicationDto>>
    {
        public Guid Id { get; set; }

        public StudentApplicationStatus Status { get; set; }

        public CreateStudentApplicationDto Dto { get; set; }

    }
}