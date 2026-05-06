using GradeX.Domain.Entities.School.Contracts;

namespace GradeX.Domain.Entities.Parents
{
    public class Parent : BaseAuditableEntity
    {
        public string UserId { get; set; }
        public virtual ApplicationUser User { get; set; }
        public RelationshipType? RelationshipType { get; set; }
        public string? PictureProfilePath { get; set; }
        public string? EducationalCustodyPath { get; set; }
        public virtual ICollection<Student> Students { get; set; } = new HashSet<Student>();
        public virtual ICollection<RequestAppointment> RequestAppointments { get; set; } = new HashSet<RequestAppointment>();

        public virtual ICollection<ParentFavoriteSchool> ParentFavoriteSchools { get; set; } = new HashSet<ParentFavoriteSchool>(); //المدارس المفضلة

        public virtual ICollection<SchoolContract> SchoolContracts { get; set; } = new HashSet<SchoolContract>(); //العقد

        public Guid? NationalityId { get; set; }
        public virtual LKCountries? Nationality { get; set; }
        public IdentityType? IdentityType { get; set; } //نوع الهوية

        public string? PostalCode  { get; set; } //الرمز البريدي
        public string? ElectronicSignature { get; set; } //الإمضاء الإلكتروني
        public virtual ICollection<ParentContract> ParentContracts { get; set; } = new HashSet<ParentContract>();
    }
}
