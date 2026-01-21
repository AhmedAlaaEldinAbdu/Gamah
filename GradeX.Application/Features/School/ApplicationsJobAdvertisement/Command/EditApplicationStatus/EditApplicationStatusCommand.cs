

using GradeX.Application.Features.School.ApplicationsJobAdvertisement.Dto;

namespace GradeX.Application.Features.School.ApplicationsJobAdvertisement.Command.EditApplicationStatus
{
    public class EditApplicationStatusCommand : IRequest<ResponseResult<EditApplicationStatusResponse>>
    {
        public EditApplicationStatusRequest dto { get; set; }

        public EditApplicationStatusCommand(EditApplicationStatusRequest dto)
        {
            this.dto = dto;
        }
    }
}
