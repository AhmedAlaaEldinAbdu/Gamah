using Ardalis.Result;
using GradeX.Application.Features.Teachers.Dto;
using GradeX.Application.Helpers.Dto;

namespace GradeX.Application.Helpers.Interface
{
    public interface ILoginService
    {
        Task<Result<LoginResponsDto>> LoginAsync(LoginRequestDTO dto);
    }
}
