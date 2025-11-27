
using GradeX.Domain.Enums;

public class CreateMaterialDto
{
    public string Name { get; set; }
    public string? NameEn { get; set; }

    public MaterialLevel MaterialLevel { get; set; }
    public List<Guid> lKSchoolStageIds { get; set; }
}


