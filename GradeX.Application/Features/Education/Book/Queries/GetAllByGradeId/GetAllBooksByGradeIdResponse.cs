

using GradeX.Application.Features.Education.Book.Dtos;

namespace GradeX.Application.Features.Education.Book.Queries.GetAllByGradeId
{
    public class GetAllBooksByGradeIdResponse : PaginationResultDto
    {
        public List<GetAllBooksByGradeIdDto> Books {  get; set; }= new List<GetAllBooksByGradeIdDto>();
    }
}
