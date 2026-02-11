
using GradeX.Application.Features.School.Lessons.Dto;

namespace GradeX.Application.Features.School.Lessons.Queries.GetLessonsWithPreparation
{
    public class GetLessonsWithPreparationResponse
    {
        public TimeSpan? DayStartTime { get; set; }
        public TimeSpan? DayEndTime { get; set; }
        public List<GetLessonsWithPreparationDto> Lessons { get; set; } = new List<GetLessonsWithPreparationDto>();

    }
}
