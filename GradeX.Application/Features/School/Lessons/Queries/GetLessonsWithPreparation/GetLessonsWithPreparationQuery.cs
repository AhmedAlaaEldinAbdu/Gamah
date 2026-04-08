

namespace GradeX.Application.Features.School.Lessons.Queries.GetLessonsWithPreparation
{
    public class GetLessonsWithPreparationQuery : IRequest<TeacherResponseResult<GetLessonsWithPreparationResponse>>
    {
        public Guid TeacherId { get; set; }
        public GetLessonsWithPreparationRequest Request { get; set; }

        public GetLessonsWithPreparationQuery(GetLessonsWithPreparationRequest request, Guid teacherId)
        {
            Request = request;
            TeacherId = teacherId;
        }
    }
}
