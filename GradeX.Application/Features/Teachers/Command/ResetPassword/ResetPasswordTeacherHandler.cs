using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Helpers.Interface;

namespace GradeX.Application.Features.Teachers.Command.ResetPassword
{
    public class ResetPasswordTeacherHandler(IMediator _mediator, IPasswordService _passwordService) :
        IRequestHandler<ResetPasswordTeacherCommand, TeacherResponseResult<bool>>
    {
        public async Task<TeacherResponseResult<bool>> Handle(ResetPasswordTeacherCommand request, CancellationToken cancellationToken)
        {
            var user = await _passwordService.ResetPasswordAsync(request.dTO);
            if (!user.IsSuccess)
            {
                var errorDetails = user.Errors.Select(e => new details
                {
                    parameter = "ResetPassword",
                    message = e
                }).ToList();

                throw new UnauthenticatedException(
                    "RESET_PASSWORD_FAILED",
                    errorDetails
                );
            }
            return TeacherResponseResult<bool>.Success(true, "RESET_PASSWORD_SUCCESSFULY");
        }
    }
}
