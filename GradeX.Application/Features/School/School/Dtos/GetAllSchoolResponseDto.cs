namespace GradeX.Application.Features.School.School.Dtos
{
    public class GetAllSchoolResponseDto
    {
        public List<Dtos.GetAllSchoolDto> Items { get; set; } = new();
        public int TotalItems { get; set; }
        public int TotalPages { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
    }
}
