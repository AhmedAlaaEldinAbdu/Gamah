using Ardalis.Result;
using GradeX.Application.Features.Parent.Command.Login;
using GradeX.Application.Helpers.Dto;
using GradeX.Application.Helpers.Interface;

namespace GradeX.Application.Features.Parent.Command.ChangePasswoed
{
    public class ChangePasswordHandler(IUnitOfWork _unitOfWork, IPasswordService _passwordService ,ICurrentUser _currentUser) : IRequestHandler<ChangePasswordCommand, Ardalis.Result.Result<string>>
    {


        public async Task<Ardalis.Result.Result<string>> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
        {


            var user = await _passwordService.ChangePasswordAsync(request.DTO ,_currentUser.Id.ToString());
            if (!user.IsSuccess)
            {
                var errors = string.Join(", ", user.Errors);
                return Result.Error(errors);
            }


            return Ardalis.Result.Result.Success(_currentUser.Id.ToString(), "CHANGE_PASSWORD_SUCCESSFULY");
        }
    }

}