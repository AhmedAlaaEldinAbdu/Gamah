

using GradeX.Application.Features.School.TuitionFees.Dto;
using NPOI.OpenXmlFormats.Dml.Diagram;

namespace GradeX.Application.Features.School.TuitionFees.Queries.GetByGradeId
{
    public class GetTuitionFeesByGradeIdHandler(IUnitOfWork _unitOfWork) : IRequestHandler<GetTuitionFeesByGradeIdQuery, ResponseResult<GetTuitionFeesByGradeIdDto>>
    {
        public async Task<ResponseResult<GetTuitionFeesByGradeIdDto>> Handle(GetTuitionFeesByGradeIdQuery request, CancellationToken cancellationToken)
        {
            var lang = request.Language?.ToLower() ?? "ar";
            var date = DateTime.Now;
            var entity = _unitOfWork.Repository<Domain.Entities.School.TuitionFees>()
                                            .GetAllAsTracking(x => !x.IsDeleted && x.SchoolBrancheId == request.SchoolBrancheId 
                                            && x.GradeId == request.GradeId 
                                            &&(string.IsNullOrEmpty(request.search ) || lang == "en" ? x.Grade.NameEn.Contains(request.search) : x.Grade.NameAr.Contains(request.search))
                                            )
                                            .Select(x => new GetTuitionFeesByGradeIdDto()
                                            {
                                                Id = x.Id,
                                                SchoolBrancheId = x.SchoolBrancheId,
                                                GradeId = x.GradeId,
                                                GradeName  = lang == "en" ? x.Grade.NameEn ??"": x.Grade.NameAr ??"",                                              
                                                TuitionAmount = x.TuitionAmount,
                                                InstallmentPlansDto = x.InstallmentPlans.Select(pl => new InstallmentPlanDto()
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
                                                PaymentMethodIds = x.TuitionFeesPaymentMethods.Select(pa => new PaymentMethodByGradeIdDto()
                                                {
                                                    Name = lang =="en" ? pa.PaymentMethod.EnglishName ?? "" : pa.PaymentMethod.ArabicName ??"",
                                                   
                                                    PaymentMethodId = pa.PaymentMethodId
                                                }).ToList(),
                                                TuitionFeesPaidServicesDto = x.PaidServices.Select(ps => new TuitionFeesServiceByGradeIdDto()
                                                {
                                                    Id = ps.Id,
                                                    Amount = ps.Amount,
                                                    Name = lang == "en" ? ps.NameEn ??"" : ps.NameAr ??"",
                                                    
                                                }).ToList(),
                                                TuitionFeesServicesDto = x.Services.Select(s => new TuitionFeesServiceByGradeIdDto()
                                                {
                                                    Name = lang == "en" ? s.NameEn ?? "" : s.NameAr ?? "",
                                                }).ToList() ,
                                                Offers = x.SchoolBranches.Offers.Where(of => of.IsActive && of.EndDate <= date && of.StartDate >= date).Select(f=> new TuitionFeesOfferDto()
                                                {
                                                    Id = f.Id,
                                                    Name = lang == "en" ? f.NameEn ??""  : f.NameAr ??"",
                                                    EndDate = f.EndDate,
                                                    StartDate = f.StartDate,
                                                    Amount = f.Amount,
                                                    IsActive = f.IsActive,
                                                    OfferType = f.OfferType,
                                                    Percentage = f.Percentage,
                                                    
                                                }).ToList()
                                            }).FirstOrDefault();
            if (entity == null)
                return ResponseResult<GetTuitionFeesByGradeIdDto>.Error("NOT_FOUND");

            return ResponseResult<GetTuitionFeesByGradeIdDto>.Success(entity, "RETRIEVED_SUCCESSFULLY");
        }
    
    }
}
