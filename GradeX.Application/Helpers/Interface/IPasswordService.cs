using Ardalis.Result;
using GradeX.Application.Helpers.Dto;
using GradeX.Domain.Entities.UserManagement;

namespace GradeX.Application.Helpers.Interface
{
    public interface IPasswordService
    {
        Task<Result<ApplicationUser>> ResetPasswordAsync(ResetPasswordRequestDTO dto);
        Task<Result<ApplicationUser>> ResetPasswordTeacherAsync(ResetPasswordTeacherDto dto, string userId);
        Task<Result<ApplicationUser>> ChangePasswordAsync(ChangePasswordDTO dto, string userId);
        Task<Result<ApplicationUser>> ResetEmailPasswordAsync(ResetEmailPasswordRequestDTO dto);
        Task<Result<VerifyForgetPasswordResponseDto>> VerifyForgetPassword(VerifyForgetPasswordDto dto);
    }
}
