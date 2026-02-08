

namespace GradeX.Application.Features.School.Lessons.Queries.GetByTeacherId
{
    public class GetLessonsByTeacherIdQuery : IRequest<TeacherResponseResult<GetLessonsByTeacherIdResponse>>
    {
        public Guid TeacherId { get; set; }
        public GetLessonsByTeacherIdRequest Request { get; set; }

        public GetLessonsByTeacherIdQuery( Guid teacherId , GetLessonsByTeacherIdRequest request)
        {
            Request = request;
            TeacherId = teacherId;
        }
    }
}
