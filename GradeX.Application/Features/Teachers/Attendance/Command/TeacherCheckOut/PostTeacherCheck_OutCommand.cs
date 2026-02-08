

using GradeX.Application.Features.Teachers.Attendance.Dto;

namespace GradeX.Application.Features.Teachers.Attendance.Command.TeacherCheckOut
{
    public class PostTeacherCheck_OutCommand : IRequest<TeacherResponseResult<AttendanceDto>>
    {
        public PostTeacherCheck_OutRequest Request { get; set; }

        public PostTeacherCheck_OutCommand(PostTeacherCheck_OutRequest request)
        {
            Request = request;
        }
    }
}
