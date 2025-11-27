

namespace GradeX.Application.Features.School.ApplicationsJobAdvertisement.Dto
{
    public class EditApplicationStatusResponse
    {
        public Guid ApplicationsJobAdvertisementId { get; set; }
        public ApplicationStatus? ApplicationStatus { get; set; }
    }
}
