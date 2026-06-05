namespace GradeX.Domain.Enums;

public enum PermissionScope
{
    System = 1,   // platform-level: SchoolManagement, Billing, GlobalSettings
    School = 2    // tenant-level: Students, Teachers, Classes, Reports
}

public enum RoleScope
{
    System = 1,
    School = 2
}
public enum Platform
{
    Android = 1,
    iOS = 2,
    Web = 3
}
public enum NotificationTypes
{
    Read = 1,
    Unread = 2,
    All = 3
}
public enum CustomerType
{
    Company = 1,
    Institution = 2,
    Individual = 3
}
public enum NotificationSources
{
    // System & Security
    System = 1,

    Security = 2,

    // Academic
    Course = 3,

    Assessment = 4,
    Feedback = 5,

    // Financial
    Payment = 6,

    Subscription = 7,

    // Others
    Family = 8,

    ContactUs = 9,
    SessionReminder = 10,
    AssessmentReminder = 11,
    PlanScheduleRequest = 12,
}
public enum DateFilterType
{
    Today = 1,
    ThisWeek = 2,
    ThisMonth = 3,
    SpecificDate = 4
}
public enum AppointmentSender
{
    Parent = 1,
    Schcool = 2
}
public enum AppointmentReciver
{
    Parent = 1,
    Schcool = 2
}
public enum RegistrationAdvertisementStatus
{
    Valid = 1,
    cancelled = 2,
}
public enum LeaveCategory
{
    Static = 1,
    Official = 2
}
public enum MonthlyCalendarDuration

{
    Day = 1,
    SpecificTime = 2
}
public enum InterViewType
{
    online = 1,
    offline = 2
}

public enum PermissionType
{
    Users = 1,
    Roles = 2,
    Permissions = 3,
    Dashboard=4,
    AcademicAffairs=5,
    LMS=6,
    Calendar=7,
    FinancialManagement=8,
    Settings=9,
    StudentMangment=10,
    SchoolTransportation=11,
    Staff=12
}

public enum AppLanguage
{
    English = 1,
    Arabic = 2
}
public enum UserType
{
    Admin = 1,
    Teacher = 2,
    Parent = 3,
    SchoolAdmin=4,
    SchoolOwner = 5,

}
public enum NoteType
{
    Behavioral = 1, // سلوكيًا
    Academic = 2,   // أكاديميًا
    Medical = 3     // صحيًا
}

public enum QualificationType
{
    Administrative = 1, // إداري
    Teaching = 2        // تعليمي
}

public enum NoticePeriod
{
    Immediately = 1,
    DeterminDate = 2
}
public enum Nationality
{
    All = 1,
    DeterminNationality = 2
}
public enum Salary
{
    Later = 1,
    Approximate = 2
}
public enum QualificationStudyType
{
    Academic = 1,     // أكاديمي
    Professional = 2  // مهني
}

public enum TeacherGender
{
    Male = 1,
    Female = 2,
    Both = 3
}
public enum SocialStatus
{
    Single = 1,        // أعزب / آنسة
    Married = 2,       // متزوج / متزوجة
    Divorced = 3,      // مطلق / مطلقة
    Widowed = 4        // أرمل / أرملة
}
public enum WorkShedule
{
    FullTime = 1,
    BartTime = 2,
    Both = 3,
}

//public enum AcademicSystemType
//{
//    National = 1, 
//    International = 2 
//}

public enum SchoolStatus
{
    Accept = 1, //مقبول
    Reject = 2, //مرفوض
    Pending = 3, //قيد المراجعة
    Deleted = 4, //محذوف
}
public enum SchoolGender
{
    Boys = 1,
    Girls = 2,
    Mixed = 3
}
public enum MaterialLevel
{
    Easy = 1,
    Medium = 2,
    Hard = 3
}
public enum BookStatus
{
    Available = 1,     // متوفر
    NotAvailable = 2   // غير متوفر
}
public enum PackageType
{
    Single = 1,   // فردي
    Group = 2     // مجموعة
}
public enum PriceView
{
    Single = 1,   // فردي
    Group = 2     // مجموعة
}
public enum RelationshipType
{
    Father = 1,            // الأب
    Mother = 2,            // الأم
    Brother = 3,           // الأخ
    Sister = 4,            // الأخت
    GrandFather = 5,       // الجد
    GrandMother = 6,      // الجدة
    UncleFromFather = 7,  // العم
    UncleFromMother = 8,  // الخال
    AuntFromFather = 9,   // العمة
    AuntFromMother = 10,   // الخالة

}
public enum Days
{
    Sunday = 1,
    Monday = 2,
    Tuesday = 3,
    Wednesday = 4,
    Thursday = 5,
    Friday = 6,
    Saturday = 7
}

public enum IdentityType
{
    National = 1,      // هوية وطنية
    ResidenceID = 2    //اقامة
}

public enum TransferDuration
{
    TwoWeeks = 1,
}

public enum ApplicationStatus
{
    Accept = 1, //مقبول
    Reject = 2, //مرفوض
    Pending = 3, //قيد المراجعة
    Cancelled = 4, //تم الالغاء
    Archived = 5, //مؤرشف
    InterviewScheduled = 6 // تم تحديد مقابلة
}

public enum AttendanceStatus
{
    Present = 1, // حاضر
    Absent, // غائب
    Late, // متأخر 
    EarlyLeave // خارج مبكر
}

public enum InstallmentDistributionType
{
    Equal = 1,       // كل الدفعات متساوية
    Percentage = 2   // لكل دفعة نسبة مختلفة
}

public enum OfferType
{
    Amount = 1,      // قيمة ثابتة
    Percentage = 2  // نسبة
}
public enum StudentApplicationStatus
{
    Accept = 1, //مقبول
    Reject = 2, //مرفوض
    Pending = 3, //قيد المراجعة
    EditRequest= 4,
    Edited= 5,
    InterviewScheduled = 6 // تم تحديد مقابلة

}
public enum TimePeriodScope
{
    FixedForAllYear = 1,   // ثابت طوال العام الدراسي
    SpecificDays = 2       // أيام محددة
}
public enum TaskType
{
    HomeWork = 1,        // واجب
    Training = 2,        // تدريب
    Dictation = 3,       // إملاء
    Quiz = 4,            // اختبار كويز
    MonthlyExam = 5,     // اختبار شهري
    MidTermExam = 6      // اختبار ميدتريم
}
public enum AssignmentType
{
    AllStudents = 1,     // لكل الطلاب
    SelectedStudents = 2 // طلاب محددين
}
public enum   SendType
{
    SelectedStudents = 1,
    AllClassroomStudents = 2,
    School = 3
}
public enum SubmissionStatus
{
    NotSubmitted = 1,      // لم يتم التسليم
    Submitted = 2,         // تم التسليم
    Corrected = 3,         // تم التصحيح
    CorrectionPending = 4  // لم يتم إتاحة التصحيح (أو لم يبدأ بعد)
}
public enum CorrectionType
{
    Score = 1,      // بالدرجات
    Evaluation = 2  // بالتقدير
}
public enum EvaluationGrade
{
    Excellent = 1,  // ممتاز
    VeryGood = 2,   // جيد جدًا
    Good = 3,       // جيد
    Acceptable = 4,// مقبول
    Weak = 5        // ضعيف
}
public enum Status
{
    // Success Codes
    Success = 200,
    ProcessedSuccess = 0,
    EmailSended = 11,

    // Client Error Codes (4xx)
    BadRequest = 400,
    NotFound = 404,
    InvalidUserInput = 422,
    Unauthorized = 401,
    Forbidden = 403,
    Existing = 711,
    Duplicate = 16,
    CannotDelete = 27,
    InvalidQuantity = 14,
    InvalidExportType = 15,
    InvalidOldPassword = 28,
    YouAreNotAuthorized = 100,
    YouAreNotAuthorizedToAccessThisResource = 101,

    // Authentication Errors
    UsernamePasswordIncorrect = 709,
    InvalidStatusCode = 710,
    TokenExpired = 102,
    TokenExpireFailure = 4,
    UserNotAuthorizeFailure = 3,

    // User Registration Errors
    UserNotRegistered = 1,
    UserAlreadyRegistered = 2,
    RoleAlreadyRegistered = 6,
    NameExists = 7,
    CompanyAlreadyRegistered = 8,

    // Specific User-Related Errors
    EmailExists = 704,
    MobileNumberExists = 706,
    UserNameExists = 707,
    PhoneNotExists = 10,
    NoAccountsRegistered = 12,
    AccountNotConfirmed = 13,
    UserCannotBeDeleted = 31,
    UserIsBlocked = 708,

    // General Errors
    InternalServerError = 500,
    Exception = 705,
    DataNotFound = 5,
    GeneralError = 99,
    InvalidUsernameOrPassword = 9,
}

public enum OfferApplyOn
{
    ApplicationFees = 1,
    TuitionFees = 2,
    Both = 3
}


public enum OfferField
{
    // ===============================
    // 🎓 الطالب / الملف الدراسي
    // ===============================

    StudentId = 1,
    GradeId = 2,
    StageId = 3,          // ابتدائي / إعدادي / ثانوي
    ClassroomId = 4,      // الفصل

    IsNewStudent = 10,
    HasSibling = 11,
    SiblingsCount = 12,

    Gender = 13,
    NationalityId = 14,
    BirthYear = 15,       // مواليد سنة معينة



    // ===============================
    // 💰 المصروفات / الرسوم
    // ===============================

    TuitionAmount = 50,
    ApplicationFeesAmount = 51,
    RemainingAmount = 52,

    InstallmentsCount = 53,
    IsInstallment = 54,

    PaidAmount = 55,

    // ===============================
    // 🧾 الخدمات
    // ===============================

    PaidServiceId = 73,

    // ===============================
    // 💳 الدفع
    // ===============================

    PaymentMethodId = 90,        // كاش / فيزا / تحويل
    PaymentMethodType = 91,      // Cash / Card / Bank (لو عندك enum)
    PaymentDate = 92,
    DueDate = 93,

    IsFullPayment = 94,          // دفع كامل
    IsEarlyPayment = 95,         // دفع قبل ميعاد معين

    AlwaysTrue = 200             // عرض عام بدون شروط
}


public enum OfferOperator
{
    Equals = 1,
    NotEquals = 2,

    GreaterThan = 3,
    GreaterThanOrEqual = 4,
    LessThan = 5,
    LessThanOrEqual = 6,

    In = 7,        // "guid1,guid2"
    NotIn = 8,

    Between = 9    // "min|max" (للأرقام)
}

public enum DelegationPersonType
{
    Father = 1,        // والد
    Mother = 2,        // والدة
    Driver = 3,        // سائق
    BuildingGuard = 4,// حارس العقار
    Nanny = 5,         // مربية
    Other = 6          // أخرى
}

public enum DelegationDurationType
{
    Permanent = 1,   // دائم
    Temporary = 2   // مؤقت
}
public enum UniversityType
{
    Public = 1,   // حكومي
    Private = 2,  // خاص
    National = 3 // اهلية
}

public enum RequestStatus
{
    Pending = 1,
    Approved = 2,
    Rejected = 3
}

public enum EvaluationLevel
{
    Excellent = 5,      // ممتاز
    VeryGood = 4,       // جيد جدا
    Good = 3,           // جيد
    Acceptable = 2,     // مقبول
    Weak = 1,           // ضعيف
    Unsatisfactory = 0  // غير مرضي
}
public enum RegistrationAnouncementStatus
{
    Valid = 1, //ساري 
    Finished = 2, // منتهي
}
public enum InvoicePaymentType
{
    Cash = 1,
    Installment = 2
}
public enum InvoiceStatus
{
    Draft = 1 ,
    Paid =2,
    Cancelled=3
}
public enum WithdrawalTime
{
    BeforeSemesterStart,
    AfterSemesterStart
}
public enum Description
{
    Company = 1,
    Establishment = 2
}
public enum Semester
{
    FirstSemester = 1,
    SecondSemester = 2
}
public enum TrainingCourseStatus
{
    Draft = 1,
    Published = 2,
    Finished = 3,
    Cancelled = 4
}
public enum LectureSourceType
{
    Manual = 1,
    Platform = 2
}