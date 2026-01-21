namespace GradeX.Application.Features.Teachers.Query.GetAllJobAdvertismentByDistance
{
    public class GetAllJobAdvertismentByDistanceResponse : PaginationResultDto
    {
        public List<GetAllJobAdvertismentByDistanceDto> Schools { get; set; } = new List<GetAllJobAdvertismentByDistanceDto>();
    }
}
