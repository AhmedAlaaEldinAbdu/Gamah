

namespace GradeX.Application.Features.School.ApplicationsJobAdvertisement.Dto
{
    public class GetAllApplicationsJobRequest
    {
        public Guid JobAdvertisementId { get; set; }
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public ApplicationStatus? ApplicationStatus { get; set; }
    }
}
