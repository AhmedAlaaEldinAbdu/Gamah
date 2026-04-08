namespace GradeX.Application.Features.School.RegistrationAnouncement.Command.Delete
{
    public class DeleteRegistrationAnouncementCommand : IRequest<ResponseResult<Guid>>
    {
        public Guid Id { get; set; }
    }
}
