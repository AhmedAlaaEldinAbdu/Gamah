namespace GradeX.Application.Features.Teachers.JobAdvertisement.ApplyForJobAdvertisment.Command.ConfirmApproval
{
    public class ConfirmApprovalCommand : IRequest<TeacherResponseResult<bool>>
    {
        public Guid SchoolBranchId { get; set; }
        public Guid ApplicationJobId { get; set; }
    }
}
