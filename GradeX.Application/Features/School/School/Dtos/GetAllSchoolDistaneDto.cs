namespace GradeX.Application.Features.School.School.Dtos
{
    public class GetAllSchoolDistaneDto
    {
        public bool IsFavorite { get; set; }
        public Guid? FavoriteId { get; set; }
        public Guid Id { get; set; }
        public string NameBranch { get; set; }
        public string City { get; set; }
        public string? CodeSchoolCity { get; set; }
        public string Neighborhood { get; set; }
        public string Region { get; set; }
        public string Street { get; set; }
        public bool IsAvailavleRegisteration { get; set; } = false;
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string? Address { get; set; } //Full address
        public double DistanceKm { get; set; }
        public decimal TuitionAmount { get; set; }
        public virtual ICollection<GetAllSchoolImageAttachmentsDistaneDto> SchoolImageAttachments { get; set; } = new List<GetAllSchoolImageAttachmentsDistaneDto>();
        public virtual ICollection<GetAllSchooAcademicSubSystemDto> AcademicSubSystems { get; set; } = new List<GetAllSchooAcademicSubSystemDto>();
    }
    public class GetAllSchoolImageAttachmentsDistaneDto
    {
        public Guid Id { get; set; }
        public string AttachmentFile { get; set; }
    }
    public class GetAllSchooAcademicSubSystemDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
    }
}
