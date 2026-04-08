using GradeX.Application.Features.School.TuitionFees.Dto;

namespace GradeX.Application.Features.School.TuitionFees.Queries.GetAll
{
    public class GetAllTuitionFeesHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetAllTuitionFeesQuery, ResponseResult<GetAllTuitionFeesDto>>
    {
        public async Task<ResponseResult<GetAllTuitionFeesDto>> Handle(GetAllTuitionFeesQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();
            var paymentMethod = request.Request.PaymentMethodId ?? Guid.Empty;
            var list = _unitOfWork.Repository<Domain.Entities.School.TuitionFees>()
                                            .GetAll(x => !x.IsDeleted && x.SchoolBrancheId == request.Request.SchoolBrancheId
                                            && (string.IsNullOrEmpty(request.Request.Search)
                                            || x.Grade.NameAr.Contains(request.Request.Search) || x.Grade.NameEn.Contains(request.Request.Search)
                                            )
                                            && (request.Request.PaymentMethodId == null || x.TuitionFeesPaymentMethods.Select(x => x.PaymentMethodId).ToList().Contains(paymentMethod)),
                                            request.Request.PageIndex, request.Request.PageSize, ref pagination, orderBy: x => x.Created, descending: true)
                                            .Select(x => new TuitionFeesDto()
                                            {
                                                Id = x.Id,
                                                SchoolBrancheId = x.SchoolBrancheId,
                                                GradeId = x.GradeId,
                                                GradeNameEn = x.Grade.NameEn ?? "",
                                                GradeNameAr = x.Grade.NameAr ?? "",
                                                TuitionAmount = x.TuitionAmount,
                                                InstallmentPlansDto = x.InstallmentPlans.Where(x => !x.IsDeleted).Select(pl => new InstallmentPlanDto()
                                                {
                                                    id = pl.Id,
                                                    DistributionType = pl.DistributionType,
                                                    InstallmentsCount = pl.InstallmentsCount ?? 0,
                                                    InstallmentDto = pl.Installments.Select(ins => new InstallmentDto()
                                                    {
                                                        DueDate = ins.DueDate,
                                                        Percentage = ins.Percentage,
                                                    }).ToList()
                                                }).ToList(),
                                                PaymentMethodIds = x.TuitionFeesPaymentMethods.Where(x => !x.IsDeleted).Select(pa => new TuitionFeesPaymentMethodDto()
                                                {
                                                    ArabicName = pa.PaymentMethod.ArabicName ?? "",
                                                    EnglishName = pa.PaymentMethod.EnglishName ?? "",
                                                    PaymentMethodId = pa.PaymentMethodId
                                                }).ToList(),
                                                TuitionFeesPaidServicesDto = x.PaidServices.Where(x => !x.IsDeleted).Select(ps => new TuitionFeesPaidServiceDto()
                                                {
                                                    id = ps.Id,
                                                    Amount = ps.Amount,
                                                    NameAr = ps.NameAr,
                                                    NameEn = ps.NameEn,
                                                }).ToList(),
                                                TuitionFeesServicesDto = x.Services.Where(x => !x.IsDeleted).Select(s => new TuitionFeesServiceDto()
                                                {
                                                    NameEn = s.NameEn,
                                                    NameAr = s.NameAr,
                                                }).ToList()
                                            }).ToList();
            if (!list.Any())
                return ResponseResult<GetAllTuitionFeesDto>.Error("NOT_FOUND");

            var response = new GetAllTuitionFeesDto()
            {
                TuitionFees = list,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return ResponseResult<GetAllTuitionFeesDto>.Success(response, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }
}
