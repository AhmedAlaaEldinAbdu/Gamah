namespace GradeX.Application.Helpers.Dto
{
    public class VerifyForgetPasswordResponseDto
    {
        public string ResetToken { get; set; } = ""; //هنستخدمه ف ال reset password
        public bool IsSuccess { get; set; }
    }
}
