namespace GradeX.Application.Features.Education.Classroom.Dtos.Mobile
{
    public class ClassroomMobileDto
    {
        public Guid Id { get; set; }
        public Guid AcademicSystemId { get; set; }
        public string AcademicSystemName { get; set; }
        public Guid GradeId { get; set; }
        public string GradeName { get; set; }
        public string Name { get; set; }
        public string? Alias { get; set; }
        public int StudentNumber { get; set; }
        public string? Note { get; set; }
        public string? ImagePath { get; set; }
        public DateTime CreationDate { get; set; }
    }
}
