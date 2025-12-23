

using GradeX.Domain.Entities.School;

namespace GradeX.Application.Features.School.AcademicCalendar.Dto.CreateDto
{
    public class CreateAcademicTimePeriodDto
    {
        public bool IsFixedForAllYear { get; set; }

        public TimeSpan? StartTime { get; set; }
        public TimeSpan? EndTime { get; set; }

        public List<AcademicBreakDay>? Days { get; set; }
    }
}
