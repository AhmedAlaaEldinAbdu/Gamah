

namespace GradeX.Application.Features.School.AcademicCalendar.Query.GetByTeacherId
{
    public class GetAcademicCalendarByTeacherIdQuery : IRequest<TeacherResponseResult<GetAcademicCalendarByTeacherIdResponse>>
    {
        public Guid TeacherId { get; set; }
        public GetAcademicCalendarByTeacherIdRequest Request { get; set; }
        public GetAcademicCalendarByTeacherIdQuery(Guid teacherId, GetAcademicCalendarByTeacherIdRequest request)
        {
            TeacherId = teacherId;
            Request = request;
        }
    }
}
