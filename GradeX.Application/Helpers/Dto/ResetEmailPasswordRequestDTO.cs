namespace GradeX.Application.Helpers.Dto
{
    public class ResetEmailPasswordRequestDTO
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public string ConfiremPassword { get; set; }
        public string Otp { get; set; }
    }
}
