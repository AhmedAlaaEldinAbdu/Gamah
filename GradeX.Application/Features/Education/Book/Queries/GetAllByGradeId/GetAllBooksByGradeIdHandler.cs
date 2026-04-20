

using GradeX.Application.Features.Education.Book.Dtos;

namespace GradeX.Application.Features.Education.Book.Queries.GetAllByGradeId
{
    public class GetAllBooksByGradeIdHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetAllBooksByGradeIdQuery, TeacherResponseResult<GetAllBooksByGradeIdResponse>>
    {
        public async Task<TeacherResponseResult<GetAllBooksByGradeIdResponse>> Handle(GetAllBooksByGradeIdQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();

            var list = await _unitOfWork.Repository<Domain.Entities.Books.Book>()
                            .GetAllAsTracking(x =>
                            (x.BookGrade.GradeId== request.Request.GradeId)
                            &&(request.Request.ClassroomId == null || x.BookGrade.Grade.Classrooms.Any(x=> x.Id == request.Request.ClassroomId))
                           ,request.Request.PageIndex ,request.Request.PageSize , ref pagination )
                            .Select(b => new GetAllBooksByGradeIdDto
                            {
                                Id = b.Id,
                                Name = b.Name,
                                Code = b.Code,
                                Price = b.Price,
                                FileName = b.FileName,
                                FilePath = b.FilePath,
                                
                            })
                            .ToListAsync(cancellationToken);
            var response = new GetAllBooksByGradeIdResponse()
            {
                Books = list,
                TotalItems = pagination.TotalItems,
                TotalPages  = pagination.TotalPages,
                PageSize= pagination.PageSize,
                PageIndex= pagination.PageIndex,
            };

            return TeacherResponseResult<GetAllBooksByGradeIdResponse>.Success(response, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }
}
