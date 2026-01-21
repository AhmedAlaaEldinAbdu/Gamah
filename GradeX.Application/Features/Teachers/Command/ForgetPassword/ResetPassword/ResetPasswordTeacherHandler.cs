using Ardalis.Result;
using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Helpers.Interface;
using GradeX.Domain.Entities.UserManagement;
using Microsoft.AspNetCore.Identity;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace GradeX.Application.Features.Teachers.Command.ForgetPassword.ResetPassword
{
    public class ResetPasswordTeacherHandler(IPasswordService passwordService, UserManager<ApplicationUser> _userManager) : IRequestHandler<ResetPasswordTeacherCommand, TeacherResponseResult<bool>>
    {
        

    

        public async Task<TeacherResponseResult<bool>> Handle(ResetPasswordTeacherCommand request, CancellationToken cancellationToken)
        {
  

            var user = await _userManager.Users.FirstOrDefaultAsync(x => x.Id==request.dTO.UserId);
            if (user == null)
                    throw new NotFoundException("USER_NOT_FOUND");

                var hasPassword = await _userManager.HasPasswordAsync(user);

            IdentityResult result;

            if (hasPassword)
            {
                // في حالة وجود باسورد حالي، استخدم ChangePasswordAsync
                // بس بما إننا معندناش الباسورد القديم، نقدر نستخدم ResetPasswordToken
                result = await _userManager.ResetPasswordAsync(user, request.dTO.ResetToken, request.dTO.Password);
            }
            else
            {
                // لو المستخدم ملوش باسورد أساسًا
                result = await _userManager.AddPasswordAsync(user, request.dTO.Password);

            }

            if (!result.Succeeded)
            {
             
                var errorDetails = result.Errors.Select(e => new details
                {
                    parameter = "RestPassword",
                    message = e.Description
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