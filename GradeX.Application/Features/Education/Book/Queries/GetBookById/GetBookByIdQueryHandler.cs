namespace GradeX.Application.Features.Education.Book.Queries.GetBookById
{
    public class GetBookByIdQueryHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetBookByIdQuery, ResponseResult<BookDto>>
    {
        public async Task<ResponseResult<BookDto>> Handle(GetBookByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = await _unitOfWork.Repository<Domain.Entities.Books.Book>()
                            .GetAllAsTracking(x => x.Id == request.Id)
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
                                Status = b.Status
                            })
                            .FirstOrDefaultAsync(cancellationToken);

                if (entity == null)
                    return ResponseResult<BookDto>.Error(_localizer["NOT_FOUND"]);

                return ResponseResult<BookDto>.Success(entity, _localizer["RETRIEVED_SUCCESSFULLY"]);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
