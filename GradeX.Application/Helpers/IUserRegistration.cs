using Ardalis.Result;
using GradeX.Domain.Entities.UserManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Application.Helpers
{
    public interface IUserRegistration
    {
        Task<Result<string>> ConfirmUserAsync(VerifyOtpDTO dto);
        Task<Result<ApplicationUser>> RegisterUserAsync(UserRegisterDto dto);

    }
}
