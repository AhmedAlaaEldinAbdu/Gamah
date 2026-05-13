
namespace GradeX.Application.Features.School.AcademicCalendar.Dto.GetDto
{
    public class AcademicCalendarDto
    {
        public Guid Id { get; set; }
        public Guid SchoolBrancheId { get; set; }
        public string? SchoolBrancheNameAr { get; set; }
        public string? SchoolBrancheNameEn { get; set; }
        public Guid? GradeId { get; set; }
        public string? GradeNameAr { get; set; }
        public string? GradeNameEn { get; set; } // الصف الدراسي 
        public DateTime StudyStartDate { get; set; }
        public DateTime StudyEndDate { get; set; }

        public int? WeeksCount { get; set; }
        public int? LessonDuration { get; set; }

        public List<AcademicDayScheduleDto> DaySchedules { get; set; } = new List<AcademicDayScheduleDto>();  // الايام الدراسيه

        public List<AcademicTimePeriodDto> Breaks { get; set; } = new List<AcademicTimePeriodDto>();  // الراحه
        public List<AcademicTimePeriodDto> Assemblies { get; set; } = new List<AcademicTimePeriodDto>();  // الطابور
        public List<AcademicTimePeriodDto> Breakfasts { get; set; } = new List<AcademicTimePeriodDto>(); // الفطار
    }
}
