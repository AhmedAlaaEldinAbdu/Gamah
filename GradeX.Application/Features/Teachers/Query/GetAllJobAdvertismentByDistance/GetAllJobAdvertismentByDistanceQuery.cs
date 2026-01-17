namespace GradeX.Application.Features.Teachers.Query.GetAllJobAdvertismentByDistance
{
    public class GetAllJobAdvertismentByDistanceQuery : IRequest<TeacherResponseResult<GetAllJobAdvertismentByDistanceResponse>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string? Address { get; set; }
        public bool IsNearset { get; set; } = true;
        public string? SearchName { get; set; }
        public string Language { get; set; } = "ar";
    }
}
