using GradeX.Domain.Entities.Attendance;
using GradeX.Domain.Entities.DailyReports;
using GradeX.Domain.Entities.Parents;
using GradeX.Domain.Entities.School.Contracts;
using GradeX.Domain.Entities.School.Invoice;

namespace GradeX.Domain.Entities.Students
{
    public class Student : BaseAuditableEntity
    {
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string ThirdName { get; set; }
        public string FourthName { get; set; }
        public Guid LKCountryId { get; set; }
        public virtual LKCountries lKCountries { get; set; }
        public DateTime DateOfBirth { get; set; }
        public bool HasDisability { get; set; }
        public string? DisabilityType { get; set; }
        public string? MotherNumber { get; set; }
        public string? MotherCountryCode { get; set; }
        public string? EmergencyNumber { get; set; }
        public string? EmergencyCountryCode { get; set; }
        public string? ProfilePicture { get; set; }

        public string? ParentNationalId { get; set; }   // رقم هوية الأب
        public string? StudentNationalId { get; set; }  // رقم هوية الطالب
        public Guid? NationalityId { get; set; }
        public virtual LKCountries? Nationality { get; set; }
        
        public bool? HasAnotherNationality { get; set; } // هل يمتلك جنسية أخرى
                                                         
        public Guid? SchoolBrancheId { get; set; }
        public virtual Domain.Entities.School.SchoolBranches? SchoolBranches { get; set; }
        public Guid? GradeId { get; set; }
        public virtual Grade? Grade { get; set; }
        public Guid? ClassroomId { get; set; }
        public virtual Classroom? Classroom { get; set; }

        public Guid ParentId { get; set; }
        public virtual Parent Parent { get; set; }

        public virtual ICollection<StudentInterview> StudentInterviews { get; set; } = new HashSet<StudentInterview>();

        public virtual ICollection<StudentApplication>? StudentApplications { get; set; } = new HashSet<StudentApplication>(); // النسب والتواريخ لكل دفعه
        public virtual ICollection<LessonsStudent> LessonsStudent { get; set; } = new HashSet<LessonsStudent>();
        public virtual ICollection<TaskStudent> TaskStudents { get; set; } = new HashSet<TaskStudent>();
        public virtual ICollection<Message> Messages { get; set; } = new HashSet<Message>();
        public virtual ICollection<RequestAppointment> RequestAppointments { get; set; } = new HashSet<RequestAppointment>();
        public virtual ICollection<Note> Notes { get; set; } = new HashSet<Note>();


        public virtual ICollection<StudentReminder.StudentReminder> StudentReminders { get; set; } = new HashSet<StudentReminder.StudentReminder>(); // تذكير الطالب
        public virtual ICollection<StudentHomework.StudentHomework> StudentHomeworks { get; set; } = new HashSet<StudentHomework.StudentHomework>(); // واجب الطالب
        public virtual ICollection<StudentDelegation> StudentDelegations { get; set; } = new HashSet<StudentDelegation>(); // التفويض 

        public virtual ICollection<Attendance.Attendance> Attendances { get; set; } = new HashSet<Attendance.Attendance>();
        public virtual ICollection<MessageStudents> MessageStudents { get; set; } = new HashSet<MessageStudents>();
        public virtual ICollection<NoteStudents> NoteStudents { get; set; } = new HashSet<NoteStudents>();
        public virtual ICollection<DailyReportStudent> DailyReportStudents { get; set; } = new List<DailyReportStudent>();
        //public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();  // الفاوتير

        public virtual ICollection<SchoolContract> SchoolContracts { get; set; } = new HashSet<SchoolContract>();
        public virtual ICollection<Customers.Customer> Customers { get; set; } = new HashSet<Customers.Customer>();

        public virtual ICollection<ParentContract> ParentContracts { get; set; } = new HashSet<ParentContract>();
        public virtual ICollection<StudentRequestEarlyLeave> StudentRequestEarlyLeaves { get; set; } = new HashSet<StudentRequestEarlyLeave>();

    }
}
