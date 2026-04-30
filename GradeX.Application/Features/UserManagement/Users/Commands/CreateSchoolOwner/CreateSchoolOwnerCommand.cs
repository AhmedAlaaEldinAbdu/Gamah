using GradeX.Application.Features.UserManagement.Users.Commands.Dto;

namespace GradeX.Application.Features.UserManagement.Users.Commands.CreateSchoolOwner
{
    public class CreateSchoolOwnerCommand :   IRequest<ResponseResult<SchoolOwnerDto>>

    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public Guid LKCountryId { get; set; }
        public string CountryCode { get; set; }
        public string PhoneNumber { get; set; }
        public string Password { get; set; }
        public string ConfiremPassword { get; set; }

    }
}
