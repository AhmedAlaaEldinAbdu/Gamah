
using GradeX.Domain.Enums;

public class MaterialDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string? NameEn { get; set; }
    public MaterialLevel MaterialLevel { get; set; }
    public virtual ICollection<SchoolStagesDto> SchoolStages { get; set; } = new List<SchoolStagesDto>();
}
public class SchoolStagesDto
{
    public Guid Id { set; get;}
    public string NameAr { get; set; }
    public string NameEn { get; set; }
}


