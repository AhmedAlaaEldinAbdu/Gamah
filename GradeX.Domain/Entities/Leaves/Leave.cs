namespace GradeX.Domain.Entities.Leaves
{
    public class Leave : BaseAuditableEntity
    {
        public DateTime StartDate { get; set; } 
        public DateTime EndDate { get; set; } 
        public LeaveCategory LeaveCategory { get; set; } 
        public string? ReasonAr { get; set; }
        public string? ReasonEN { get; set; }
        public Days? Day { get; set; }
        public string? FileName { get; set; }
        public string? FilePath { get; set; }
        public Guid LKCountryId { get; set; }
        public virtual LookUps.LKCountries LKCountry { get; set; }

    }
}
