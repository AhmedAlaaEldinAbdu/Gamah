
using GradeX.Domain.Enums;

public class CreateMaterialDto
{
    public string Name { get; set; }
    public string? NameEn { get; set; }
    public Guid? SchoolBranchesId { get; set; }

    public MaterialLevel MaterialLevel { get; set; }
    public List<Guid> GradeIds { get; set; }
}


