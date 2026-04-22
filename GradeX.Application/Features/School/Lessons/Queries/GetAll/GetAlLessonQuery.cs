using GradeX.Application.Features.School.Lessons.Dto;

namespace GradeX.Application.Features.School.Lessons.Queries.GetAll
{
    public class GetAlLessonQuery : IRequest<ResponseResult<GetAllLessonsDto>>
    {
        public Guid? ClassroomId { get; set; }
        public Guid? GradeId { get; set; }

        public Guid SchoolBranchesId { get; set; }
    }
}
