
public class CreateTeacherAssignmentDto
{
    public Guid SchoolBranchesId { get; set; }

    public Guid TeacherId { get; set; }
    public Guid GradeId { get; set; }
    public Guid MaterialId { get; set; }

    public List<Guid> ClassroomIds { get; set; } = new();
    public List<Guid> BookIds { get; set; } = new();
}


