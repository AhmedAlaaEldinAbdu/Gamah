
namespace GradeX.Application.Helpers.Dto
{
    public class LoginRequestDTO
    {
        public string CountryCode { get; set; }
        public string PhoneNumber { get; set; }
        public string Password { get; set; }
        public UserType? UserType { get; set; }

    }
}
