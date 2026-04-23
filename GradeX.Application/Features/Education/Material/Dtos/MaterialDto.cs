
using GradeX.Domain.Enums;

public class MaterialDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string? NameEn { get; set; }
    public Guid? SchoolBranchesId { get; set; }

    public MaterialLevel MaterialLevel { get; set; }
    public virtual ICollection<SchoolGradesDto> SchoolGrades { get; set; } = new List<SchoolGradesDto>();
}
public class SchoolGradesDto
{
    public Guid? Id { set; get;}
    public Guid? GradeId { set; get; }
    public string? NameAr { get; set; }
    public string? NameEn { get; set; }
}


