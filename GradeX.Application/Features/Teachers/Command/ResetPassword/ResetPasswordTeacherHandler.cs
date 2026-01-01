using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Features.Teachers.Dto;
using GradeX.Application.Features.Teachers.Query.GetById;
using GradeX.Application.Helpers.Interface;

namespace GradeX.Application.Features.Teachers.Command.ResetPassword
{
    public class ResetPasswordTeacherHandler(IMediator _mediator, IPasswordService _passwordService) :
        IRequestHandler<ResetPasswordTeacherCommand, TeacherResponseResult<GetTeacherByIdDto>>
    {
        public async Task<TeacherResponseResult<GetTeacherByIdDto>> Handle(ResetPasswordTeacherCommand request, CancellationToken cancellationToken)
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

            var response = await _mediator.Send(new GetTeacherByIdMobileQuery { UserId = user.Value.Id });

            return TeacherResponseResult<GetTeacherByIdDto>.Success(response.Data, "RESET_PASSWORD_SUCCESSFULY");
        }
    }
}
