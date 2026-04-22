
namespace GradeX.Application.Features.Books.Queries.GetBookGradeById
{
    public class GetAcademicSystemByIdQueryHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetBookGradeByIdQuery, ResponseResult<BookGradeDto>>
    {
        public async Task<ResponseResult<BookGradeDto>> Handle(GetBookGradeByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = await _unitOfWork.Repository<BookGrade>()
                            .GetAllAsTracking(x => x.Id == request.Id)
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
                                BookDtos = x.Books.Select(b => new BookDto
                                {
                                    Id = x.Id,
                                    Name = b.Name,
                                    Code = b.Code,
                                    Price = b.Price,
                                    FileName = b.FileName,
                                    SchoolBranchesId=b.SchoolBranchesId,
                                    FilePath = b.FilePath,
                                    TotalQuantity = b.TotalQuantity,
                                    SoldQuantity = b.SoldQuantity,
                                    RemainingQuantity = b.RemainingQuantity,
                                    Status = b.Status,
                                }).ToList()
                            })
                            .FirstOrDefaultAsync(cancellationToken);

                if (entity == null)
                    return ResponseResult<BookGradeDto>.Error(_localizer["NOT_FOUND"]);

                return ResponseResult<BookGradeDto>.Success(entity, _localizer["RETRIEVED_SUCCESSFULLY"]);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}