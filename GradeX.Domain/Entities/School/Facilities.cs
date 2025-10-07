namespace GradeX.Domain.Entities.School
{
    public class Facilities : BaseLookupEntity
    {
        public string Name { get; set; }
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public Guid SchoolId { get; set; }
        public virtual School School { get; set; }
    }
}
