using GradeX.Application.Helpers.Dto;

namespace GradeX.Application.Features.Parent.Command.ChangePasswoed
{
    public class ChangePasswordCommand : IRequest<Ardalis.Result.Result<string>>
    { 
        public ChangePasswordDTO  DTO { get; set; }
    }
}
