namespace GradeX.Application.Features.School.School.Dtos
{
    public class GetSchoolByIdMobileDto
    {
        public Guid SchoolBranchId { get; set; }
        public string NameBranch { get; set; }
        public string City { get; set; }
        public string? CodeSchoolCity { get; set; }
        public string Neighborhood { get; set; }
        public string Region { get; set; }
        public string Street { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string? Address { get; set; } //Full address
        public double? DictanceKm { get; set; }
        public virtual ICollection<GetAllSchoolStageMobileDto> SchoolStages { get; set; } = new HashSet<GetAllSchoolStageMobileDto>();
        public string Email { get; set; }
        public string WebSite { get; set; }
        public string PhoneNumber { get; set; }
        public string LandlineNumber { get; set; }
        public virtual ICollection<GetAllTeacherMobileDto> Teachers { get; set; } = new HashSet<GetAllTeacherMobileDto>();
        public virtual ICollection<GetAllFacilitiesMobileDto> Facilities { get; set; } = new HashSet<GetAllFacilitiesMobileDto>();
        public virtual ICollection<GetTuitionFeesMobileDto> TuitionFees { get; set; } = new HashSet<GetTuitionFeesMobileDto>();
        public virtual ICollection<GetOfferMobileDto> Offers { get; set; } = new HashSet<GetOfferMobileDto>(); //العروض
    }
    public class GetAllSchoolStageMobileDto
    {
        public Guid LKSchoolStageId { get; set; }
        public string LKSchoolStageName { get; set; }
    }
    public class GetAllFacilitiesMobileDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
    }
    public class GetAllTeacherMobileDto
    {
        public Guid Id { get; set; }
        public string UserId { get; set; }
        public string FullName { get; set; }
        public string PictureProfilePath { get; set; }
        public virtual GetAllLkTeacherLevelMobileDto? LKTeacherLevel { get; set; }
        public virtual GetAllLKAdminstrativeMobileDto? LKAdministrativePosition { get; set; }
    }
    public class GetAllLkTeacherLevelMobileDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
    }
    public class GetAllLKAdminstrativeMobileDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
    }
    public class GetTuitionFeesMobileDto
    {
        public Guid TuitionFeesId { get; set; }
        public Guid? GradeId { get; set; }
        public string GradeName { get; set; }
        public decimal TuitionAmount { get; set; } // الرسوم الدراسية الأساسية
        public decimal DiscountValueApplied { get; set; } // قيمة الخصم المطبقة
        public decimal TuitionAmountAfterDiscount { get; set; } // السعر بعد الخصم
        public List<string> Services { get; set; } = new List<string>();
        public ICollection<GetTuitionPaidServiceMobileDto> PaidServices { get; set; }
            = new List<GetTuitionPaidServiceMobileDto>(); // الخدمات غير الشاملة
        public ICollection<GetInstallmentPlanMobileDto> InstallmentPlans { get; set; }
            = new List<GetInstallmentPlanMobileDto>(); // خطط التقسيط
        public ICollection<GetTuitionPaymentMethodMobileDto> PaymentMethods { get; set; }
            = new List<GetTuitionPaymentMethodMobileDto>(); //طرق الدفع
    }
    public class GetTuitionPaidServiceMobileDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public decimal Amount { get; set; }
    }
    public class GetInstallmentPlanMobileDto
    {
        public Guid Id { get; set; }
        public int? InstallmentsCount { get; set; } // 3 – 6 – 8
        public InstallmentDistributionType? DistributionType { get; set; }
        public ICollection<GetInstallmentMobileDto> Installments { get; set; }
            = new List<GetInstallmentMobileDto>();
    }
    public class GetInstallmentMobileDto
    {
        public DateTime DueDate { get; set; }
        public decimal Percentage { get; set; }
    }
    public class GetTuitionPaymentMethodMobileDto
    {
        public Guid PaymentMethodId { get; set; }
        public string PaymentMethodName { get; set; }
        public bool IsAvailable { get; set; }
    }
    public class GetOfferMobileDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public OfferType OfferType { get; set; }
        public decimal DiscountValue { get; set; }
        public bool IsPercentage { get; set; } // للعرض فقط
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}
