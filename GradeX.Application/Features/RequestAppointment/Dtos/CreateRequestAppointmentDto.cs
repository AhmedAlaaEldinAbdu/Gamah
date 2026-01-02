
using GradeX.Domain.Entities.School;

public class CreateRequestAppointmentDto
{
    public Guid? SchoolBranchesId { get; set; }
    public Guid StudentId { get; set; }
    public Guid? ParentId { get; set; }
    public AppointmentReciver AppointmentReciver { get; set; }
    public AppointmentSender AppointmentSender { get; set; }
    public DateTime Date { get; set; }
    public string Reason { get; set; }

}


