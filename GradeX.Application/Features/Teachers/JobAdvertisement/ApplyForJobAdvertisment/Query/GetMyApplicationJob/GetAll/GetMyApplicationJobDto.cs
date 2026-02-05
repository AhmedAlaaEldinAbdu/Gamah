namespace GradeX.Application.Features.Teachers.JobAdvertisement.ApplyForJobAdvertisment.Query.GetMyApplicationJob.GetAll
{
    public class GetMyApplicationJobDto
    {
        public Guid Id { get; set; }
        public Guid SchoolBranchId { get; set; }
        public string SchoolName { get; set; }
        public Guid? MaterialId { get; set; }
        public string MaterialName { get; set; }
        public ApplicationStatus Status { get; set; }
        public WorkShedule WorkShedule { get; set; } 

        public List<ApplicationJobStageDto> Stages { get; set; } = new List<ApplicationJobStageDto>();
        public DateTime Date {  get; set; }

    }
    public class ApplicationJobStageDto
    {
        public Guid Id { get; set; }
        public string NameAr {  get; set; }
        public string NameEn { get; set; }

    }
}
