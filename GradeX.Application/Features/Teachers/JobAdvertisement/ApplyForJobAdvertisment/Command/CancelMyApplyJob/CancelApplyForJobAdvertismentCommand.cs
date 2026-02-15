namespace GradeX.Application.Features.Teachers.JobAdvertisement.ApplyForJobAdvertisment.Command.CancelMyApplyJob
{
    public class CancelApplyForJobAdvertismentCommand : IRequest<TeacherResponseResult<bool>>
    {
        public CancelApplyForJobAdvertismentCommand(Guid id)
        {
            Id = id;
        }

        public Guid Id { get; set; }
    }
}
