using GradeX.Application.Features.School.Lessons.Dto;

namespace GradeX.Application.Features.School.Lessons.Queries.GetAll
{
    public class GetAlLessonQuery : IRequest<ResponseResult<GetAllLessonsDto>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public Guid? ClassroomId { get; set; }
        public Guid? GradeId { get; set; }
        }
}
