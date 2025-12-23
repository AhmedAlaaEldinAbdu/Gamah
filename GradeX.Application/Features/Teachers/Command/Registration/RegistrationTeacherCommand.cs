using GradeX.Application.Features.Teachers.Dto;
using GradeX.Domain.Enums;

namespace GradeX.Application.Features.Teachers.Command.Registration
{
    public class RegistrationTeacherCommand : IRequest<ResponseResult<GetTeacherByIdDto>>
    {
        public string FullName { get; set; }
        public Guid LKCountryId { get; set; }
        public Guid ShcoolBranchId { get; set; }
        public AppLanguage appLanguage { get; set; }
        public UserType UserType { get; set; }
        public string Email { get; set; }
        public string CountryCode { get; set; }
        public string PhoneNumber { get; set; }
        public string Password { get; set; }
        public string ConfiremPassword { get; set; }
        public QualificationType Job { get; set; }
        public DateTime BerthDate { get; set; }
        public Guid NationalityId { get; set; }

    }
}
