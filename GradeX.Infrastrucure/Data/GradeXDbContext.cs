using GradeX.Domain.Entities;
using GradeX.Domain.Entities.Attendance;
using GradeX.Domain.Entities.Customers;
using GradeX.Domain.Entities.DailyReports;
using GradeX.Domain.Entities.Leaves;
using GradeX.Domain.Entities.LookUps;
using GradeX.Domain.Entities.LookUps.City;
using GradeX.Domain.Entities.Notifications;
using GradeX.Domain.Entities.Parents;
using GradeX.Domain.Entities.RegistrationAdvertisements;
using GradeX.Domain.Entities.School;
using GradeX.Domain.Entities.School.Contracts;
using GradeX.Domain.Entities.School.Invoice;
using GradeX.Domain.Entities.School.Lesson;
using GradeX.Domain.Entities.School.RegistrationAnouncements;
using GradeX.Domain.Entities.School.SchoolCourse;
using GradeX.Domain.Entities.SchoolOwners;
using GradeX.Domain.Entities.Students;
using GradeX.Domain.Entities.UserManagement;
using GradeX.Infrastructure.Data.Configurations.Education;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage;

namespace GradeX.Infrastructure.Data;

public class GradeXDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, string,
    IdentityUserClaim<string>, ApplicationUserRole, IdentityUserLogin<string>,
    IdentityRoleClaim<string>, IdentityUserToken<string>>, IGradeXDbContext
{

    public GradeXDbContext(DbContextOptions<GradeXDbContext> options) :
        base(options)
    {
        //this.ChangeTracker.LazyLoadingEnabled = false;

    }

    #region User Mangement 

    public DbSet<Permission> Permissions { get; set; }
    public DbSet<RolePermission> RolePermissions { get; set; }
    public DbSet<OtpEntry> OtpEntry { get; set; }
    public DbSet<Parent> Parents { get; set; }
    public DbSet<ParentFavoriteSchool> ParentFavoriteSchools { get; set; }
    public DbSet<ParentContract> ParentContracts { get; set; }




    #endregion

    #region Attendance 
    public DbSet<Attendance> Attendances { get; set; }
    public DbSet<EarlyLeaveAttachment> EarlyLeaveAttachments { get; set; }
    public DbSet<RequestEarlyLeave> RequestEarlyLeaves { get; set; }

    public DbSet<StudentEarlyLeaveAttachment> StudentEarlyLeaveAttachments { get; set; }
    public DbSet<StudentRequestEarlyLeave> StudentRequestEarlyLeaves { get; set; }
    #endregion

    #region School
    public DbSet<GradeX.Domain.Entities.School.School> Schools { get; set; }
    public DbSet<GradeX.Domain.Entities.School.LicensesAttachment> LicensesAttachments { get; set; }
    public DbSet<GradeX.Domain.Entities.School.SchoolAttacment> SchoolAttacments { get; set; }
    public DbSet<GradeX.Domain.Entities.School.LicensesAttachmentsFacilities> LicensesAttachmentsFacilities { get; set; }
    public DbSet<GradeX.Domain.Entities.School.SchoolApplicationFeature> SchoolApplicationsFeatures { get; set; }
    public DbSet<GradeX.Domain.Entities.School.SchoolBranches> SchoolBranches { get; set; }
    public DbSet<GradeX.Domain.Entities.School.FinancialData> FinancialDatas { get; set; }
    public DbSet<Leave> Leaves { get; set; }
    public DbSet<SchoolStage> SchoolStages { get; set; }
    public DbSet<Domain.Entities.School.JobAdvertisement> JobAdvertisements { get; set; }
    public DbSet<Domain.Entities.School.JobAdvertisementCountry> JobAdvertisementCountries { get; set; }
    public DbSet<Domain.Entities.School.JobAdvertisementQualification> JobAdvertisementQualifications { get; set; }
    public DbSet<Domain.Entities.School.JobAdvertisementLanguage> JobAdvertisementLanguages { get; set; }
    public DbSet<Domain.Entities.School.JobAdvertisementJobBenefit> JobAdvertisementBenefits { get; set; }
    public DbSet<Domain.Entities.School.JobAdvertisementSchoolStage> JobAdvertisementSchoolStages { get; set; }
    public DbSet<Domain.Entities.School.JobAdvertismentMaterial> JobAdvertismentMaterials { get; set; }

    public DbSet<Domain.Entities.School.Offer> Offers { get; set; }
    public DbSet<Domain.Entities.School.OfferCondition> OfferConditions { get; set; }

    public DbSet<Lessons> Lessons { get; set; }
    public DbSet<LessonsStudent> LessonsStudent { get; set; }
    public DbSet<LessonsAttachment> LessonsAttachment { get; set; }
    public DbSet<AcademicSystemSchool> AcademicSystemSchools { get; set; }
    public DbSet<AcademicSubSystemSchool> AcademicSubSystemSchools { get; set; }


    public DbSet<RegistrationAnouncement> RegistrationAnnouncements { get; set; }
    public DbSet<RegistrationAnouncementGrade> RegistrationAnnouncementsGrade { get; set; }

    public DbSet<SchoolContract> SchoolContracts { get; set; }
    public DbSet<WithdrawalPeriod> WithdrawalPeriods { get; set; }

    #region Invoice 
    public DbSet<Invoice> Invoices { get; set; }
    public DbSet<InvoiceItem> InvoiceItems { get; set; }
    #endregion

    #region SchoolCourse
    public DbSet<SchoolCourse> SchoolCourses { get; set; }

    public DbSet<SchoolCourseClassRoom> SchoolCourseClassRooms { get; set; }

    public DbSet<SchoolCourseStudent> SchoolCourseStudents { get; set; }

    public DbSet<SchoolLecture> SchoolLectures { get; set; }

    public DbSet<SchoolLectureAttachment> SchoolLectureAttachments { get; set; }

    public DbSet<StudentLectureProgress> StudentLectureProgresses { get; set; }

    #endregion

    #region TuitionFees
    public DbSet<Domain.Entities.School.TuitionFees> TuitionFees { get; set; }
    public DbSet<Domain.Entities.School.Installment> Installments { get; set; }
    public DbSet<Domain.Entities.School.TuitionFeesPaidService> TuitionFeesPaidServices { get; set; }
    public DbSet<Domain.Entities.School.TuitionFeesPaymentMethod> TuitionFeesPaymentMethods { get; set; }
    public DbSet<Domain.Entities.School.TuitionFeesService> TuitionFeesServices { get; set; }
    public DbSet<Domain.Entities.School.InstallmentPlan> InstallmentPlans { get; set; }


    #endregion
    #region AcademicCalendar 
    public DbSet<Domain.Entities.School.AcademicCalendar> AcademicCalendars { get; set; }
    public DbSet<Domain.Entities.School.AcademicAssembly> AcademicAssemblies { get; set; }
    public DbSet<Domain.Entities.School.AcademicBreak> AcademicBreaks { get; set; }
    public DbSet<Domain.Entities.School.AcademicDaySchedule> AcademicDaySchedules { get; set; }
    public DbSet<Domain.Entities.School.AcademicDayScheduleDay> AcademicDayScheduleDays { get; set; }
    public DbSet<Domain.Entities.School.AcademicBreakfast> AcademicBreakfasts { get; set; }
    public DbSet<Domain.Entities.School.AcademicBreakDay> AcademicBreakDays { get; set; }
    public DbSet<Domain.Entities.School.AcademicAssemblyDay> AcademicAssemblyDays { get; set; }
    public DbSet<Domain.Entities.School.AcademicBreakfastDay> AcademicBreakfastDays { get; set; }
    #endregion
    #region Preparation
    public DbSet<Domain.Entities.School.Preparation> Preparations { get; set; }
    public DbSet<Domain.Entities.School.PreparationClassRoom> PreparationClassRooms { get; set; }
    public DbSet<Domain.Entities.School.PreparationAttachment> PreparationAttachments { get; set; }
    #endregion
    #endregion
    #region LookUps
    public DbSet<GradeX.Domain.Entities.LookUps.LKCountries> LKCountries { get; set; }
    public DbSet<GradeX.Domain.Entities.LookUps.LKApplicationFeatures> LKApplicationFeatures { get; set; }
    public DbSet<LKFacilities> LKFacilities { get; set; }
    public DbSet<GradeX.Domain.Entities.LookUps.LKSchoolStage> LKSchoolStages { get; set; }
    public DbSet<GradeX.Domain.Entities.LookUps.LKJobBenefit> LKJobBenefits { get; set; }
    public DbSet<GradeX.Domain.Entities.LookUps.LKLanguage> LKLanguages { get; set; }
    public DbSet<GradeX.Domain.Entities.LookUps.LKLevel> LKLanguageLevels { get; set; }
    public DbSet<GradeX.Domain.Entities.LookUps.LKQualification> LKQualifications { get; set; }
    public DbSet<GradeX.Domain.Entities.LookUps.LKAdministrativePosition> LKAdministrativePositions { get; set; }
    public DbSet<GradeX.Domain.Entities.LookUps.LKTeacherLevel> LKTeacherLevels { get; set; }
    public DbSet<GradeX.Domain.Entities.LookUps.LKPaymentMethod> LKPaymentMethods { get; set; }
    public DbSet<City> Citys { get; set; }
    public DbSet<Region> Regions { get; set; }
    public DbSet<LKUniversity> LKUniversities { get; set; }


    #endregion
    #region Education
    public DbSet<GradeX.Domain.Entities.Education.AcademicSystem> AcademicSystems { get; set; }
    public DbSet<GradeX.Domain.Entities.Education.AcademicSubSystem> AcademicSubSystems { get; set; }
    public DbSet<GradeX.Domain.Entities.Education.AcademicSystemCountry> AcademicSystemCountries { get; set; }
    public DbSet<GradeX.Domain.Entities.Education.Grade> Grades { get; set; }
    public DbSet<GradeX.Domain.Entities.Education.Classroom> Classrooms { get; set; }
    public DbSet<GradeX.Domain.Entities.Education.Material> Materials { get; set; }
    public DbSet<GradeX.Domain.Entities.Education.MaterialGrade> MaterialGrades { get; set; }


    public DbSet<Domain.Entities.Books.Book> Books { get; set; }
    public DbSet<Domain.Entities.Books.BookGrade> BookGrades { get; set; }

    #endregion
    #region Teacher
    public DbSet<GradeX.Domain.Entities.Teachers.Teacher> Teachers { get; set; }
    public DbSet<GradeX.Domain.Entities.Teachers.TeacherLanguage> TeacherLanguages { get; set; }
    public DbSet<GradeX.Domain.Entities.Teachers.TeacherMaterial> TeacherMaterials { get; set; }
    public DbSet<GradeX.Domain.Entities.Teachers.TeacherQualification> TeacherQualifications { get; set; }
    public DbSet<GradeX.Domain.Entities.Teachers.TechnicalApp> TechnicalApps { get; set; }
    public DbSet<GradeX.Domain.Entities.Teachers.TechnicalSkill> TechnicalSkills { get; set; }
    public DbSet<Domain.Entities.Teachers.PersonalSkills> PersonalSkills { get; set; }
    public DbSet<GradeX.Domain.Entities.Teachers.TrainingCourse> TrainingCourses { get; set; }
    public DbSet<GradeX.Domain.Entities.Teachers.ExperainceAttachment> ExperainceAttachments { get; set; }
    public DbSet<GradeX.Domain.Entities.Teachers.ExperainceStage> ExperainceStages { get; set; }
    public DbSet<GradeX.Domain.Entities.Teachers.Experaince> Experainces { get; set; }

    public DbSet<GradeX.Domain.Entities.Teachers.TeacherAssignmentClassroom> TeacherAssignmentClassrooms { get; set; }

    public DbSet<GradeX.Domain.Entities.Teachers.TeacherAssignmentBook> TeacherAssignmentBooks { get; set; }
    public DbSet<GradeX.Domain.Entities.Teachers.TeacherAssignment> TeacherAssignments { get; set; }

    public DbSet<GradeX.Domain.Entities.Teachers.TeacherFavoriteJobAdvertisement> TeacherFavoriteJobAdvertisements { get; set; }

    #endregion
    #region Student
    public DbSet<GradeX.Domain.Entities.Students.Student> Students { get; set; }
    public DbSet<GradeX.Domain.Entities.Students.StudentApplication> StudentApplications { get; set; }
    public DbSet<GradeX.Domain.Entities.Students.StudentApplicationOffer> StudentApplicationOffers { get; set; }
    public DbSet<GradeX.Domain.Entities.Students.StudentApplicationPaidService> StudentApplicationPaidServices { get; set; }
    public DbSet<GradeX.Domain.Entities.Students.StudentApplicationBook> StudentApplicationBooks { get; set; }
    public DbSet<GradeX.Domain.Entities.Students.StudentDelegation> StudentDelegations { get; set; }

    #region StudentHomework
    public DbSet<GradeX.Domain.Entities.Students.StudentHomework.StudentHomework> StudentHomeworks { get; set; }
    public DbSet<GradeX.Domain.Entities.Students.StudentHomework.StudentHomeworkAttachment> StudentHomeworkAttachments { get; set; }
    #endregion
    #region StudentReminder
    public DbSet<GradeX.Domain.Entities.Students.StudentReminder.StudentReminder> StudentReminders { get; set; }
    public DbSet<GradeX.Domain.Entities.Students.StudentReminder.StudentReminderAttachment> StudentReminderAttachments { get; set; }
    #endregion

    #endregion

    #region SchoolTask
    public DbSet<GradeX.Domain.Entities.Tasks.SchoolTask> SchoolTasks { get; set; }
    public DbSet<GradeX.Domain.Entities.Tasks.TaskCorrection> TaskCorrections { get; set; }
    public DbSet<GradeX.Domain.Entities.Tasks.TaskStudent> TaskStudents { get; set; }
    public DbSet<GradeX.Domain.Entities.Tasks.SchoolTaskAttachment> SchoolTaskAttachments { get; set; }
    public DbSet<GradeX.Domain.Entities.Tasks.TaskCorrectionAttachment> TaskCorrectionAttachments { get; set; }
    public DbSet<GradeX.Domain.Entities.Tasks.TaskSubmissionAttachment> TaskSubmissionAttachments { get; set; }

    #endregion
    #region Message
    public DbSet<GradeX.Domain.Entities.Messages.Message> Messages { get; set; }
    public DbSet<GradeX.Domain.Entities.Messages.MessageTeachers> MessageTeachers { get; set; }
    public DbSet<GradeX.Domain.Entities.Messages.MessageAtachment> MessageAtachments { get; set; }
    public DbSet<GradeX.Domain.Entities.Messages.RequestAppointment> RequestAppointment { get; set; }

    public DbSet<GradeX.Domain.Entities.Notes.Note> Notes { get; set; }
    public DbSet<GradeX.Domain.Entities.Notes.NoteAttachment> NoteAttachments { get; set; }
    public DbSet<GradeX.Domain.Entities.Notes.NoteStudents> NoteStudents { get; set; }
    public DbSet<GradeX.Domain.Entities.Messages.MessageStudents> MessageStudents { get; set; }


    #endregion

    public DbSet<LKAttachment> LKAttachments { get; set; }
    public DbSet<SchoolOwner> SchoolOwners { get; set; }

    public DbSet<SystemSetting> SystemSettings { get; set; }
    public DbSet<RegistrationAdvertisement> RegistrationAdvertisements { get; set; }
    public DbSet<StudentInterview> StudentInterviews { get; set; }
    public DbSet<DailyReport> DailyReports { get; set; }

    public DbSet<DailyReportStudent> DailyReportStudents { get; set; }
    public DbSet<Notification> Notifications { get; set; }
    public DbSet<DeviceToken> DeviceTokens { get; set; }
    public DbSet<Customer> Customers { get; set; }

    public DbSet<RegistrationAdvertisementSchoolStage> RegistrationAdvertisementSchoolStages { get; set; }





    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {


        return await base.SaveChangesAsync(cancellationToken);
    }
    protected override void OnModelCreating(ModelBuilder builder)
    {

        builder.ApplyConfigurationsFromAssembly(typeof(GradeXDbContext).Assembly);

        base.OnModelCreating(builder);

        builder.Entity<ApplicationUserRole>()
            .HasKey(ur => new { ur.UserId, ur.RoleId });

        builder.Entity<ApplicationUserRole>()
            .HasOne(ur => ur.User)
            .WithMany(u => u.UserRoles)
            .HasForeignKey(ur => ur.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<ApplicationUserRole>()
            .HasOne(ur => ur.Role)
            .WithMany(r => r.UserRoles)
            .HasForeignKey(ur => ur.RoleId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.ApplyConfiguration(new AcademicSystemConfiguration());
        builder.ApplyConfiguration(new AcademicSubSystemConfiguration());
        builder.ApplyConfiguration(new AcademicSystemCountryConfiguration());
        builder.ApplyConfiguration(new AcademicsystemSubSystemConfiguration());
        builder.ApplyConfiguration(new LKCountriesConfiguration());

    }





    public Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        return this.Database.BeginTransactionAsync(cancellationToken);
    }

    public IDbContextTransaction BeginTransaction()
    {
        return this.Database.BeginTransaction();
    }

    public bool AllMigrationsApplied()
    {
        var applied = this.GetService<IHistoryRepository>()
            .GetAppliedMigrations()
            .Select(m => m.MigrationId);

        var total = this.GetService<IMigrationsAssembly>()
            .Migrations
            .Select(m => m.Key);

        return !total.Except(applied).Any();
    }
    public void Migrate()
    {
        this.Database.Migrate();
    }
    public DbSet<T> Set<T>(IGradeXDbContext dbContext) where T : class
    {
        return (dbContext as GradeXDbContext).Set<T>();
    }
}
