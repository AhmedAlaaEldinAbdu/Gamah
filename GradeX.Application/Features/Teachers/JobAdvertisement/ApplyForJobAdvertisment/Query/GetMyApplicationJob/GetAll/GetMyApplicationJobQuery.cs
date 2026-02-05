namespace GradeX.Application.Features.Teachers.JobAdvertisement.ApplyForJobAdvertisment.Query.GetMyApplicationJob.GetAll
{
    public class GetMyApplicationJobQuery : IRequest<TeacherResponseResult<GetMyApplicationJobResponse>>
    {
        public string Language { get; set; } = "ar";
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public List<ApplicationStatus> ApplicationStatus { get; set; } = new List<ApplicationStatus>();
        // Date Filter
        public DateFilterType? DateFilterType { get; set; } // لو null => بدون فلترة
        public DateTime? SpecificDate { get; set; }
        public string? SchoolName { get; set; }


    }
}
