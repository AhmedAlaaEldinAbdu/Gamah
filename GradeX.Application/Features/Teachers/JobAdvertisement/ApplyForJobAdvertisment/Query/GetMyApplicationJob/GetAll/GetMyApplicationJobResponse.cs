namespace GradeX.Application.Features.Teachers.JobAdvertisement.ApplyForJobAdvertisment.Query.GetMyApplicationJob.GetAll
{
    public class GetMyApplicationJobResponse :  PaginationResultDto
    {
        public List<GetMyApplicationJobDto> ApplicationJob { get; set; } = new List<GetMyApplicationJobDto>();

    }
}
