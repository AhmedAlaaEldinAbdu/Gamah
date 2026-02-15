namespace GradeX.Application.Features.School.School.Dtos
{
    public class GetAllSchoolDistaneDto
    {
        public Guid Id { get; set; }
        public string NameBranch { get; set; }
        public string City { get; set; }
        public string? CodeSchoolCity { get; set; }
        public string Neighborhood { get; set; }
        public string Region { get; set; }
        public string Street { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string? Address { get; set; } //Full address
        public double DistanceKm { get; set; }
        public decimal TuitionAmount { get; set; }
        public virtual ICollection<GetAllSchoolImageAttachmentsDistaneDto> SchoolImageAttachments { get; set; } = new List<GetAllSchoolImageAttachmentsDistaneDto>();
    }
    public class GetAllSchoolImageAttachmentsDistaneDto
    {
        public Guid Id { get; set; }
        public string AttachmentFile { get; set; }
    }
}
