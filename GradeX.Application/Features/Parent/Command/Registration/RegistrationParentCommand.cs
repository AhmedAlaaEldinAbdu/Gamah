using GradeX.Application.Features.Parent.Dto;

namespace GradeX.Application.Features.Parent.Command.Registration
{
    public class RegistrationParentCommand : IRequest<ResponseResult<GetParentByIdDto>>
    {
        public UserRegisterDto UserRegisterDto { get; set; }
    }
}
