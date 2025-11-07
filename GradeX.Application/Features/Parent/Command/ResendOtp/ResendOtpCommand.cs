

using GradeX.Application.Common.Response;
using GradeX.Application.Features.Parent.Dto;

namespace GradeX.Application.Features.Parent.Command.ResendOtp
{
    public class ResendOtpCommand : IRequest<ResponseResult<GetParentByIdDto>>
    {
        public string CountryCode { get; set; }
        public string PhoneNumber { get; set; }
    }
}
