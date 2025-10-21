using GradeX.Application.Helpers.Dto;
using Microsoft.AspNetCore.Identity.Data;

namespace GradeX.Application.Features.Parent.Command.Login
{
    public class LoginParentCommand  : IRequest<Ardalis.Result.Result<string>>
    {
        public LoginRequestDTO DTO { get; set; }
    }
}
