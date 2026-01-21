using GradeX.Application.Features.Teachers.Dto;

namespace GradeX.Application.Features.Teachers.Command.Registration
{
    public class RegistrationTeacherCommand : IRequest<TeacherResponseResult<GetTeacherByIdDto>>
    {
        public string FullName { get; set; }
        public Guid LKCountryId { get; set; }
        public AppLanguage appLanguage { get; set; }
        public UserType UserType { get; set; }
        public string Email { get; set; }
        public string CountryCode { get; set; }
        public string PhoneNumber { get; set; }
        public string Password { get; set; }
        public string ConfiremPassword { get; set; }
        public QualificationType Job { get; set; }
        public DateTime BirthDate { get; set; }
        public Guid NationalityId { get; set; }
        public List<Guid> MaterialId { get; set; }
    }
}
