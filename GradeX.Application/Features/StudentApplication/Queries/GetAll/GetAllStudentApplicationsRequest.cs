

namespace GradeX.Application.Features.StudentApplication.Queries.GetAll
{
    public class GetAllStudentApplicationsRequest
    {
        public string? Search {  get; set; }
        public StudentApplicationStatus? Status { get; set; }

        public Guid? LKSchoolStageId { get; set; }
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
         public Guid SchoolBranchesId { get; set; }
    }
}
