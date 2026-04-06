using GradeX.Application.Features.School.RegistrationAnouncement.Dto;

namespace GradeX.Application.Features.School.RegistrationAnouncement.Command.Create
{
    public class CreateRegistrationAnouncementCommand : IRequest<ResponseResult<RegistrationAnouncementDto>>
    {
        public CreateRegistrationAnouncementCommand(CreateRegistrationAnouncementDto dto)
        {
            Dto = dto;
        }

        public CreateRegistrationAnouncementDto Dto { get; set; }
    }
}
