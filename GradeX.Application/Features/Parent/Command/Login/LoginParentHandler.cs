using Ardalis.Result;
using GradeX.Application.Common.Response;
using GradeX.Application.Features.Parent.Dto;
using GradeX.Application.Features.Parent.Query.GetById;
using GradeX.Application.Helpers.Dto;
using GradeX.Application.Helpers.Interface;
using GradeX.Domain.Entities.UserManagement;
using Microsoft.AspNetCore.Identity;
using System.Numerics;

namespace GradeX.Application.Features.Parent.Command.Login
{
    public class LoginParentHandler(UserManager<ApplicationUser> _userManager,IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator, ILoginService _loginService) : IRequestHandler<LoginParentCommand, ResponseResult<GetParentByIdDto>>
    {


        public async Task<ResponseResult<GetParentByIdDto>> Handle(LoginParentCommand request, CancellationToken cancellationToken)
        {

          //  var users = _userManager.Users.FirstOrDefault(x => x.PhoneNumber == request.DTO.PhoneNumber && x.CountryCode == request.DTO.CountryCode);

            var user = await _loginService.LoginAsync(new LoginRequestDTO { PhoneNumber =request.DTO.PhoneNumber ,Password=request.DTO.Password ,CountryCode=request.DTO.CountryCode});

            if (!user.IsSuccess)
            {
                var errors = string.Join(", ", user.Errors);
                return ResponseResult<GetParentByIdDto>.Error(errors);
            }
            var response = await _mediator.Send(new GetParentByIdQuery { Id = user.Value.UserId });

            response.Data.Token =response.Data.PhoneNumberConfirmed? user.Value.Token:"";

            return ResponseResult<GetParentByIdDto>.Success(response.Data, "LOGIN_SUCCESSFULY");
        }
    }

}