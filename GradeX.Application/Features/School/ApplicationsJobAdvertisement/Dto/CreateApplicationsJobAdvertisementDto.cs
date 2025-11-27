
using GradeX.Domain.Entities.School;
using Microsoft.AspNetCore.Http;


namespace GradeX.Application.Features.School.ApplicationsJobAdvertisement.Dto
{
    public class CreateApplicationsJobAdvertisementDto
    {
        public Guid JobAdvertisementId { get; set; }

        public Guid? TeacherId { get; set; }

        public WorkShedule WorkShedule { get; set; }

        public Guid LKSchoolStageId { get; set; }

        public bool UseProfileResume { get; set; }
        public IFormFile? ResumeFile { get; set; }

        public bool WorksInAnotherSchool { get; set; }

        public TransferDuration? TransferDuration { get; set; }
        public ApplicationStatus? ApplicationStatus { get; set; }

        public int ExperienceYears { get; set; }
    }
}
