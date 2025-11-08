using Ardalis.Result;
using GradeX.Application.Common.Response;
using GradeX.Application.Features.Parent.Dto;
using GradeX.Application.Features.Parent.Query.GetById;
using GradeX.Application.Helpers.Interface;

namespace GradeX.Application.Features.Parent.Command.ResetPassword
{
    public class ResetPasswordHandler(IMediator _mediator ,IUnitOfWork _unitOfWork, IPasswordService _passwordService) : IRequestHandler<ResetPasswordCommand, ResponseResult<GetParentByIdDto>>
    {


        public async Task<ResponseResult<GetParentByIdDto>> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
        {


            var user = await _passwordService.ResetPasswordAsync(request.dTO);
            if (!user.IsSuccess)
            {
                var errors = string.Join(", ", user.Errors);
                return ResponseResult<GetParentByIdDto>.Error(errors);
            }

            var response = await _mediator.Send(new GetParentByIdQuery { Id = user.Value.Id });

            return ResponseResult<GetParentByIdDto>.Success(response.Data, "RESET_PASSWORD_SUCCESSFULY");
        }
    }

}