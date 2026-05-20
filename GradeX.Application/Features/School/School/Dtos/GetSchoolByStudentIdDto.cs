namespace GradeX.Application.Features.School.School.Dtos
{
    public class GetSchoolByStudentIdDto
    {
        public Guid SchoolBrancheId { get; set; }
        public string SchoolTitle { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public Guid StudentId { get; set; }
        public List<GetSchoolAttachmetByStudentIdDto> Attachments { get; set; } = new List<GetSchoolAttachmetByStudentIdDto>();
        public string StudentName { get; set; }
        public Guid GradeId { get; set; }
        public string GradeName { get; set; }
        public Guid? ClassroomId { get; set; }
        public string ClassroomName { get; set; }
        public double? SchoolDistance { get; set; }
        public string City { get; set; }
        public string Neighborhood { get; set; }
        public string Region { get; set; }
        public string Street { get; set; }
        public string buildingNumber { get; set; }
        public string ZipCode { get; set; }
        public int BuildingCount { get; set; }
        public string? Logo { get; set; }
        public List<GetSchoolTeacherByStudentIdDto> Teachers { get; set; } = new List<GetSchoolTeacherByStudentIdDto>();
        public string Email { get; set; }
        public string? WebSite { get; set; }
        public string PhoneNumber { get; set; }
        public string LandlineNumber { get; set; }
        public string CommunicationOfficer { get; set; }
        public decimal TuitionAmount { get; set; }
        public decimal? Total { get; set; }
        public List<StudentSchoolPaidServiceDto> PaidServices { get; set; } = new List<StudentSchoolPaidServiceDto>();
        public List<GetSchoolBookByStudentIdDto> Books { get; set; } = new List<GetSchoolBookByStudentIdDto>();

        public Guid lKPaymentMethodId { get; set; }
        
        public string PaymentMethodName { get; set; }

        public Guid? InstallmentPlanId { get; set; }

        public List<GetSchoolInstallMentByStudentIdDto> Installments { get; set; } = new List<GetSchoolInstallMentByStudentIdDto>();
        public List<GetSchoolSubSystemByStudentIdDto> SubSystem { get; set; } = new List<GetSchoolSubSystemByStudentIdDto>();

        public string? contract { get; set; }








    }
    public class StudentSchoolPaidServiceDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public decimal Amount { get; set; }

        // هل الطالب اشتراها
        public bool IsSelected { get; set; }
    }

    public class GetSchoolTeacherByStudentIdDto
    {
        public Guid TeacherId { get; set; }
        public string TeacherName { get; set; }
        public string MaterialName { get; set; }

    }
    public class GetSchoolAttachmetByStudentIdDto
    {
        public Guid AttachmentId { get; set; }
        public string FileName { get; set; }
        public string FileUrl { get; set; }

    }
    public class GetSchoolBookByStudentIdDto
    {
        public Guid BookId { get; set; }
        public string BookName { get; set; }
        public string MaterialName { get; set; }
        public double Price { get; set; }
        public bool IsSelected { get; set; }


    }
    public class GetSchoolSubSystemByStudentIdDto
    {
        public Guid SubSystemId { get; set; }
        public string SubSystemName { get; set; }


    }
    public class GetSchoolInstallMentByStudentIdDto
    {
        public Guid InstallmentId { get; set; }
        public DateTime DueDate { get; set; }
        public decimal Percentage { get; set; }
        public bool IsPaid { get; set; } =false;

    }

}
