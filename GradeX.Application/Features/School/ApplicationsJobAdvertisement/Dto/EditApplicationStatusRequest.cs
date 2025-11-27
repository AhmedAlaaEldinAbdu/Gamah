

namespace GradeX.Application.Features.School.ApplicationsJobAdvertisement.Dto
{
    public class EditApplicationStatusRequest
    {
        public Guid ApplicationsJobAdvertisementId { get; set; }
        public ApplicationStatus ApplicationStatus { get; set; }
    }
}
