

namespace GradeX.Application.Features.School.AcademicCalendar.Query.GetByStudentId
{
    public class GetAcademicCalendarByStudentIdResponse
    {
        public DateTime StudyStartDate { get; set; }
        public DateTime StudyEndDate { get; set; }
        public int? WeeksCount { get; set; }

        public List<Days>? Days { get; set; }
    }
}
