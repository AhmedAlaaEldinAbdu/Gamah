using GradeX.Application.Features.School.Lessons.Dto;

namespace GradeX.Application.Features.School.Lessons.Queries.GetById
{
    public class GetLessonByIdQuery : IRequest<ResponseResult<LessonDto>>
    {
        public Guid Id { get; set; }
    }
}
