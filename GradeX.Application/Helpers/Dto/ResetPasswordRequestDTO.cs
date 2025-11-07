namespace GradeX.Application.Helpers.Dto
{
    public class ResetPasswordRequestDTO
    {
        public string CountryCode { get; set; }
        public string PhoneNumber { get; set; }
        public string Password { get; set; }
        public string ConfiremPassword { get; set; }
        public string Otp { get; set; }
    }
}
