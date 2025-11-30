

namespace GradeX.Application.Features.School.ApplicationsJobAdvertisement.Dto
{
    public class GetAllApplicationsJobRequest
    {
        public Guid JobAdvertisementId { get; set; }
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public ApplicationStatus? ApplicationStatus { get; set; }
        public string? Search {  get; set; }
        public WorkShedule? WorkShedule { get; set; }
        public Guid? NationalityId { get; set; }
        public Guid? LKQualificationId { get; set; }
        public int? ExperienceYears { get; set; }
    }
}
