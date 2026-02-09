

using GradeX.Application.Features.Teachers.Attendance.Dto;

namespace GradeX.Application.Features.Teachers.Attendance.Command.TeachCheckIn
{
    public class PostTeacherCheck_InCommand : IRequest<TeacherResponseResult<AttendanceDto>>
    {
        public PostTeacherCheck_InRequest Request { get; set; }

        public PostTeacherCheck_InCommand(PostTeacherCheck_InRequest request)
        {
            Request = request;
        }
    }
}
