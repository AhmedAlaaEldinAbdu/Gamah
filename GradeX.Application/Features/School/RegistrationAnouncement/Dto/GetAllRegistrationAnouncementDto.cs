namespace GradeX.Application.Features.School.RegistrationAnouncement.Dto
{
    public class GetAllRegistrationAnouncementDto : PaginationResultDto
    {
        public List<RegistrationAnouncementDto> RegistrationAnouncementDto { get; set; } = new List<RegistrationAnouncementDto>();
    }
}
