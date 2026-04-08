namespace GradeX.Application.Features.Teachers.Dto
{
    public class GetTeacherProfileCompletionDto
    {
        public int CompletionPercentage { get; set; }

        public List<string> MissingSections { get; set; }
    }
}
