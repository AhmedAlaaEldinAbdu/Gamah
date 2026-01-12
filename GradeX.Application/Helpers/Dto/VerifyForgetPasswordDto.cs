namespace GradeX.Application.Helpers.Dto
{
    public class VerifyForgetPasswordDto
    {
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? CountryCode { get; set; }
        public string Otp { get; set; }
    }
}
