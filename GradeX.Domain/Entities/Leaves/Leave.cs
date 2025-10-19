namespace GradeX.Domain.Entities.Leaves
{
    public class Leave : BaseAuditableEntity
    {
        public DateTime StartDate { get; set; } 
        public DateTime EndDate { get; set; } 
        public LeaveCategory LeaveCategory { get; set; } 
        public string? Reason { get; set; }
        public string? FileName { get; set; }
        public string? FilePath { get; set; }
        public Guid LKCountryId { get; set; }
        public virtual LookUps.LKCountries LKCountry { get; set; }

    }
}
