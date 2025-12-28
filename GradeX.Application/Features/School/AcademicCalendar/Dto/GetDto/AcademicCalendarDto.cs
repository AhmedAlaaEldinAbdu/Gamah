
namespace GradeX.Application.Features.School.AcademicCalendar.Dto.GetDto
{
    public class AcademicCalendarDto
    {
        public Guid Id { get; set; }
        public Guid SchoolBrancheId { get; set; }
        public string SchoolBrancheNameAr { get; set; }
        public string? SchoolBrancheNameEn { get; set; }
        public Guid? LKSchoolStageId { get; set; }
        public string? LKSchoolStageNameAr { get; set; }
        public string? LKSchoolStageNameEn { get; set; } // المرحله الدراسيه
        public DateTime StudyStartDate { get; set; }
        public DateTime StudyEndDate { get; set; }

        public int? WeeksCount { get; set; }
        public int? LessonDuration { get; set; }

        public List<AcademicDayScheduleDto> DaySchedules { get; set; }   // الايام الدراسيه

        public List<AcademicTimePeriodDto> Breaks { get; set; }  // الراحه
        public List<AcademicTimePeriodDto> Assemblies { get; set; }  // الطابور
        public List<AcademicTimePeriodDto> Breakfasts { get; set; } // الفطار
    }
}
