

using GradeX.Application.Features.Teachers.Attendance.Dto;

namespace GradeX.Application.Features.Teachers.Attendance.Command.Edit
{
    public class EditAttendanceCommand : IRequest<ResponseResult<AttendanceDto>>
    {
        public EditAttendanceCommand(Guid id, CreateAttendanceDto dto)
        {
            Id = id;
            this.dto = dto;
        }

        public Guid Id { get; set; }
        public CreateAttendanceDto dto { get; set; }
    }

}
