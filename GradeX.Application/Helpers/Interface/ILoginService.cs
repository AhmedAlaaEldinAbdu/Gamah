using Ardalis.Result;
using GradeX.Application.Helpers.Dto;

namespace GradeX.Application.Helpers.Interface
{
    public interface ILoginService
    {
        Task<Result<string>> LoginAsync(LoginRequestDTO dto);

    }
}
