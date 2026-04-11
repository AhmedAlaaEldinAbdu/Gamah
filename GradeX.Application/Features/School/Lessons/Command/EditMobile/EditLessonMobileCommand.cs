

using GradeX.Application.Features.School.Lessons.Queries.GetByIdMobile;

namespace GradeX.Application.Features.School.Lessons.Command.EditMobile
{
    public class EditLessonMobileCommand : IRequest<TeacherResponseResult<GetLessonByIdMobileResponse>>
    {
        public EditLessonMobileCommand(Guid id, EditLessonMobileRequest request)
        {
            Id = id;
            Request = request;
        }

        public Guid Id { get; set; }
        public EditLessonMobileRequest Request { get; set; }
    }
}
