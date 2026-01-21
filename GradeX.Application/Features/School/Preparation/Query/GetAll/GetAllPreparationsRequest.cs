

namespace GradeX.Application.Features.School.Preparation.Query.GetAll
{
    public class GetAllPreparationsRequest
    {
        public int PageSize { get; set; }
        public int PageIndex { get; set; }
        public string? Search {  get; set; }
        public Guid? LKSchoolStageId { get; set; }
        public Guid? ClassRoomId { get; set; }
        public DateTime? Date { get; set; }

    }
}
