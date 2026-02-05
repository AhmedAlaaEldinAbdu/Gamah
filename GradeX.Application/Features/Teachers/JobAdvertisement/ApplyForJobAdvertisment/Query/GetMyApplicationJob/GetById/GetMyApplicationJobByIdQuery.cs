namespace GradeX.Application.Features.Teachers.JobAdvertisement.ApplyForJobAdvertisment.Query.GetMyApplicationJob.GetById
{
    public class GetMyApplicationJobByIdQuery
    : IRequest<TeacherResponseResult<GetMyApplicationJobByIdDto>>
    {
        public Guid ApplicationJobId { get; set; }

        public GetMyApplicationJobByIdQuery(Guid applicationJobId)
        {
            ApplicationJobId = applicationJobId;
        }
    }
}
