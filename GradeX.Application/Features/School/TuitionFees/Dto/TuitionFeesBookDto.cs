
namespace GradeX.Application.Features.School.TuitionFees.Dto
{
    public class TuitionFeesBookDto
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public double Price { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public BookStatus? Status { get; set; }
    }
}
