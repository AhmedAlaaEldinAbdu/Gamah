

using MathNet.Numerics.RootFinding;

namespace GradeX.Application.Features.School.AcademicCalendar.Dto.GetDto
{
    public class GetAllAcademicCalendarsDto
    {
        public Guid Id { get; set; }
        public Guid SchoolBrancheId { get; set; }
        public Guid? LKSchoolStageId { get; set; }
        public string? LKSchoolStageNameAr { get; set; }
        public string? LKSchoolStageNameEn { get; set; } // المرحله الدراسيه
        public DateTime StudyStartDate { get; set; }
        public DateTime StudyEndDate { get; set; }

        public string? TopicAr { get; set; }
        public string? TopicEn { get; set; }

        public string ContentAr { get; set; }
        public string ContentEn { get; set; }
        public int? WeeksCount { get; set; }
        public int? LessonDuration { get; set; }
    }
}
