namespace GradeX.Application.Features.Books.Queries.GetAll
{
    public class GetAllBooksQuery : IRequest<ResponseResult<GetAllBookDto>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? SearchName { get; set; }
        public Guid? MaterialId { get; set; }
        public Guid? GradeId { get; set; }
        public BookStatus? Status { get; set; }
        public Guid? SchoolBranchesId { get; set; }



    }
}