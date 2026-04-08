namespace GradeX.Application.Features.School.RegistrationAnouncement.Dto
{
    public class CreateRegistrationAnouncementDto
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public Guid SchoolBranchId { get; set; }

        public List<Guid> GradeIds { get; set; } = new();
    }
}
