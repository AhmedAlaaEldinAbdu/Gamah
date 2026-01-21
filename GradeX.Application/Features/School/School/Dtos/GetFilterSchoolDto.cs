namespace GradeX.Application.Features.School.School.Dtos
{
    public class GetFilterSchoolDto
    {
        public Guid SchoolId { get; set; }
        public string SchoolName { get; set; }
        public List<FilterGradeDto> Grades { get; set; } =new List<FilterGradeDto>();

    }
    public class FilterGradeDto
    {
        public Guid GradeId { get; set; }
        public string GradeName { get; set; }
        public List<FilterClassDto> Classrooms { get; set; } = new List<FilterClassDto>();

    }
    public class FilterClassDto
    {
        public Guid ClassId { get; set; }
        public string ClassName { get; set; }
    }

}
