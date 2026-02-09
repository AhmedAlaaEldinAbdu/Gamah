

namespace GradeX.Application.Features.School.AcademicCalendar.Query.GetByTeacherId
{
    public class GetAcademicCalendarByTeacherIdQuery : IRequest<TeacherResponseResult<GetAcademicCalendarByTeacherIdResponse>>
    {
        public Guid TeacherId { get; set; }

        public GetAcademicCalendarByTeacherIdQuery(Guid teacherId)
        {
            TeacherId = teacherId;
        }
    }
}
