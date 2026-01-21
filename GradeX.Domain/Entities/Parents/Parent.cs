using GradeX.Domain.Entities.Messages;
using GradeX.Domain.Entities.Students;
using GradeX.Domain.Entities.UserManagement;

namespace GradeX.Domain.Entities.Parents
{
    public class Parent : BaseAuditableEntity
    {
        public string UserId { get; set;}
        public virtual ApplicationUser User { get; set;}    
        public RelationshipType? RelationshipType { get; set;}
        public string? PictureProfilePath { get; set; }
        public string? EducationalCustodyPath { get; set; }
        public virtual ICollection<Student> Students { get; set; } = new HashSet<Student>();
        public virtual ICollection<RequestAppointment> RequestAppointments { get; set; } = new HashSet<RequestAppointment>();




    }
}
