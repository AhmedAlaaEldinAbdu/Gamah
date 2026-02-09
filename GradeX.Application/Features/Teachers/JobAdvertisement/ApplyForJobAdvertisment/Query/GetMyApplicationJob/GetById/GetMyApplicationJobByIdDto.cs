namespace GradeX.Application.Features.Teachers.JobAdvertisement.ApplyForJobAdvertisment.Query.GetMyApplicationJob.GetById
{
    public class GetMyApplicationJobByIdDto
    {
        public Guid Id { get; set; }
        public Guid SchoolBranchId { get; set; }
        public string SchoolName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string City { get; set; }
        public string Neighborhood { get; set; }
        public string Region { get; set; }
        public string Street { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string? Address { get; set; } //Full address
        public Guid JobAdvertisementId { get; set; }
        public ApplicationStatus ApplicationStatus { get; set; }
        public Guid InterviewId { get; set; }
        // التاريخ
        public DateTime InterviewDate { get; set; }
        // الوقت
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public Salary Salary { get; set; }
        public int? MinimumSalary { get; set; }
        public int? MaximumSalary { get; set; }
        public int YearsExperience { get; set; }
        public WorkShedule WorkShedule { get; set; } //نوع الدوام
        public ICollection<GetMyApplicationJobByIdMaterialByDistanceDto> JobAdvertismentMaterialDto { get; set; } = new List<GetMyApplicationJobByIdMaterialByDistanceDto>();
        public ICollection<GetMyApplicationJobByIdSchoolStageByDistanceDto> JobAdvertisementSchoolStageDto { get; set; } = new List<GetMyApplicationJobByIdSchoolStageByDistanceDto>();
    }
    public class GetMyApplicationJobByIdMaterialByDistanceDto
    {
        public Guid MaterialId { get; set; }
        public string MaterialName { get; set; }
    }
    public class GetMyApplicationJobByIdSchoolStageByDistanceDto
    {
        public Guid LKSchoolStageId { get; set; }
        public string LKSchoolStageName { get; set; }
    }
}
