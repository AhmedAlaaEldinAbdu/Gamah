namespace GradeX.Application.Features.UserManagement.Users.Commands.Dto
{
    public class LoginLandingDto
    {
        public string Token { get; set; }
        public Guid? AttachmentId { get; set; }
        public string? Url { get; set; }

    }
}
