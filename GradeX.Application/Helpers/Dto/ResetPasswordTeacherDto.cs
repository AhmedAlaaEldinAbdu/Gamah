namespace GradeX.Application.Helpers.Dto
{
    public class ResetPasswordTeacherDto
    {
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
        public string ResetToken { get; set; }
        public string UserId { get; set; }

        }
}
