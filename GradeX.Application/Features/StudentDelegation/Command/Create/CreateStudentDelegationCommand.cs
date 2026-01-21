

using GradeX.Application.Features.StudentDelegation.Dto;

namespace GradeX.Application.Features.StudentDelegation.Command.Create
{
    public class CreateStudentDelegationCommand : IRequest<ResponseResult<StudentDelegationDto>>
    {
        public CreateStudentDelegationDto Dto { get; set; }

        public CreateStudentDelegationCommand(CreateStudentDelegationDto dto)
        {
            Dto = dto;
        }
    }
}
