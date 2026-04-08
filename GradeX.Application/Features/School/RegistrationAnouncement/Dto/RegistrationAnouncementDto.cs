namespace GradeX.Application.Features.School.RegistrationAnouncement.Dto
{
    public class RegistrationAnouncementDto
    {
        public Guid Id { get; set; }
        public Guid SchoolBranchId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public RegistrationAnouncementStatus RegistrationAnouncementStatus { get; set; }

        public List<Guid> GradeIds { get; set; } = new();
    }
}
