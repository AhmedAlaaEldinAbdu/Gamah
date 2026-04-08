using GradeX.Application.Features.Parent.Dto;
using GradeX.Application.Features.Parent.Query.GetById;
using GradeX.Application.Helpers.Interface;

namespace GradeX.Application.Features.Parent.Command.ChangePasswoed
{
    public class ChangePasswordHandler(IMediator _mediator, IStringLocalizer<SharedResource> _localizer,
        IPasswordService _passwordService, ICurrentUser _currentUser)
        : IRequestHandler<ChangePasswordCommand, ResponseResult<GetParentByIdDto>>
    {
        public async Task<ResponseResult<GetParentByIdDto>> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
        {
            var user = await _passwordService.ChangePasswordAsync(request.DTO, _currentUser.Id.ToString());
            if (!user.IsSuccess)
            {
                var errors = string.Join(", ", user.Errors);
                return ResponseResult<GetParentByIdDto>.Error(errors);
            }
            var response = await _mediator.Send(new GetParentByIdQuery { Id = _currentUser.Id.ToString() });


            return ResponseResult<GetParentByIdDto>.Success(response.Data, _localizer["CHANGE_PASSWORD_SUCCESSFULY"]);
        }
    }

}