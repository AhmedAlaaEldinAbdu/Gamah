namespace GradeX.Application.Features.Teachers.Dto
{
    public class TeacherDto
    {
        public Guid Id { get; set; }
        public string UserId { get; set; }
        public string FullName { get; set; }
        public Guid LKCountryId { get; set; }
        public string CountryName { get; set; }
        public string Email { get; set; }
        public string CountryCode { get; set; }
        public string PhoneNumber { get; set; }
        public string? PictureProfilePath { get; set; }
        public QualificationType Job { get; set; }
        public DateTime BerthDate { get; set; }
        public Guid NationalityId { get; set; }
        public string NationalityName { get; set; }
    }
}
