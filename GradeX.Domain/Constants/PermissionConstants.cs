namespace GradeX.Domain.Constants;

public static class PermissionConstants
{
    public const string ForbidResult = "ForbidResult";

    // ─────────────────────────────────────────────
    // لوحة التحكم Dashboard (Category 4)
    // ─────────────────────────────────────────────
    public static class Dashboard
    {
        public const string GeneralStats = "dashboard.general_stats.view";
        public const string TransportMaps = "dashboard.transport_maps.view";
    }

    // ─────────────────────────────────────────────
    // الشؤون الأكاديمية Academic Affairs (Category 5)
    // ─────────────────────────────────────────────
    public static class Academic
    {
        public static class Stages
        {
            public const string View = "academic.stages.view";
            public const string Edit = "academic.stages.edit";
        }

        public static class Subjects
        {
            public const string View = "academic.subjects.view";
            public const string Edit = "academic.subjects.edit";
        }

        public static class Books
        {
            public const string View = "academic.books.view";
            public const string Edit = "academic.books.edit";
        }

        public static class ExamResults
        {
            public const string View = "academic.exam_results.view";
            public const string Edit = "academic.exam_results.edit";
        }
    }

    // ─────────────────────────────────────────────
    // التعليم الإلكتروني LMS (Category 6)
    // ─────────────────────────────────────────────
    public static class LMS
    {
        public const string Overview = "lms.overview.view";
        public const string LiveClasses = "lms.live_classes.view";

        public static class OnlineExams
        {
            public const string View = "lms.online_exams.view";
            public const string Edit = "lms.online_exams.edit";
        }

        public static class TrainingCourses
        {
            public const string View = "lms.training_courses.view";
            public const string Edit = "lms.training_courses.edit";
        }

        public const string QuestionBank = "lms.question_bank.view";

        public static class Assignments
        {
            public const string View = "lms.assignments.view";
            public const string Edit = "lms.assignments.edit";
        }

        public static class LessonPlans
        {
            public const string View = "lms.lesson_plans.view";
            public const string Edit = "lms.lesson_plans.edit";
        }
    }

    // ─────────────────────────────────────────────
    // التقويم Calendar (Category 7)
    // ─────────────────────────────────────────────
    public static class Calendar
    {
        public static class Academic
        {
            public const string View = "calendar.academic.view";
            public const string Edit = "calendar.academic.edit";
        }

        public static class Monthly
        {
            public const string View = "calendar.monthly.view";
            public const string Edit = "calendar.monthly.edit";
        }

        public static class Annual
        {
            public const string View = "calendar.annual.view";
            public const string Edit = "calendar.annual.edit";
        }
    }

    // ─────────────────────────────────────────────
    // الإدارة المالية Financial Management (Category 8)
    // ─────────────────────────────────────────────
    public static class Finance
    {
        public static class Transactions
        {
            public const string View = "finance.transactions.view";
            public const string Edit = "finance.transactions.edit";
        }

        public static class TuitionFees
        {
            public const string View = "finance.tuition_fees.view";
            public const string Edit = "finance.tuition_fees.edit";
        }

        public static class Invoices
        {
            public const string View = "finance.invoices.view";
            public const string Edit = "finance.invoices.edit";
        }

        public static class Clients
        {
            public const string View = "finance.clients.view";
            public const string Edit = "finance.clients.edit";
        }

        public static class Contracts
        {
            public const string View = "finance.contracts.view";
            public const string Edit = "finance.contracts.edit";
        }
    }

    // ─────────────────────────────────────────────
    // الإعدادات Settings (Category 9)
    // ─────────────────────────────────────────────
    public static class Settings
    {
        public static class SchoolData
        {
            public const string View = "settings.school_data.view";
            public const string Edit = "settings.school_data.edit";
        }

        public static class JobRoles
        {
            public const string View = "settings.job_roles.view";
            public const string Edit = "settings.job_roles.edit";
        }

        public static class PaymentChannels
        {
            public const string View = "settings.payment_channels.view";
            public const string Edit = "settings.payment_channels.edit";
        }

        public static class VacationSettings
        {
            public const string View = "settings.vacation_settings.view";
            public const string Edit = "settings.vacation_settings.edit";
        }

        public static class SiteSettings
        {
            public const string View = "settings.site_settings.view";
            public const string Edit = "settings.site_settings.edit";
        }
    }

    // ─────────────────────────────────────────────
    // إدارة الطلاب Student Management (Category 10)
    // ─────────────────────────────────────────────
    public static class Students
    {
        public static class Records
        {
            public const string View = "students.records.view";
            public const string Edit = "students.records.edit";
        }

        public static class Attendance
        {
            public const string View = "students.attendance.view";
            public const string Edit = "students.attendance.edit";
        }

        public static class Applications
        {
            public const string View = "students.applications.view";
            public const string Edit = "students.applications.edit";
        }

        public static class EnrollmentAnnouncement
        {
            public const string View = "students.enrollment_announcement.view";
            public const string Edit = "students.enrollment_announcement.edit";
        }

        public static class Interviews
        {
            public const string View = "students.interviews.view";
            public const string Edit = "students.interviews.edit";
        }
    }

    // ─────────────────────────────────────────────
    // النقل المدرسي School Transport (Category 11)
    // ─────────────────────────────────────────────
    public static class Transport
    {
        public const string Overview = "transport.overview.view";

        public static class BusesRoutes
        {
            public const string View = "transport.buses_routes.view";
            public const string Edit = "transport.buses_routes.edit";
        }

        public static class Drivers
        {
            public const string View = "transport.drivers.view";
            public const string Edit = "transport.drivers.edit";
        }
    }

    // ─────────────────────────────────────────────
    // الكادر التوظيفي Staff / HR (Category 12)
    // ─────────────────────────────────────────────
    public static class HR
    {
        public static class Employees
        {
            public const string View = "hr.employees.view";
            public const string Edit = "hr.employees.edit";
        }

        public static class JobAnnouncements
        {
            public const string View = "hr.job_announcements.view";
            public const string Edit = "hr.job_announcements.edit";
        }

        public static class Interviews
        {
            public const string View = "hr.interviews.view";
            public const string Edit = "hr.interviews.edit";
        }
    }

    // ─────────────────────────────────────────────
    // المستخدمين Users
    // ─────────────────────────────────────────────
    public static class Users
    {
        public const string View = "Users.View";
        public const string Create = "Users.Create";
        public const string Edit = "Users.Edit";
        public const string Delete = "Users.Delete";
        public const string AssignRole = "Users.AssignRole";
        public const string ViewPermissions = "Users.ViewPermissions";
    }

    // ─────────────────────────────────────────────
    // الأدوار Roles
    // ─────────────────────────────────────────────
    public static class Roles
    {
        public const string View = "Roles.View";
        public const string Create = "Roles.Create";
        public const string Edit = "Roles.Edit";
        public const string Delete = "Roles.Delete";
        public const string AssignPermission = "Roles.AssignPermission";
        public const string RemovePermission = "Roles.RemovePermission";
    }

    // ─────────────────────────────────────────────
    // الصلاحيات Permissions
    // ─────────────────────────────────────────────
    public static class PermissionsTable
    {
        public const string View = "Permissions.View";
        public const string Create = "Permissions.Create";
        public const string Edit = "Permissions.Edit";
        public const string Delete = "Permissions.Delete";
    }
}