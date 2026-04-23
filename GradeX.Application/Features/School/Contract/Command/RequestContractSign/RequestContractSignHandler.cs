namespace GradeX.Application.Features.School.Contract.Command.RequestContractSign
{
    public class RequestContractSignHandler(
    IUnitOfWork _unitOfWork,
    IStringLocalizer<SharedResource> _localizer,
    IOTPService _otpService)
    : IRequestHandler<RequestContractSignCommand, ResponseResult<string>>
    {
        public async Task<ResponseResult<string>> Handle(RequestContractSignCommand request, CancellationToken cancellationToken)
        {
            var application = await _unitOfWork
                .Repository<Domain.Entities.Students.StudentApplication>()
                .GetAllAsNoTracking(s =>
                    s.StudentId == request.StudentId &&
                    s.Status == StudentApplicationStatus.Accept)
                .Include(x => x.Student)
                    .ThenInclude(s => s.Parent)
                        .ThenInclude(p => p.User)
                .FirstOrDefaultAsync(cancellationToken);

            if (application == null)
                return ResponseResult<string>.Error(_localizer["NOT_FOUND"]);

            var parent = application.Student.Parent.User;

            await _otpService.OtpForPhoneAsync(
                parent.PhoneNumber,
                parent.CountryCode);

            return ResponseResult<string>.Success(
                parent.PhoneNumber,
                _localizer["OTP_SENT"]);
        }
    }
}
