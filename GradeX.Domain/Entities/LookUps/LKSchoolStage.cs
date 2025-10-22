namespace GradeX.Domain.Entities.LookUps
{
    public class LKSchoolStage : BaseLookupEntity
    {
        public bool IsSeed { get; set; }
        public virtual ICollection<SchoolStage> SchoolStages { get; set; } = new HashSet<SchoolStage>();
    }
}
