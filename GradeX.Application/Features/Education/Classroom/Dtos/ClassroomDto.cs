public class ClassroomDto
{
    public Guid Id { get; set; }
    public Guid AcademicSystemId { get; set; }
    public string AcademicSystemName  { get; set; }
    public Guid GradeId { get; set; }
    public string GradeName { get; set; }
    public string Name { get; set; }
    public string? NameEn { get; set; }
    public string? Alias { get; set; }
    public string? AliasEn { get; set; }
    public int StudentPercentage { get; set; } = 0;
    public int StudentNumber { get; set; }
    public string? Note { get; set; }
    public string? NoteEn { get; set; }
    public string? ImagePath { get; set; }

    public DateTime CreationDate { get; set; }
    public decimal? Percentage { get; set; }

}


