using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Features.Teachers.Dto;
using GradeX.Application.Features.Teachers.Query.GetById;
using GradeX.Application.Helpers.Dto;
using GradeX.Application.Helpers.Interface;
using GradeX.Domain.Entities.UserManagement;
using Microsoft.AspNetCore.Identity;
using SystemException = GradeX.Application.Common.Response.Exceptions.SystemException;

namespace GradeX.Application.Features.Teachers.Command.Login
{
    public class LoginTeacherHandler(UserManager<ApplicationUser> _userManager, IUnitOfWork _unitOfWork,
        IMapper _mapper, IMediator _mediator, ILoginService _loginService)
        : IRequestHandler<LoginTeacherCommand, TeacherResponseResult<GetTeacherByIdDto>>
    {
        public async Task<TeacherResponseResult<GetTeacherByIdDto>> Handle(LoginTeacherCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var users = _userManager.Users.FirstOrDefault(x => x.PhoneNumber == request.DTO.PhoneNumber && x.CountryCode == request.DTO.CountryCode);

                var user = await _loginService.LoginAsync(new LoginRequestDTO { PhoneNumber = request.DTO.PhoneNumber, Password = request.DTO.Password, CountryCode = request.DTO.CountryCode });

                if (!user.IsSuccess)
                {
                    var errorDetails = user.Errors.Select(e => new details
                    {
                        parameter = "login",
                        message = e
                    }).ToList();

                    throw new UnauthenticatedException(
                        "LOGIN_FAILED",
                        errorDetails
                    );
                }
                var response = await _mediator.Send(new GetTeacherByIdQuery { UserId = users.Id});

                response.Data.Token = response.Data.PhoneNumberConfirmed ? user.Value : "";

                return TeacherResponseResult<GetTeacherByIdDto>.Success(response.Data, "LOGIN_SUCCESSFULY");
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
