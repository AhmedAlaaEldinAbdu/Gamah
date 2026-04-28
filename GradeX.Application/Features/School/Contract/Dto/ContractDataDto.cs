using System.Text.Json.Serialization;

namespace GradeX.Application.Features.School.Contract.Dto
{
    public class ContractDataDto
    {
        public Guid SchoolBranchId { get; set; }
        public string? LogoSchool {  get; set; }
        public string SchoolName { get; set; }
        public string Email { get; set; }
        public string? WebSite { get; set; }
        public string PhoneNumber { get; set; }
        public string LandlineNumber { get; set; }
        public DateTime? ContractDate {  get; set; }

        public string CountryCode { get; set; }
        public AppLanguage Language { get; set; }

        public string ContractNumber { get; set; }
        public string Place { get; set; }
        //public string ContractType { get; set; }
        public int Semester { get; set; }

        public Guid GradeId {  get; set; }
        public string GradeName {  get; set; }
        public string AdditionalServices { get; set; }
        public virtual ICollection<ContractDataAcademicSubSystemDto> AcademicSubSystem { get; set; } = new HashSet<ContractDataAcademicSubSystemDto>();

        public FirstPartyDataDto FirstParty { get; set; }
        public SecondPartyDataDto secondParty { get; set; }
        public SchoolStudentDataDto SchoolStudentData { get; set; }
        public FinancialDataAndPaymentMethodDto FinancialDataAndPaymentMethod { get; set; }
        public PaymentDetailsAndDueDateDto PaymentDetailsAndDueDate { get; set; }
        public SignatureDto? Signature { get; set; }
        public bool IsAlreadySigned { get; set; }

        [JsonIgnore]
        public string? QrCodeBase64 { get; set; }
        public virtual ICollection<WithdrawalPeriodDto> WithdrawalPeriods { get; set; } = new HashSet<WithdrawalPeriodDto>();
    }
    public class ContractDataAcademicSubSystemDto
    {
        public Guid AcademicSubSystemId { get; set; }
        public string AcademicSubSystemName { get; set; }
    }
    public class FirstPartyDataDto
    {
        public Description Description { get; set; } //الوصف
        public string CommercialRegister { get; set; } //السجل التجاري
        public string TaxNumber { get; set; } //الرقم الضريبي
        public string NationalAddress { get; set; } //العنوان الوطني المختصر

        public string RepresentativeName { get; set; } //اسم الممثل
        public string RepresentativePosition { get; set; } //صفة الممثل
        public string RepresentativeDocument { get; set; } //مستند الصفة

        public IdentityType IdentityType { get; set; } //نوع الهوية
        public string MobileNumber { get; set; } //رقم الهاتف
        public string? PhoneNumber { get; set; } // الجوال
        public string? Email { get; set; }

        public Guid NationalityId { get; set; }
    }
    public class SecondPartyDataDto
    {
        public Guid ParentId { get; set; }
        public string ParentName { get; set; }

        public RelationshipType? RelationshipType { get; set; }
        public string? ParentNationalId { get; set; }
        public string IdentityType { get; set; }

        public string? PhoneNumber { get; set; }
        public string? MobileNumber { get; set; }
        public string? Email { get; set; }

        public Guid LKCountryId { get; set; }
        public string LKCountryName  { get; set; }

        public Guid? NationalityId { get; set; }
        public Guid? NationalityName { get; set; }

    }
    public class SchoolStudentDataDto
    {
        public Guid StudentId {  get; set; }
        public string StudentName {  get; set; }
        public Guid GradeId {  get; set; }
        public string GradeName {  get; set; }
        public Guid ClassroomId {  get; set; }
        public string ClassroomName {  get; set; }
        public Guid? NationalityId { get; set; }
        public string? NationalityName { get; set; }
        public string? StudentNationalId { get; set; }
        public bool HasDisability { get; set; }
    }
    public class FinancialDataAndPaymentMethodDto
    {
        public Guid TuitionFeesId { get; set; }
        public decimal TuitionAmount { get; set; }
        public decimal? AdministrativeFees { get; set; }  //الرسوم الادارية
        public decimal? ValueAddedtax { get; set; } // ضريبة القيمة المضافة
        public decimal? VatAmount { get; set; }  // ← مبلغ الـ VAT بعد الحساب
        public decimal? TotalNumber { get; set; }
        public string? TotalText { get; set; }
        public Guid lKPaymentMethodId { get; set; } 
        public string lKPaymentMethodName { get; set; }
        public virtual ICollection<FinancialDataStudentPaidServiceDto> FinancialDataStudentPaidService { get; set; } = new HashSet<FinancialDataStudentPaidServiceDto>();
    }
    public class FinancialDataStudentPaidServiceDto
    {
        public Guid TuitionFeesPaidServiceId { get; set; }
        public decimal Amount { get; set; }
        public string TuitionFeesPaidServiceName { get; set; }
    }
    public class PaymentDetailsAndDueDateDto
    {
        public Guid? InstallmentPlanId { get; set; }
        public List<InstallmentItemDto> Installments { get; set; }
    }
    public class InstallmentItemDto
    {
        public DateTime DueDate { get; set; }
        public decimal Percentage { get; set; }
        public decimal Value { get; set; }
    }
    public class WithdrawalPeriodDto
    {
        public Semester Semester { get; set; } // الفصل الدراسي
        public string WithdrawalPeriodText { get; set; } //فترة العدول
        public decimal AdminFeeDiscountPercentage { get; set; } // نسبة خصم الرسوم الإدارية
        public decimal TotalFees { get; set; }// إجمالي الرسوم
        public WithdrawalTime WithdrawalTime { get; set; } //فترة العدول قبل او بعد بداية الفصل الدراسي
    }
    public class SignatureDto
    {
        public string SignerName { get; set; } = string.Empty;
        public DateTime SignedAt { get; set; }
        public bool IsSigned { get; set; }
    }
}
