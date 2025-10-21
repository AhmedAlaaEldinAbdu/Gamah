using GradeX.Application.Helpers.Dto;

namespace GradeX.Application.Features.Parent.Command.ResetPassword
{
    public class ResetPasswordCommand : IRequest<Ardalis.Result.Result<string>>
    {
        public ResetPasswordRequestDTO dTO { get; set; }
    }
}
