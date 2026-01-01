using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Features.Teachers.Dto;
using GradeX.Application.Features.Teachers.Query.GetById;
using GradeX.Application.Helpers;

namespace GradeX.Application.Features.Teachers.Command.ResendOtp
{
    internal class ResendOtpTeacherHandler(IMediator _mediator, IOTPService _oTPService)
        : IRequestHandler<ResendOtpTeacherCommand, TeacherResponseResult<GetTeacherByIdDto>>
    {
        public async Task<TeacherResponseResult<GetTeacherByIdDto>> Handle(ResendOtpTeacherCommand request, CancellationToken cancellationToken)
        {
            var user = await _oTPService.ResendOtpAsync(request.PhoneNumber, request.CountryCode);
            if (!user.IsSuccess)
            {
                var errorDetails = user.Errors.Select(e => new details
                {
                    parameter = "ResendOtp",
                    message = e
                }).ToList();

                throw new UnauthenticatedException(
                    "RESEND_OTP_FAILED",
                    errorDetails
                );
            }
            var response = await _mediator.Send(new GetTeacherByIdMobileQuery { UserId = user.Value.Id });


            return TeacherResponseResult<GetTeacherByIdDto>.Success(response.Data, "OTP_SENT");
        }
    }
}
