using Ardalis.Result;
using GradeX.Application.Common.Response;
using GradeX.Application.Helpers.Dto;
using GradeX.Application.Helpers.Interface;

namespace GradeX.Application.Features.Parent.Command.Login
{
    public class LoginParentHandler(IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator, ILoginService _loginService) : IRequestHandler<LoginParentCommand, ResponseResult<string>>
    {


        public async Task<ResponseResult<string>> Handle(LoginParentCommand request, CancellationToken cancellationToken)
        {


            var user = await _loginService.LoginAsync(new LoginRequestDTO { PhoneNumber =request.DTO.PhoneNumber ,Password=request.DTO.Password ,CountryCode=request.DTO.CountryCode});
            if (!user.IsSuccess)
            {
                var errors = string.Join(", ", user.Errors);
                return ResponseResult<string>.Error(errors);
            }


            return ResponseResult<string>.Success(user.Value, "LOGIN_SUCCESSFULY");
        }
    }

}