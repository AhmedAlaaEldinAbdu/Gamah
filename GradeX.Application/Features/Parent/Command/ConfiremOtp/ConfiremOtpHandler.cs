using Ardalis.Result;
using GradeX.Application.Common.Response;
using GradeX.Application.Features.Parent.Command.ResendOtp;
using GradeX.Application.Features.Parent.Dto;
using GradeX.Application.Features.Parent.Query.GetById;
using GradeX.Application.Helpers;
using GradeX.Application.Helpers.Interface;
using Rega.Rega.GradeX.Application.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Application.Features.Parent.Command.ConfiremOtp
{
    public class ConfiremOtpHandler(ITokenService _tokenService, IMediator _mediator, IOTPService _oTPService)
        : IRequestHandler<ConfiremOtpCommand, ResponseResult<GetParentByIdDto>>
    {
        public async Task<ResponseResult<GetParentByIdDto>> Handle(ConfiremOtpCommand request, CancellationToken cancellationToken)
        {
            var user = await _oTPService.OtpConsumptionAsync(request.PhoneNumber,request.CountryCode, request.Otp);
            if (!user.IsSuccess)
            {
                var errors = string.Join(", ", user.Errors);
                return ResponseResult<GetParentByIdDto>.Error(errors);
            }
            var token = await _tokenService.GenerateJwtTokenAsync(user);

            var response =await _mediator.Send(new GetParentByIdQuery { Id = user.Value.Id });
            response.Data.Token = response.Data.PhoneNumberConfirmed ? token : "";

            return ResponseResult<GetParentByIdDto>.Success(response.Data, "OTP_CONFIREMD");
        }
    }

}