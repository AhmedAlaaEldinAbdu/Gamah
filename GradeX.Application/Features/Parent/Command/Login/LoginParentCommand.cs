using GradeX.Application.Common.Response;
using GradeX.Application.Features.Parent.Dto;
using GradeX.Application.Helpers.Dto;
using Microsoft.AspNetCore.Identity.Data;

namespace GradeX.Application.Features.Parent.Command.Login
{
    public class LoginParentCommand  : IRequest<ResponseResult<GetParentByIdDto>>
    {
        public LoginRequestDTO DTO { get; set; }
    }
}
