using GradeX.Application.Features.School.TuitionFees.Dto;
using GradeX.Application.Offers;

namespace GradeX.Application.Features.School.TuitionFees.Queries.GetGradesWithTuitionFeesByBranchId
{
    public class GetGradesWithTuitionFeesByBranchIdHandler(
        IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer, ICurrentLanguage _currentLanguage)
        : IRequestHandler<GetGradesWithTuitionFeesByBranchIdQuery, ResponseResult<GetGradesWithTuitionFeesByBranchIdResponse>>
    {
        public async Task<ResponseResult<GetGradesWithTuitionFeesByBranchIdResponse>> Handle(GetGradesWithTuitionFeesByBranchIdQuery request, CancellationToken cancellationToken)
        {
            var lang = _currentLanguage.Language;
            var now = DateTime.Now;
            var search = request.Dto.Search?.Trim();

            var tuitionFeesQuery = _unitOfWork
            .Repository<Domain.Entities.School.TuitionFees>()
            .GetAllAsTracking(x =>
                !x.IsDeleted &&
                x.SchoolBrancheId == request.Dto.SchoolBrancheId &&
                (string.IsNullOrEmpty(search) ||
                (lang == AppLanguage.Arabic
                    ? (x.Grade.NameAr ?? "").Contains(search)
                    : (x.Grade.NameEn ?? "").Contains(search)
                )
            )
            );

            var tuitionFeesList = await tuitionFeesQuery
                .Select(x => new GetTuitionFeesByGradeIdDto
                {
                    Id = x.Id,
                    SchoolBrancheId = x.SchoolBrancheId,
                    GradeId = x.GradeId,
                    GradeName = lang.Localize(x.Grade.NameAr ?? "", x.Grade.NameEn ?? ""),

                    TuitionAmount = x.TuitionAmount,

                    InstallmentPlansDto = x.InstallmentPlans.Where(x => !x.IsDeleted).Select(pl => new InstallmentPlanDto
                    {
                        id = pl.Id,
                        DistributionType = pl.DistributionType,
                        InstallmentsCount = pl.InstallmentsCount ?? 0,
                        InstallmentDto = pl.Installments.Select(ins => new InstallmentDto
                        {
                            DueDate = ins.DueDate,
                            Percentage = ins.Percentage
                        }).ToList()
                    }).ToList(),

                    PaymentMethodIds = x.TuitionFeesPaymentMethods.Where(x => !x.IsDeleted).Select(pa => new PaymentMethodByGradeIdDto
                    {
                        PaymentMethodId = pa.PaymentMethodId,
                        Name = lang.Localize(pa.PaymentMethod.ArabicName ?? "", pa.PaymentMethod.EnglishName ?? "")
                    }).ToList(),

                    TuitionFeesPaidServicesDto = x.PaidServices.Where(x => !x.IsDeleted).Select(ps => new TuitionFeesServiceByGradeIdDto
                    {
                        Id = ps.Id,
                        Amount = ps.Amount,
                        Name = lang.Localize(ps.NameAr ?? "", ps.NameEn ?? "")
                    }).ToList(),

                    TuitionFeesServicesDto = x.Services.Where(x => !x.IsDeleted).Select(s => new TuitionFeesServiceByGradeIdDto
                    {
                        Id = s.Id,
                        Name = lang.Localize(s.NameAr ?? "", s.NameEn ?? "")
                    }).ToList(),

                    Books = new List<TuitionFeesBookDto>(),
                    Offers = new List<TuitionFeesOfferDto>()
                })
                .ToListAsync(cancellationToken);

            #region books 
            var books = await _unitOfWork
                    .Repository<Domain.Entities.Books.Book>()
                    .GetAllAsNoTracking(x =>
                     x.SchoolBranchesId == request.Dto.SchoolBrancheId &&
                      //  (x.TotalQuantity - x.SoldQuantity) > 0 &&
                        tuitionFeesList.Select(t => t.GradeId).Contains(x.BookGrade.GradeId)
                    )
                    .Select(x => new
                    {
                        GradeId = x.BookGrade.GradeId,
                        Book = new TuitionFeesBookDto
                        {
                            Name = x.Name,
                            Code = x.Code,
                            FileName = x.FileName,
                            FilePath = x.FilePath,
                            Price = x.Price,
                            Status = x.Status,
                        }
                    })
                    .ToListAsync(cancellationToken);

            //
            foreach (var item in tuitionFeesList)
            {
                item.Books.AddRange(
                    books
                        .Where(b => b.GradeId == item.GradeId)
                        .Select(b => b.Book)
                );
            }
            #endregion
            #region Offers


            var offers = await _unitOfWork
                .Repository<Domain.Entities.School.Offer>()
                .GetAllAsTracking(o =>
                    !o.IsDeleted &&
                    o.SchoolBrancheId == request.Dto.SchoolBrancheId &&
                    o.IsActive &&
                    o.StartDate <= now &&
                    o.EndDate >= now
                )
                .ToListAsync(cancellationToken);
            foreach (var item in tuitionFeesList)
            {
                var ctx = OfferMatchContextFactory.ForTuitionPreview(
                    branchId: request.Dto.SchoolBrancheId,
                    gradeId: item.GradeId ?? Guid.Empty,
                    tuitionAmount: item.TuitionAmount
                );

                item.Offers = offers
                    .Where(o => OfferMatcher.IsApplicable(o, ctx, OfferApplyOn.TuitionFees))
                    .Select(o => new TuitionFeesOfferDto
                    {
                        Id = o.Id,
                        Name = lang.Localize(o.NameAr ?? "", o.NameEn ?? ""),
                        StartDate = o.StartDate,
                        EndDate = o.EndDate,
                        Amount = o.Amount,
                        Percentage = o.Percentage,
                        OfferType = o.OfferType,
                        IsActive = o.IsActive
                    })
                    .ToList();
            }


            #endregion


            if (!tuitionFeesList.Any())
                return ResponseResult<GetGradesWithTuitionFeesByBranchIdResponse>
                    .Error(_localizer["NOT_FOUND"]);

            return ResponseResult<GetGradesWithTuitionFeesByBranchIdResponse>
                .Success(new GetGradesWithTuitionFeesByBranchIdResponse() { GradesWithTuitionFees =  tuitionFeesList }, _localizer["RETRIEVED_SUCCESSFULLY"]);


        }
    }
}
