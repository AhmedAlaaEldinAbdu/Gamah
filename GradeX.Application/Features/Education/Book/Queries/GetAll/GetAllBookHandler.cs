
namespace GradeX.Application.Features.Books.Queries.GetAll
{
    public class GetAllBookHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetAllBooksQuery, ResponseResult<GetAllBookDto>>
    {public async Task<ResponseResult<GetAllBookDto>> Handle(GetAllBooksQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();

            var items = _unitOfWork.Repository<BookGrade>()
            .GetAll(
                where: b =>
                    (string.IsNullOrEmpty(request.SearchName) || b.Books.Any(x => x.Name.Contains(request.SearchName))) &&
                    (!request.GradeId.HasValue || b.GradeId == request.GradeId.Value) &&
                    (!request.SchoolBranchesId.HasValue || b.Books.Any(s => s.SchoolBranchesId == request.SchoolBranchesId.Value)) &&
                    (!request.MaterialId.HasValue || b.MaterialId == request.MaterialId.Value) &&
                    (!request.Status.HasValue ||
                        b.Books.Any(bo =>
                            (request.Status.Value == BookStatus.Available && (bo.TotalQuantity - bo.SoldQuantity) > 0) ||
                            (request.Status.Value == BookStatus.NotAvailable && (bo.TotalQuantity - bo.SoldQuantity) <= 0)
                        )
                    ),
                pageNumber: request.PageIndex,
                pageSize: request.PageSize,
                ref pagination,
                orderBy: g => g.Created,
                descending: false)

                .Select(x => new BookGradeDto
                {
                    // بيانات المرحلة والمادة
                    GradeBookId = x.Id,
                    GradeId = x.GradeId,
                    GradeNameEn = x.Grade != null ? x.Grade.NameEn : null,
                    GradeNameAr = x.Grade != null ? x.Grade.NameAr : null,
                    MaterialId = x.MaterialId,
                    MaterialName = x.Material != null ? x.Material.Name : null,
                    Number = x.Number,
                    PackageType = x.PackageType,
                    PriceView = x.priceView,
                    CreatedOn = x.Created,
                    
                    BookDtos = x.Books
                    .Where(b => string.IsNullOrEmpty(request.SearchName) || b.Name.Contains(request.SearchName))
                    .Select(b => new BookDto
                    {
                        Id = b.Id,
                        Name = b.Name,
                        Code = b.Code,
                        Price = b.Price,
                        FileName = b.FileName,
                        FilePath = b.FilePath,
                        TotalQuantity = b.TotalQuantity,
                        SoldQuantity = b.SoldQuantity,
                        RemainingQuantity = b.RemainingQuantity,
                        SchoolBranchesId=b.SchoolBranchesId,
                        Status = b.Status,
                    }).ToList()
                }).ToList();


            if (!items.Any())
                return ResponseResult<GetAllBookDto>.Error(_localizer["NOT_FOUND"]);


            var response = new GetAllBookDto
            {
                BookGradeDto = items,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return ResponseResult<GetAllBookDto>.Success(response, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }

}