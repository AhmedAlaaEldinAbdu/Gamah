namespace GradeX.Application.Features.School.Contract.Dto
{
    public class UpdateSchoolContractDto
    {
        public Guid Id { get; set; }
        public Guid SchoolBranchId { get; set; }
        public Description Description { get; set; }
        public string CommercialRegister { get; set; }
        public string TaxNumber { get; set; }
        public string NationalAddress { get; set; }
        public string RepresentativeName { get; set; }
        public string RepresentativePosition { get; set; }
        public IFormFile? RepresentativeDocument { get; set; }

        public IdentityType IdentityType { get; set; }
        public string MobileNumber { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public Guid NationalityId { get; set; }
        public decimal? AdministrativeFees { get; set; }
        public decimal? ValueAddedtax { get; set; }

        public virtual ICollection<UpdateSchoolContractWithdrawalPeriodsDto> WithdrawalPeriods { get; set; } = new HashSet<UpdateSchoolContractWithdrawalPeriodsDto>();
    }
    public class UpdateSchoolContractWithdrawalPeriodsDto
    {
        public Guid Id { get; set; } 
        public Semester Semester { get; set; }
        public string WithdrawalPeriodText { get; set; }
        public decimal AdminFeeDiscountPercentage { get; set; }
        public decimal TotalFees { get; set; }
        public WithdrawalTime WithdrawalTime { get; set; }
    }
}
