

using GradeX.Application.Features.Teachers.Attendance.Dto;

namespace GradeX.Application.Features.Teachers.Attendance.Command.CreateList
{
    // اضافه حضور لمحموعه من الموظفين
    public class CreateAttendsListCommand : IRequest<ResponseResult<CreateAttendsListResponse>>
    {
       public List<CreateAttendsListRequest> Request { get; set; }

        public CreateAttendsListCommand(List<CreateAttendsListRequest> request)
        {
            Request = request;
        }
    }
}
