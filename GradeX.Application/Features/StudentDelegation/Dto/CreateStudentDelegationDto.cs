

using Microsoft.AspNetCore.Http;

namespace GradeX.Application.Features.StudentDelegation.Dto
{
    public class CreateStudentDelegationDto
    {
        public Guid StudentId { get; set; }

        // الاسم الكامل للمفوض
        public string FullName { get; set; }

        // رقم الجوال
        public string? MobileNumber { get; set; }

        // نوع المفوض (Enum)
        public DelegationPersonType PersonType { get; set; }

        // يستخدم فقط لو PersonType = Other
        public string? OtherPersonName { get; set; }

        // صورة الهوية (مسار الملف)
        public string IdentityNumber { get; set; }
        public IFormFile IdentityImagePath { get; set; }

        // ===== بيانات السائق فقط =====
        public string? CarPlateLetters { get; set; }
        public string? CarPlateNumbers { get; set; }

        // صورة رخصة القيادة
        public IFormFile? DrivingLicenseImagePath { get; set; }

        // مدة التفويض
        public DelegationDurationType DurationType { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
}
}
