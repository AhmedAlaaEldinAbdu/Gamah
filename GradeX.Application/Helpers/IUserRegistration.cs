using Ardalis.Result;
using GradeX.Domain.Entities.UserManagement;

namespace GradeX.Application.Helpers
{
    public interface IUserRegistration
    {
        Task<Result<ApplicationUser>> ConfirmUserAsync(VerifyOtpDTO dto);
        Task<Result<ApplicationUser>> RegisterUserAsync(UserRegisterDto dto);

    }
}
