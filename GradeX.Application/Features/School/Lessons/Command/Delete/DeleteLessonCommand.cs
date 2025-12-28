namespace GradeX.Application.Features.School.Lessons.Command.Delete
{
    public class DeleteLessonCommand : IRequest<ResponseResult<Guid>>
    {
        public Guid Id { get; set; }
    }
}
