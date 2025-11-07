using GradeX.Application.Common.Response;
using GradeX.Application.Features.Parent.Dto;
using GradeX.Application.Helpers.Dto;

namespace GradeX.Application.Features.Parent.Command.ChangePasswoed
{
    public class ChangePasswordCommand : IRequest<ResponseResult<GetParentByIdDto>>
    { 
        public ChangePasswordDTO  DTO { get; set; }
    }
}
