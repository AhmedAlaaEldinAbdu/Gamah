
namespace GradeX.Application.Features.SchoolTask.Dtos
{
    public class StudentMaterialTasksDto
    {
        public Guid MaterialId { get; set; }
        public string MaterialName { get; set; }
        public List<GetMaterialTasksByStudentIdDto> Tasks { get; set; } = new List<GetMaterialTasksByStudentIdDto>();
    }
}
