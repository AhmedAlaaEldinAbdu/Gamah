
using GradeX.Application.Features.StudentDelegation.Dto;

namespace GradeX.Application.Features.StudentDelegation.Command.Update
{
    public class UpdateStudentDelegationCommand : IRequest<ResponseResult<StudentDelegationDto>>
    {
        public UpdateStudentDelegationCommand(Guid id, CreateStudentDelegationDto dto)
        {
            Id = id;
            Dto = dto;
        }

        public Guid Id { get; set; }
        public CreateStudentDelegationDto Dto { get; set; }
    }
}
