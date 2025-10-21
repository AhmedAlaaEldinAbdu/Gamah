

namespace GradeX.Application.Features.Parent.Command.ResendOtp
{
    public class ResendOtpCommand : IRequest<Ardalis.Result.Result<string>>
    {
        public string PhoneNumber { get; set; }
    }
}
