using GradeX.Application.Features.School.AcademicCalendar.Dto.CreateDto;

namespace GradeX.Application.Features.School.AcademicCalendar.Dto
{
    public class CreateAcademicCalendarDto
    {
        public Guid SchoolBrancheId { get; set; }
        public List<Guid> LKSchoolStageIds { get; set; } // المرحله الدراسيه
        public DateTime StudyStartDate { get; set; }
        public DateTime StudyEndDate { get; set; }

        public int? WeeksCount { get; set; }
        public int? LessonDuration { get; set; }

        public  List<CreateAcademicDayScheduleDto> DaySchedules { get; set; }   // الايام الدراسيه

        public  List<CreateAcademicTimePeriodDto> Breaks { get; set; }  // الراحه
        public  List<CreateAcademicTimePeriodDto> Assemblies { get; set; }  // الطابور
        public  List<CreateAcademicTimePeriodDto> Breakfasts { get; set; } // الفطار
    }
}
