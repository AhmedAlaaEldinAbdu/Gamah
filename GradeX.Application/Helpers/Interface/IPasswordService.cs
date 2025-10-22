using Ardalis.Result;
using GradeX.Application.Helpers.Dto;

namespace GradeX.Application.Helpers.Interface
{
    public interface IPasswordService
    {
        Task<Result> ResetPasswordAsync(ResetPasswordRequestDTO dto);
        Task<Result> ChangePasswordAsync(ChangePasswordDTO dto , string userId);
        Task<Result> ResetEmailPasswordAsync(ResetEmailPasswordRequestDTO dto);





    }
}
