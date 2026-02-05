namespace GradeX.Application.Features.Teachers.JobAdvertisement.ApplyForJobAdvertisment.Query.GetMyApplicationJob.GetById
{
    public class GetMyApplicationJobByIdCommand : IRequest<TeacherResponseResult<bool>>
    {
        public GetMyApplicationJobByIdCommand(GetMyApplicationJobByIdDto dto, string language)
        {
            this.dto = dto;
            Language = language;
        }

        public GetMyApplicationJobByIdDto dto { get; set; }
        public string? Language { get; set; }
    }
}
