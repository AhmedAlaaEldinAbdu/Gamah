
namespace GradeX.Application.Features.School.Invoice.Query.GetItemsByStudentId
{
    public class GetItemsByStudentIdHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetItemsByStudentIdQuery, ResponseResult<GetItemsByStudentIdResponse>>
    {
        public async Task<ResponseResult<GetItemsByStudentIdResponse>> Handle(GetItemsByStudentIdQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();
            var items = _unitOfWork.Repository<Domain.Entities.Students.StudentApplication>()
                .GetAllAsTracking(x=> x.StudentId == request.Request.StudentId && x.Status == StudentApplicationStatus.Accept ,
                request.Request.PageNumber , request.Request.PageSize , ref pagination)   
                .ToList();

            var dto = new List<GetItemsByStudentIdDto>();
            foreach (var item in items)
            {
                dto.Add(new GetItemsByStudentIdDto()
                {
                    Id = item.TuitionFeesId,
                    NameAr = item.TuitionFees.Grade.NameAr,
                    NameEn = item.TuitionFees.Grade.NameEn,
                    Amount = item.TuitionFees.TuitionAmount
                });
                var paidServices = item.StudentAspplicationPaidService.Select(s=> new GetItemsByStudentIdDto()
                {
                    Id = s.Id,
                    NameEn = s.TuitionFeesPaidService.NameEn,
                    NameAr = s.TuitionFeesPaidService.NameAr,
                    Amount = s.TuitionFeesPaidService.Amount
                }).ToList();
                if(paidServices.Any())
                 dto.AddRange(paidServices);

            }

            var reposne = new GetItemsByStudentIdResponse()
            {
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize,
                Items = dto,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
            };


            return ResponseResult<GetItemsByStudentIdResponse>.Success(reposne, _localizer["RETRIVED_SUCCESSFULLY"]);



        }
    }
}
