
namespace GradeX.Application.Features.School.Lessons.Queries.GetByStudentId
{
    public class GetLessonsByStudentIdQuery : IRequest<ResponseResult<GetLessonsByStudentIdResponse>>
    {
        public Guid StudentId { get; set; }
        public GetLessonsByStudentIdRequest Request { get; set; }

        public GetLessonsByStudentIdQuery(GetLessonsByStudentIdRequest request, Guid studentId)
        {
            Request = request;
            StudentId = studentId;
        }
    }
}
