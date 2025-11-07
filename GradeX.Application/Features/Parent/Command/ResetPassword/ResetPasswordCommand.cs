using GradeX.Application.Common.Response;
using GradeX.Application.Features.Parent.Dto;
using GradeX.Application.Helpers.Dto;

namespace GradeX.Application.Features.Parent.Command.ResetPassword
{
    public class ResetPasswordCommand : IRequest<ResponseResult<GetParentByIdDto>>
    {
        public ResetPasswordRequestDTO dTO { get; set; }
    }
}
