
namespace GradeX.Application.Features.SystemSettings.Commands.Update
{
    public class UpdateSystemSettingCommand : IRequest<Ardalis.Result.Result<SystemSettingDto>>
    {

        public CreateSystemSettingDto Dto { get; set; }

    }
}