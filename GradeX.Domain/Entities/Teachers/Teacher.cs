using GradeX.Domain.Entities.DailyReports;
using GradeX.Domain.Entities.Messages;
using GradeX.Domain.Entities.Notes;
using GradeX.Domain.Entities.School.Lesson;
using GradeX.Domain.Entities.Students;
using GradeX.Domain.Entities.UserManagement;

namespace GradeX.Domain.Entities.Teachers
{
    public class Teacher : BaseAuditableEntity
    {
        public string UserId { get; set; }
        public virtual ApplicationUser User { get; set; }
        public Guid? SchoolBrancheId { get; set; }
        public virtual Domain.Entities.School.SchoolBranches? SchoolBranches { get; set; }
        public QualificationType Job { get; set; }
        public DateTime BerthDate { get; set; }
        public Guid NationalityId { get; set; }
        public virtual LKCountries Nationality { get; set; }
        public Guid? LKAdministrativePositionId { get; set; }
        public virtual LKAdministrativePosition? LKAdministrativePosition { get; set; }
        public Guid? LKTeacherLevelId { get; set; }
        public virtual LKTeacherLevel? LKTeacherLevel { get; set; }
        public virtual ICollection<TeacherMaterial> TeacherMaterials { get; set; } = new HashSet<TeacherMaterial>();
        public IdentityType? IdentityType { get; set; }
        public string? IdentityNumber { get; set; }
        public string? DraivingLicenseNumber { get; set; }
        public SocialStatus? SocialStatus { get; set; }
        public string? Indrodaction { get; set; }
        public virtual ICollection<Experaince> Experainces { get; set; } = new HashSet<Experaince>();
        public virtual ICollection<TeacherLanguage> TeacherLanguages { get; set; } = new HashSet<TeacherLanguage>();
        public virtual ICollection<TrainingCourse> TrainingCourses { get; set; } = new HashSet<TrainingCourse>();
        public string? ResumeFile { get; set; }
        public string? IntroVideo { get; set; }
        public virtual ICollection<StudentInterview> StudentInterviews { get; set; } = new HashSet<StudentInterview>();
        public virtual ICollection<Note> Notes { get; set; } = new HashSet<Note>();
        public virtual ICollection<DailyReport> DailyReports { get; set; } = new HashSet<DailyReport>();

        public virtual ICollection<ApplicationsJobAdvertisement> ApplicationsJobAdvertisements { get; set; } = new HashSet<ApplicationsJobAdvertisement>(); //المزايا
        public virtual ICollection<Interview> Interviews { get; set; } = new HashSet<Interview>(); // المعلم
        public virtual ICollection<Interview> SupervisedInterviews { get; set; } = new HashSet<Interview>(); // المشرف
        public virtual ICollection<TeacherAssignment> TeacherAssignments { get; set; } = new HashSet<TeacherAssignment>();
        public virtual ICollection<Lessons> Lessons { get; set; } = new HashSet<Lessons>();

        public virtual ICollection<Attendance.Attendance> Attendances { get; set; } = new HashSet<Attendance.Attendance>();
        public virtual ICollection<Attendance.RequestEarlyLeave> RequestEarlyLeaves { get; set; } = new HashSet<Attendance.RequestEarlyLeave>();

        public string? PictureProfilePath { get; set; }
        public virtual ICollection<Message> Messages { get; set; } = new HashSet<Message>();

        public virtual ICollection<MessageTeachers> MessageTeachers { get; set; } = new HashSet<MessageTeachers>();
        public virtual ICollection<TeacherQualification> Qualifications { get; set; } = new HashSet<TeacherQualification>();
        public virtual ICollection<TeacherFavoriteJobAdvertisement> FavoriteJobAdvertisements { get; set; } = new HashSet<TeacherFavoriteJobAdvertisement>();
    }
}
