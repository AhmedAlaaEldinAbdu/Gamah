
namespace GradeX.Application.Features.StudentApplications.Queries.GetMyStudentApplications
{
    public class GetMyStudentApplicationsRequest
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public StudentApplicationStatus? Status { get; set; }
         
        public DateFilterType? DateFilterType { get; set; }
        public DateTime? CustomDate { get; set; }

    }

  
}
