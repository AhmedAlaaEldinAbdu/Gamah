namespace GradeX.Application.Features.Education.Grade.Queries.GetAllGreadeBySchoolId
{
    public class GetAllGreadeBySchoolIdDto
    {
        public List<TeacherGreadeDto> Grades { get; set; } = new List<TeacherGreadeDto>();

    }
    public class TeacherGreadeDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public List<TeacherClassDto> Classrooms { get; set; } = new List<TeacherClassDto>();
    }
    public class TeacherClassDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public List<StudentmessgeDto> Students { get; set; } = new List<StudentmessgeDto>();

    }
    public class StudentmessgeDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
    }

}
