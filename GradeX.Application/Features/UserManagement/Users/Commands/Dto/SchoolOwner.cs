namespace GradeX.Application.Features.UserManagement.Users.Commands.Dto
{
    public class SchoolOwnerDto
    {
        public string Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public Guid LKCountryId { get; set; }
        public string CountryCode { get; set; }
        public string PhoneNumber { get; set; }
    }
}
