using GradeX.Application.Features.Parent.Dto;
using GradeX.Application.Features.Parent.Query.GetById;
using GradeX.Application.Helpers;

namespace GradeX.Application.Features.Parent.Command.ResendOtp
{
    public class ResendOtpHandler(IMediator _mediator, IOTPService _oTPService, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<ResendOtpCommand, ResponseResult<GetParentByIdDto>>
    {
        public async Task<ResponseResult<GetParentByIdDto>> Handle(ResendOtpCommand request, CancellationToken cancellationToken)
        {
            var user = await _oTPService.ResendOtpAsync(request.PhoneNumber, request.CountryCode);
            if (!user.IsSuccess)
            {
                var errors = string.Join(", ", user.Errors);
                return ResponseResult<GetParentByIdDto>.Error(errors);
            }
            var response = await _mediator.Send(new GetParentByIdQuery { Id = user.Value.Id });


            return ResponseResult<GetParentByIdDto>.Success(response.Data, _localizer["OTP_SENT"]);
        }
    }

}