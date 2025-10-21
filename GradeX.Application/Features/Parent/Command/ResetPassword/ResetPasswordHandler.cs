using Ardalis.Result;
using GradeX.Application.Helpers.Interface;

namespace GradeX.Application.Features.Parent.Command.ResetPassword
{
    public class ResetPasswordHandler(IUnitOfWork _unitOfWork, IPasswordService _passwordService) : IRequestHandler<ResetPasswordCommand, Ardalis.Result.Result<string>>
    {


        public async Task<Ardalis.Result.Result<string>> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
        {


            var user = await _passwordService.ResetPasswordAsync(request.dTO);
            if (!user.IsSuccess)
            {
                var errors = string.Join(", ", user.Errors);
                return Result.Error(errors);
            }


            return Ardalis.Result.Result.Success(request.dTO.PhoneNumber, "RESET_PASSWORD_SUCCESSFULY");
        }
    }

}