
public class TeacherAssignmentDto
{
    public Guid? SchoolBranchesId { get; set; }
    public Guid Id { get; set; }
    public Guid TeacherId { get; set; }
    public string TeacherName { get; set; } 
    public string CountryCode { get; set; }
    public string phone { get; set; }
    public string Email { get; set; }

    public Guid GradeId { get; set; }
    public string GradeNameAR { get; set; }
    public string GradeNameEN { get; set; }
    public Guid? MaterialId { get; set; } 
    public string? MaterialNameAR { get; set; }
    public string? MaterialNameEN { get; set; }

    public List<ClassroomsDto> Classrooms { get; set; } = new List<ClassroomsDto>();
    public List<BooksDto> Books { get; set; } = new List<BooksDto>();
}


public class ClassroomsDto
{
    public Guid Id { get; set; }
    public string NameAR { get; set; }
    public string NameEN { get; set; }

}

public class BooksDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
}
