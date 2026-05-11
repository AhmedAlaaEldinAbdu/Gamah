using Microsoft.AspNetCore.Http;

namespace GradeX.Application.Features.Teachers.JobAdvertisement.ApplyForJobAdvertisment.Dto
{
    public class CreateApplyForJobAdvertismentDto
    {
        public Guid JobAdvertismentId { get; set; }
        public NoticePeriod NoticePeriod { get; set; }
        public DateTime? NoticePeriodDate { get; set; }
        public bool UseProfileResume { get; set; }
        public IFormFile? ResumeFile { get; set; }
        public IFormFile? ProfessionalLicenseFile { get; set; }
        public string? Note { get; set; }
    }
}
