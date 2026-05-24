namespace GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestsApplyJobAdvertisment.Dto
{
    public class TeacherRequestsApplyJobAdvertismentDto
    {
        public Guid ApplicationJobAdvertismentId { get; set; }
        public Guid JobAdvertismentId { get; set; }
        public string JobAdvertismentNameAr { get; set; } 
        public string JobAdvertismentNameEn { get; set; } 

        public Guid TeacherId { get; set; }
        public string TeacherFullName { get; set; }
        public string TeacherEmail { get; set; }
        public string TeacherPhoneNumber { get; set; }

        public int YearsExperience { get; set; }
        public string? ResumeFile { get; set; }

        public WorkShedule WorkShedule { get; set; } //نوع الدوام

        public string Address { get; set; }
        public Guid LKCountryId { get; set; }
        public string LKCountryNameAr { get; set; }
        public string LKCountryNameEn { get; set; }

        public Guid NationalityId { get; set; }
        public string NationalityNameAr { get; set; }
        public string NationalityNameEn { get; set; }

        public Nationality Nationality { get; set; }
        public virtual ICollection<TeacherRequestsApplyJobAdvertismentCountryDto>? JobAdvertisementCountries { get; set; } = new HashSet<TeacherRequestsApplyJobAdvertismentCountryDto>(); //لتحديد الجنسيات

        public virtual ICollection<TeacherRequestsApplyJobAdvertismentQualificationDto> JobAdvertisementQualifications { get; set; } = new HashSet<TeacherRequestsApplyJobAdvertismentQualificationDto>(); //المؤهل الدراسي
    }
    public class TeacherRequestsApplyJobAdvertismentQualificationDto
    {
        public Guid Id { get; set; }
        public string NameAr { get; set; }
        public string NameEn { get; set; }
    }
    public class TeacherRequestsApplyJobAdvertismentCountryDto
    {
        public Guid Id { get; set; }
        public string NameAr { get; set; }
        public string NameEn { get; set; }
    }
}
