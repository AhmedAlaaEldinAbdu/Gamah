
public class RequestAppointmentDto
{
    public Guid Id { get; set; }
    public Guid? SchoolBranchesId { get; set; }
    public Guid StudentId { get; set; }
    public string StudentName { get; set; }
    public Guid? ParentId { get; set; }
    public string ParentName { get; set; }

    public AppointmentReciver AppointmentReciver { get; set; }
    public AppointmentSender AppointmentSender { get; set; }
    public DateTime Date { get; set; }
    public string Reason { get; set; }

}


