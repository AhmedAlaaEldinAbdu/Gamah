using Ardalis.Result;
using GradeX.Application.Helpers.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Application.Helpers.Interface
{
    public interface IPasswordService
    {
        Task<Result> ResetPasswordAsync(ResetPasswordRequestDTO dto);
        Task<Result> ChangePasswordAsync(ChangePasswordDTO dto, string userId);
      


    }
}
