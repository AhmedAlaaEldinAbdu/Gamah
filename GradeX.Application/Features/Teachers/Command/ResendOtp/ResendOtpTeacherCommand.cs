using GradeX.Application.Features.Teachers.Dto;

namespace GradeX.Application.Features.Teachers.Command.ResendOtp
{
    public class ResendOtpTeacherCommand : IRequest<TeacherResponseResult<bool>>
    {
        public string CountryCode { get; set; }
        public string PhoneNumber { get; set; }
    }
}
