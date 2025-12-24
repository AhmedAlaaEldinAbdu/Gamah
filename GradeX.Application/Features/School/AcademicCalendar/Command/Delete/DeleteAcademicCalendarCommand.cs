

namespace GradeX.Application.Features.School.AcademicCalendar.Command.Delete
{
    public class DeleteAcademicCalendarCommand : IRequest<ResponseResult<Guid>>
    {
        public Guid Id { get; set; }

        public DeleteAcademicCalendarCommand(Guid id)
        {
            Id = id;
        }
    }
}
