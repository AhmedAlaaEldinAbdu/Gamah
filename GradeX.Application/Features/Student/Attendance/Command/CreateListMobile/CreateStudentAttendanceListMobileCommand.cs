

using GradeX.Application.Features.Student.Attendance.Dto;

namespace GradeX.Application.Features.Student.Attendance.Command.CreateListMobile
{
    public class CreateStudentAttendanceListMobileCommand : IRequest<TeacherResponseResult<CreateStudentAttendanceListResponse>>
    {
        public CreateStudentAttendanceListMobileRequest Request { get; set; }

        public CreateStudentAttendanceListMobileCommand(CreateStudentAttendanceListMobileRequest request)
        {
            Request = request;
        }
    }
}
