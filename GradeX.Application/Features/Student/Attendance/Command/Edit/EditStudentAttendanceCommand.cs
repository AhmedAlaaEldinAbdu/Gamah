

using GradeX.Application.Features.Student.Attendance.Dto;

namespace GradeX.Application.Features.Student.Attendance.Command.Edit
{
    public class EditStudentAttendanceCommand : IRequest<ResponseResult<StudentAttendanceDto>>
    {
        public EditStudentAttendanceCommand(Guid id, CreateStudentAttendanceDto dto)
        {
            Id = id;
            this.dto = dto;
        }

        public Guid Id { get; set; }
        public CreateStudentAttendanceDto dto { get; set; }
    }

}
