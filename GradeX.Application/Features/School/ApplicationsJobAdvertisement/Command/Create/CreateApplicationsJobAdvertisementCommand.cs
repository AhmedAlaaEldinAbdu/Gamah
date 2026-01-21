

using GradeX.Application.Common.Response;
using GradeX.Application.Features.School.ApplicationsJobAdvertisement.Dto;

namespace GradeX.Application.Features.School.ApplicationsJobAdvertisement.Command.Create
{
    public class CreateApplicationsJobAdvertisementCommand : IRequest<ResponseResult<ApplicationsJobAdvertisementDto>>
    {
        public CreateApplicationsJobAdvertisementDto dto { get; set; }

        public CreateApplicationsJobAdvertisementCommand(CreateApplicationsJobAdvertisementDto dto)
        {
            this.dto = dto;
        }
    }
}
