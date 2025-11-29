namespace GradeX.Application.Features.School.JobAdvertisment.Command.Delete
{
    public class DeleteJobAdvertismentCommand : IRequest<ResponseResult<Guid>>
    {
        public Guid Id { get; set; }
    }
}
