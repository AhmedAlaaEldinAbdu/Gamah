

namespace GradeX.Application.Features.School.Lessons.Queries.GetByIdMobile
{
    public class GetLessonByIdMobileQuery : IRequest<TeacherResponseResult<GetLessonByIdMobileResponse>>
    {
        public  Guid Id { get; set; }

        public GetLessonByIdMobileQuery(Guid id)
        {
            Id = id;
        }
    }
}
