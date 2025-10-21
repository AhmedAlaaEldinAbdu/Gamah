using Ardalis.Result;
using GradeX.Application.Helpers.Dto;
using GradeX.Application.Helpers.Interface;

namespace GradeX.Application.Features.Parent.Command.Login
{
    public class LoginParentHandler(IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator, ILoginService _loginService) : IRequestHandler<LoginParentCommand, Ardalis.Result.Result<string>>
    {


        public async Task<Ardalis.Result.Result<string>> Handle(LoginParentCommand request, CancellationToken cancellationToken)
        {


            var user = await _loginService.LoginAsync(new LoginRequestDTO { PhoneNumber =request.DTO.PhoneNumber ,Password=request.DTO.Password});
            if (!user.IsSuccess)
            {
                var errors = string.Join(", ", user.Errors);
                return Result.Error(errors);
            }


            return Ardalis.Result.Result.Success(user.Value, "LOGIN_SUCCESSFULY");
        }
    }

}