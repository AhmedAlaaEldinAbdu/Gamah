
using GradeX.Application.Features.SchoolTask.Dtos;

namespace GradeX.Application.Features.SchoolTask.Queries.GetByStudentId
{
    public class GetMaterialTasksByStudentIdResponse 
    {
        public List<StudentMaterialTasksDto> Materials { get; set; } = new List<StudentMaterialTasksDto>();
    }
}
