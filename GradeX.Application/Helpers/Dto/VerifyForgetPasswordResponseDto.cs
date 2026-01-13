namespace GradeX.Application.Helpers.Dto
{
    public class VerifyForgetPasswordResponseDto
    {
        public string ResetToken { get; set; } = ""; 
        public string UserId { get; set; } = "";
    }
}
