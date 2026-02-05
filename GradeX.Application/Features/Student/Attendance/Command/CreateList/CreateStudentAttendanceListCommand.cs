

using GradeX.Application.Features.Student.Attendance.Dto;

namespace GradeX.Application.Features.Student.Attendance.Command.CreateList
{
    // اضافه حضور لمحموعه من الموظفين
    public class CreateStudentAttendanceListCommand : IRequest<ResponseResult<CreateStudentAttendanceListResponse>>
    {
       public List<CreateStudentAttendanceListRequest> Request { get; set; }

        public CreateStudentAttendanceListCommand(List<CreateStudentAttendanceListRequest> request)
        {
            Request = request;
        }
    }
}
