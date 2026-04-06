using GradeX.Application.Features.School.RegistrationAnouncement.Dto;

namespace GradeX.Application.Features.School.RegistrationAnouncement.Command.Create
{
    public class CreateRegistrationAnouncementHandler(
        IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<CreateRegistrationAnouncementCommand, ResponseResult<RegistrationAnouncementDto>>
    {
        public Task<ResponseResult<RegistrationAnouncementDto>> Handle(CreateRegistrationAnouncementCommand request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
