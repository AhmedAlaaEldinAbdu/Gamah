namespace GradeX.Application.Features.School.RegistrationAnouncement.Command.Update
{
    public class UpdateRegistrationAnouncementCommand : IRequest<ResponseResult<RegistrationAnouncementDto>>
    {
        public UpdateRegistrationAnouncementCommand(RegistrationAnouncementDto dto)
        {
            Dto = dto;
        }

        public RegistrationAnouncementDto Dto { get; set; }
    }
}
