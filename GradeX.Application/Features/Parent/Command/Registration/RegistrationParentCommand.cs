using GradeX.Application.Common.Response;
using GradeX.Application.Features.Parent.Dto;
using GradeX.Application.Helpers;

namespace GradeX.Application.Features.Parent.Command.Registration
{
    public class RegistrationParentCommand  : IRequest<ResponseResult<GetParentByIdDto>>
    {
         public UserRegisterDto UserRegisterDto { get; set; }
    }
}
