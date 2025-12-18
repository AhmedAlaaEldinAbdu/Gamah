
namespace GradeX.Application.Features.StudentApplications.Commands.Create
{
    public class CreateStudentApplicationCommand : IRequest<ResponseResult<StudentApplicationDto>>
    {

        public CreateStudentApplicationDto Dto { get; set; }


    }
}


