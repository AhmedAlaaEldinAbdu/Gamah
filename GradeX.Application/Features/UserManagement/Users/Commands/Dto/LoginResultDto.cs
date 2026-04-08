namespace GradeX.Application.Features.UserManagement.Users.Commands.Dto
{
    public class LoginResultDto
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string Token { get; set; }
        public Guid? SchoolBrancheId { get; set; }

    }
}
