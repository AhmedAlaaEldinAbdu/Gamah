using System.Security.Cryptography;
using System.Text;

namespace GradeX.Application.Helpers.OtpHasherHelper
{
    public static class OtpHasher
    {
        public static string Hash(string otp, string salt)
        {
            using var sha256 = SHA256.Create();
            var combined = $"{otp}{salt}";
            var bytes = Encoding.UTF8.GetBytes(combined);
            var hash = sha256.ComputeHash(bytes);

            return Convert.ToBase64String(hash);
        }
    }
}
