

using GradeX.Application.Features.Student.Attendance.Dto;

namespace GradeX.Application.Features.Student.Attendance.Command.Create
{
    public class CreateStudentAttendanceCommand : IRequest<ResponseResult<StudentAttendanceDto>>
    {
        public CreateStudentAttendanceDto dto {  get; set; }

        public CreateStudentAttendanceCommand(CreateStudentAttendanceDto dto)
        {
            this.dto = dto;
        }
    }
}
