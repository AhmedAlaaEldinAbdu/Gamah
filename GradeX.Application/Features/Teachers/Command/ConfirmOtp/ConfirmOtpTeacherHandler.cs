using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Features.Teachers.Dto;
using GradeX.Application.Features.Teachers.Query.GetById;

namespace GradeX.Application.Features.Teachers.Command.ConfirmOtp
{
    public class ConfirmOtpTeacherHandler(
        IUnitOfWork _unitOfWork,
        ITokenService tokenService,
        IMediator mediator,
        IOTPService otpService, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<ConfirmOtpTeacherCommand, TeacherResponseResult<TokenDto>>
    {
        public async Task<TeacherResponseResult<TokenDto>> Handle(ConfirmOtpTeacherCommand request, CancellationToken cancellationToken)
        {
            var result = await otpService.OtpConsumptionAsync(
                request.PhoneNumber,
                request.CountryCode,
                request.Otp);

            if (!result.IsSuccess)
            {
                var error = result.Errors.First();

                var errorDetails = new List<details>
                {
                    new()
                    {
                        parameter = "otp",
                        message = _localizer[error]
                    }
                };

                throw new UnauthenticatedException(
                    "OTP_FAILED",
                    _localizer,
                    errorDetails
                );
            }

            var user = result.Value;

            var teacherId = await _unitOfWork.Repository<Teacher>()
                .GetAllAsNoTracking(x => x.UserId == user.Id)
                .Select(x => x.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (teacherId == Guid.Empty)
                throw new NotFoundException(_localizer["TEACHER_NOT_FOUND"]);

            var token = await tokenService.GenerateJwtTokenAsync(user);

            var teacher = await mediator.Send(
                new GetTeacherByIdMobileQuery(teacherId), cancellationToken);

            var tokenDto = new TokenDto
            {
                Token = teacher.Data.PhoneNumberConfirmed ? token : string.Empty
            };

            return TeacherResponseResult<TokenDto>.Success(tokenDto, _localizer["OTP_CONFIRMED"]);
        }
    }
}