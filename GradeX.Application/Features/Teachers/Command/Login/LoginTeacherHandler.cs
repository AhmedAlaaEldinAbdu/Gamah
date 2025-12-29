using GradeX.Application.Features.Teachers.Dto;
using GradeX.Application.Features.Teachers.Query.GetById;
using GradeX.Application.Helpers.Dto;
using GradeX.Application.Helpers.Interface;
using GradeX.Domain.Entities.UserManagement;
using Microsoft.AspNetCore.Identity;

namespace GradeX.Application.Features.Teachers.Command.Login
{
    public class LoginTeacherHandler(UserManager<ApplicationUser> _userManager, IUnitOfWork _unitOfWork,
        IMapper _mapper, IMediator _mediator, ILoginService _loginService)
        : IRequestHandler<LoginTeacherCommand, TeacherResponseResult<GetTeacherByIdDto>>
    {
        public async Task<TeacherResponseResult<GetTeacherByIdDto>> Handle(LoginTeacherCommand request, CancellationToken cancellationToken)
        {
            var users = _userManager.Users.FirstOrDefault(x => x.PhoneNumber == request.DTO.PhoneNumber && x.CountryCode == request.DTO.CountryCode);

            var user = await _loginService.LoginAsync(new LoginRequestDTO { PhoneNumber = request.DTO.PhoneNumber, Password = request.DTO.Password, CountryCode = request.DTO.CountryCode });

            if (!user.IsSuccess)
            {
                var errors = string.Join(", ", user.Errors);
               // return TeacherResponseResult<GetTeacherByIdDto>.UnAuthenticated(errors);
            }
            var response = await _mediator.Send(new GetTeacherByIdQuery { Id = Guid.Parse(users.Id) });

            response.Data.Token = response.Data.PhoneNumberConfirmed ? user.Value : "";

            return TeacherResponseResult<GetTeacherByIdDto>.Success(response.Data, "LOGIN_SUCCESSFULY");
        }
    }
}
