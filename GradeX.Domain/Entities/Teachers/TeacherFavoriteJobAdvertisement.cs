namespace GradeX.Domain.Entities.Teachers
{
    public class TeacherFavoriteJobAdvertisement : BaseAuditableEntity
    {
        public Guid TeacherId { get; set; }
        public virtual Teacher Teacher { get; set; }

        public Guid JobAdvertisementId { get; set; }
        public virtual JobAdvertisement JobAdvertisement { get; set; }
    }
}
