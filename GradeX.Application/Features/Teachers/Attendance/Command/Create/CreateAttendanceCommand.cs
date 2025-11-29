

using GradeX.Application.Features.Teachers.Attendance.Dto;

namespace GradeX.Application.Features.Teachers.Attendance.Command.Create
{
    public class CreateAttendanceCommand : IRequest<ResponseResult<AttendanceDto>>
    {
        public CreateAttendanceDto dto {  get; set; }

        public CreateAttendanceCommand(CreateAttendanceDto dto)
        {
            this.dto = dto;
        }
    }
}
