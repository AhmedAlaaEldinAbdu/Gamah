namespace GradeX.Application.Features.Teachers.JobAdvertisement.ApplyForJobAdvertisment.Command.Delete
{
    public class DeleteApplyForJobAdvertismentCommand : IRequest<TeacherResponseResult<bool>>
    {
        public DeleteApplyForJobAdvertismentCommand(Guid id)
        {
            Id = id;
        }

        public Guid Id { get; set; }
    }
}
