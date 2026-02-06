

namespace GradeX.Application.Features.School.AcademicCalendar.Query.GetByTeacherId
{
    public class GetAcademicCalendarByTeacherIdResponse
    {
        public DateTime StudyStartDate { get; set; }
        public DateTime StudyEndDate { get; set; }

        public List<Days>? Days { get; set; }
    }
}
