using GradeX.Application.Features.Teachers.Dto;

namespace GradeX.Application.Features.Teachers.Command.ConfirmOtp
{
    public class ConfirmOtpTeacherCommand : IRequest<TeacherResponseResult<GetTeacherByIdDto>>
    {
        public string CountryCode { get; set; }
        public string PhoneNumber { get; set; }
        public string Otp { get; set; }
    }
}
