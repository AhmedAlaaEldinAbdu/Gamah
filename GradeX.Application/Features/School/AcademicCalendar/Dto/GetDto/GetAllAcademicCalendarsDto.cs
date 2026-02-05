

using MathNet.Numerics.RootFinding;

namespace GradeX.Application.Features.School.AcademicCalendar.Dto.GetDto
{
    public class GetAllAcademicCalendarsDto
    {
        public Guid Id { get; set; }
        public Guid SchoolBrancheId { get; set; }
        public Guid? GradeId { get; set; }
        public string? GradeNameAr { get; set; }
        public string? GradeNameEn { get; set; } // الصف الدراسي 
        public DateTime StudyStartDate { get; set; }
        public DateTime StudyEndDate { get; set; }
        public int? WeeksCount { get; set; }
        public int? LessonDuration { get; set; }
    }
}
