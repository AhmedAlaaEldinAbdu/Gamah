

namespace GradeX.Application.Features.School.AcademicCalendar.Dto.GetDto
{
    public class CalendarStageDto 
    {
        public Guid Id { get; set; }
        public Guid LKSchoolStageId { get; set; }
        public string? LKSchoolStageNameAr { get; set; }
        public string? LKSchoolStageNameEn{ get; set; }
    }
}
