using GradeX.Domain.Entities.Parents;
using GradeX.Domain.Entities.Students;

namespace GradeX.Domain.Entities.Messages
{
    public class RequestAppointment : BaseAuditableEntity
    {
        public Guid? SchoolBranchesId { get; set; }
        public virtual SchoolBranches? SchoolBranches { get; set; }
        public Guid StudentId { get; set; }
        public virtual Student Student { get; set; }
        public Guid? ParentId { get; set; }
        public virtual Parent? Parent { get; set; }
        public AppointmentReciver AppointmentReciver { get; set; }
        public AppointmentSender AppointmentSender { get; set; }
        public DateTime Date {  get; set; }
        public string Reason { get; set; }

    }
}
