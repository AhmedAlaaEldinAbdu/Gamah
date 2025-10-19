using Ardalis.Result;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Application.Helpers
{
    public interface IOTPService
    {
         Task<string> OtpForEmailAsync(string phonenumber);

        Task<Result> OtpConsumptionAsync(string phone, string otp);

        Task DeleteOtpsAsync(string phone);
        Task<Result> ResendOtpAsync(string phone);

    }
}
