using GradeX.Application.Helpers;

namespace GradeX.Application.Features.Parent.Command.Registration
{
    public class RegistrationParentCommand  : IRequest<Ardalis.Result.Result<string>>
    {
         public UserRegisterDto UserRegisterDto { get; set; }
    }
}
