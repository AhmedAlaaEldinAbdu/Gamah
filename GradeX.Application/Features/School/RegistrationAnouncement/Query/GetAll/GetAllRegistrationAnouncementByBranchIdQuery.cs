namespace GradeX.Application.Features.School.RegistrationAnouncement.Query.GetAll
{
    public class GetAllRegistrationAnouncementByBranchIdQuery
    : IRequest<ResponseResult<GetAllRegistrationAnouncementDto>>
    {
        public Guid SchoolBranchId { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public RegistrationAnouncementStatus? Status { get; set; }

        public string? GradeName { get; set; }

        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
