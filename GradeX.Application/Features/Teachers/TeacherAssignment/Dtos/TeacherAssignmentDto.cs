
public class TeacherAssignmentDto
{

    public Guid Id { get; set; }
    public Guid TeacherId { get; set; }
    public string TeacherName { get; set; } 
    public Guid GradeId { get; set; }
    public string GradeName { get; set; }

    public Guid? MaterialId { get; set; } 
    public string? MaterialName { get; set; }

    public List<ClassroomsDto> Classrooms { get; set; } = new List<ClassroomsDto>();
    public List<BooksDto> Books { get; set; } = new List<BooksDto>();
}


public class ClassroomsDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
}

public class BooksDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
}
