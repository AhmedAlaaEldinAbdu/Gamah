using GradeX.Application.Features.School.AcademicCalendar.Dto.CreateDto;

namespace GradeX.Application.Features.School.AcademicCalendar.Dto
{
    public class CreateAcademicCalendarDto
    {
        public Guid SchoolBrancheId { get; set; }
        public Guid GradeId { get; set; } // الصف الدراسى
        public DateTime StudyStartDate { get; set; }
        public DateTime StudyEndDate { get; set; }

        public int? WeeksCount { get; set; }
        public int? LessonDuration { get; set; }

        public List<CreateAcademicDayScheduleDto> DaySchedules { get; set; } = new();  // الايام الدراسيه

        public  List<CreateAcademicTimePeriodDto> Breaks { get; set; } = new(); // الراحه
        public  List<CreateAcademicTimePeriodDto> Assemblies { get; set; } = new();  // الطابور
        public  List<CreateAcademicTimePeriodDto> Breakfasts { get; set; } = new();// الفطار
    }
}
