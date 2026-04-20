

namespace GradeX.Application.Features.Education.Book.Dtos
{
    public class GetAllBooksByGradeIdDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public double Price { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
    }
}
