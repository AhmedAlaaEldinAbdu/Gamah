

using GradeX.Application.Features.Student.Attendance.Dto;

namespace GradeX.Application.Features.Student.Attendance.Command.EditMobile
{
    public class EditStudentAttendanceMobileCommand : IRequest<TeacherResponseResult<StudentAttendanceDto>>
    {
        public EditStudentAttendanceMobileCommand(Guid id, CreateStudentAttendanceDto dto)
        {
            Id = id;
            this.dto = dto;
        }

        public Guid Id { get; set; }
        public CreateStudentAttendanceDto dto { get; set; }
    
    }
}
