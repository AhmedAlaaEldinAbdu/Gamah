using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Helpers.Interface;

namespace GradeX.Application.Features.Teachers.Command.ChangePassword
{
    public class ChangePasswordTeacherHandler(IMediator _mediator, IPasswordService _passwordService, ICurrentUser _currentUser)
        : IRequestHandler<ChangePasswordTeacherCommand, TeacherResponseResult<bool>>
    {
        public async Task<TeacherResponseResult<bool>> Handle(ChangePasswordTeacherCommand request, CancellationToken cancellationToken)
        {
            var user = await _passwordService.ChangePasswordAsync(request.DTO, _currentUser.Id.ToString());
            if (!user.IsSuccess)
            {
                var errorDetails = user.Errors.Select(e => new details
                {
                    parameter = "changePassword",
                    message = e
                }).ToList();

                throw new UnauthenticatedException(
                    "CHANGE_PASSWORD_FAILED",
                    errorDetails
                );
            }
            return TeacherResponseResult<bool>.Success(true, "CHANGE_PASSWORD_SUCCESSFULY");
        }
    }
}
