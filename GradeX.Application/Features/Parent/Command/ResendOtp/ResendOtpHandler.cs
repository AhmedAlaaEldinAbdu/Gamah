using Ardalis.Result;
using GradeX.Application.Common.Response;
using GradeX.Application.Features.Parent.Dto;
using GradeX.Application.Features.Parent.Query.GetById;
using GradeX.Application.Helpers;

namespace GradeX.Application.Features.Parent.Command.ResendOtp
{
    public class ResendOtpHandler(IMediator _mediator, IOTPService _oTPService) : IRequestHandler<ResendOtpCommand, ResponseResult<GetParentByIdDto>>
    {


        public async Task<ResponseResult<GetParentByIdDto>> Handle(ResendOtpCommand request, CancellationToken cancellationToken)
        {


            var user = await _oTPService.ResendOtpAsync(request.PhoneNumber,request.CountryCode);
            if (!user.IsSuccess)
            {
                var errors = string.Join(", ", user.Errors);
                return ResponseResult<GetParentByIdDto>.Error(errors);
            }
           var response = _mediator.Send(new GetParentByIdQuery { Id = user.Value.Id});


            return ResponseResult<GetParentByIdDto>.Success(response.Result, "OTP_SENT");
        }
    }

}