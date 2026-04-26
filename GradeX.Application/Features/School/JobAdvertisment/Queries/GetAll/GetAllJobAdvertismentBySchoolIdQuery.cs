namespace GradeX.Application.Features.School.JobAdvertisment.Queries.GetAll
{
    public class GetAllJobAdvertismentBySchoolIdQuery : IRequest<ResponseResult<GetAllJobAdvertismentDto>>
    {
        public Guid SchoolBranchId { get; set; }
        public Guid? LKCountryId { get; set; }
        public Guid? LKSchoolStageId {  get; set; }
        public Guid? MaterialId { get; set; }
        public WorkShedule? WorkShedule { get; set; }
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? SearchName { get; set; }
        public bool? IsActive { get; set; }
    }
}
