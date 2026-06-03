using GradeX.Domain.Entities.Attendance;
using GradeX.Domain.Entities.Books;
using GradeX.Domain.Entities.Customers;
using GradeX.Domain.Entities.Parents;
using GradeX.Domain.Entities.RegistrationAdvertisements;
using GradeX.Domain.Entities.School.Contracts;
using GradeX.Domain.Entities.School.RegistrationAnouncements;

namespace GradeX.Domain.Entities.School
{
    public class SchoolBranches : BaseAuditableEntity
    {
        public Guid LKCountryId { get; set; }
        public virtual LookUps.LKCountries LKCountry { get; set; }
        public string City { get; set; }
        public string? CodeSchoolCity { get; set; }
        public string Neighborhood { get; set; }
        public string Region { get; set; }
        public string Street { get; set; }
        public string buildingNumber { get; set; }
        public string ZipCode { get; set; }
        public int BuildingCount { get; set; }
        public int ClassCount { get; set; }
        public double SchoolSpace { get; set; }
        //تحديد الموقع على الخريطة
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string? Address { get; set; } //Full address
        // اوقات العمل
        public TimeSpan? WorkingHoursFrom { get; set; }
        public TimeSpan? WorkingHoursTo { get; set; }

        public string? Logo { get; set; }

        public Guid SchoolId { get; set; }
        public virtual School School { get; set; }

        public virtual ICollection<Lessons> Lessons { get; set; } = new HashSet<Lessons>();
        public virtual ICollection<Book> Books { get; set; } = new HashSet<Book>();

        public virtual ICollection<Material> Materials { get; set; } = new HashSet<Material>();

        public virtual ICollection<RegistrationAdvertisement> RegistrationAdvertisements { get; set; } = new HashSet<RegistrationAdvertisement>();

        public virtual ICollection<StudentInterview> StudentInterviews { get; set; } = new HashSet<StudentInterview>();
        public virtual ICollection<ApplicationUser> Users { get; set; } = new List<ApplicationUser>();
        public virtual ICollection<Teacher> Teachers { get; set; } = new HashSet<Teacher>();
        public virtual ICollection<MonthlyCalendar> MonthlyCalendar { get; set; } = new HashSet<MonthlyCalendar>();
        public virtual ICollection<JobAdvertisement> JobAdvertisement { get; set; } = new HashSet<JobAdvertisement>();
        public virtual ICollection<Interview> Interviews { get; set; } = new HashSet<Interview>();
        public virtual ICollection<Student> Students { get; set; } = new HashSet<Student>();
        public virtual ICollection<TuitionFees>? TuitionFees { get; set; } = new HashSet<TuitionFees>();
        public virtual ICollection<Offer>? Offers { get; set; } = new HashSet<Offer>();
        public virtual ICollection<TeacherAssignment> TeacherAssignments { get; set; } = new HashSet<TeacherAssignment>();

        public virtual ICollection<StudentApplication>? StudentApplications { get; set; } = new HashSet<StudentApplication>(); // النسب والتواريخ لكل دفعه

        public virtual ICollection<AcademicCalendar> AcademicCalendars { get; set; } = new HashSet<AcademicCalendar>(); // التقويم الاكاديمي

        public virtual ICollection<Preparation>? Preparations { get; set; } = new HashSet<Preparation>(); // التحضير
        public virtual ICollection<SchoolTask> SchoolTasks { get; set; } = new HashSet<SchoolTask>();
        public virtual ICollection<Message> Messages { get; set; } = new HashSet<Message>();
        public virtual ICollection<RequestAppointment> RequestAppointments { get; set; } = new HashSet<RequestAppointment>();
        public virtual ICollection<Note> Notes { get; set; } = new HashSet<Note>();
        public virtual ICollection<Classroom> Classrooms { get; set; } = new List<Classroom>();
        public virtual ICollection<StudentRequestEarlyLeave> StudentRequestEarlyLeaves { get; set; } = new HashSet<StudentRequestEarlyLeave>();




        public virtual ICollection<StudentReminder> StudentReminders { get; set; } = new HashSet<StudentReminder>(); // تذكير الطالب
        public virtual ICollection<StudentHomework> StudentHomeworks { get; set; } = new HashSet<StudentHomework>(); // واجب الطالب

        public virtual ICollection<Attendance.RequestEarlyLeave> RequestEarlyLeaves { get; set; } = new HashSet<Attendance.RequestEarlyLeave>();
        public virtual ICollection<SchoolAttacment> SchoolAttacments { get; set; } = new HashSet<SchoolAttacment>();
        public virtual ICollection<Invoice.Invoice> Invoices { get; set; } = new List<Invoice.Invoice>();  // الفاوتير


        public virtual ICollection<RegistrationAnouncement> RegistrationAnouncement { get; set; } = new HashSet<RegistrationAnouncement>();

        public virtual ICollection<ParentFavoriteSchool> ParentFavoriteSchools { get; set; } = new HashSet<ParentFavoriteSchool>();

        public virtual ICollection<SchoolContract> SchoolContracts { get; set; } = new HashSet<SchoolContract>();
        public virtual ICollection<Customer> Customers { get; set; } = new HashSet<Customer>();
    }
}
