namespace GradeX.Application.Features.Teachers.JobAdvertisement.Query.GetAllJobAdvertismentByDistance
{
    public class GetAllJobAdvertismentByDistanceQuery : IRequest<TeacherResponseResult<GetAllJobAdvertismentByDistanceResponse>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public bool? IsFavorite { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string? Address { get; set; }
        public bool IsNearset { get; set; } = true;
        public string? SearchName { get; set; }
        public string Language { get; set; } = "ar";
        public Guid? MateralId { get; set; }
        public Guid? NationalityId { get; set; }
        public QualificationType? QualificationType { get; set; }
        public TeacherGender? Gender { get; set; }
        public List<Guid> SubAcadmicSystemIds { get; set; } = new List<Guid>();
        public List<Guid> SchoolStageIds { get; set; } = new List<Guid>();
        public SchoolGender? SchoolGender { get; set; }
        public int? MinExperience { get; set; }
        public int? MaxExperience { get; set; }
        public bool IsLatestDate { get; set; }

    }
}
