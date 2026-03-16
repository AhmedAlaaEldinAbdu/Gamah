

using GradeX.Application.Features.School.TuitionFees.Dto;

namespace GradeX.Application.Features.School.TuitionFees.Queries.GetById
{
    public class GetTuitionFeesByIdHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetTuitionFeesByIdQuery, ResponseResult<TuitionFeesDto>>
    {
        public async Task<ResponseResult<TuitionFeesDto>> Handle(GetTuitionFeesByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = _unitOfWork.Repository<Domain.Entities.School.TuitionFees>()
                                            .GetAllAsTracking(x => !x.IsDeleted && x.Id == request.Id)
                                            .Select(x => new TuitionFeesDto()
                                            {
                                                Id = x.Id,
                                                SchoolBrancheId = x.SchoolBrancheId,
                                                GradeId = x.GradeId,
                                                GradeNameEn = x.Grade.NameEn ?? "",
                                                GradeNameAr = x.Grade.NameAr ?? "",
                                                TuitionAmount = x.TuitionAmount,
                                                InstallmentPlansDto = x.InstallmentPlans.Where(x=> !x.IsDeleted).Select(pl => new InstallmentPlanDto()
                                                {
                                                    id = pl.Id,
                                                    DistributionType = pl.DistributionType,
                                                    InstallmentsCount = pl.InstallmentsCount ??0,
                                                    InstallmentDto = pl.Installments.Select(ins => new InstallmentDto()
                                                    {
                                                        DueDate = ins.DueDate,
                                                        Percentage = ins.Percentage,
                                                    }).ToList()
                                                }).ToList(),
                                                PaymentMethodIds = x.TuitionFeesPaymentMethods.Where(x => !x.IsDeleted).Select(pa=> new TuitionFeesPaymentMethodDto()
                                                {
                                                    ArabicName = pa.PaymentMethod.ArabicName ??"",
                                                    EnglishName = pa.PaymentMethod.EnglishName ??"",
                                                    PaymentMethodId = pa.PaymentMethodId
                                                }).ToList(),
                                                TuitionFeesPaidServicesDto = x.PaidServices.Where(x => !x.IsDeleted).Select(ps => new TuitionFeesPaidServiceDto()
                                                {
                                                    id = ps.Id,
                                                    Amount = ps.Amount,
                                                    NameAr = ps.NameAr,
                                                    NameEn = ps.NameEn,
                                                }).ToList(),
                                                TuitionFeesServicesDto = x.Services.Where(x => !x.IsDeleted).Select(s=> new TuitionFeesServiceDto()
                                                {
                                                    NameEn = s.NameEn,
                                                    NameAr = s.NameAr,
                                                }).ToList()
                                            }).FirstOrDefault();
            if (entity == null)
                return ResponseResult<TuitionFeesDto>.Error(_localizer["NOT_FOUND"]);

            return ResponseResult<TuitionFeesDto>.Success(entity, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }
}
