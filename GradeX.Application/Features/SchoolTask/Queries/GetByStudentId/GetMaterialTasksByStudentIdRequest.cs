

namespace GradeX.Application.Features.SchoolTask.Queries.GetByStudentId
{
    public class GetMaterialTasksByStudentIdRequest
    {
        public Guid StudentId { get; set; }
        public DateTime TaskDate { get; set; }
        public string Language { get; set; } = "ar";
    }
}
