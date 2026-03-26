using GradeX.Application.Features.School.TuitionFees.Dto;
using GradeX.Application.Offers;

namespace GradeX.Application.Features.School.TuitionFees.Queries.GetByGradeId
{
    public class GetTuitionFeesByGradeIdHandler(
        IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer, ICurrentLanguage _currentLanguage)
        : IRequestHandler<GetTuitionFeesByGradeIdQuery, ResponseResult<GetTuitionFeesByGradeIdDto>>
    {
        public async Task<ResponseResult<GetTuitionFeesByGradeIdDto>> Handle(GetTuitionFeesByGradeIdQuery request, CancellationToken cancellationToken)
        {
            var lang = _currentLanguage.Language;
            var now = DateTime.Now;
            var search = request.search?.Trim();

            // 1) TuitionFees بدون Offers
            var query = _unitOfWork.Repository<Domain.Entities.School.TuitionFees>()
                .GetAllAsTracking(x =>
                    !x.IsDeleted &&
                    x.SchoolBrancheId == request.SchoolBrancheId &&
                    x.GradeId == request.GradeId &&
                    (string.IsNullOrEmpty(search) ||
                    (lang == AppLanguage.Arabic
                        ? (x.Grade.NameAr ?? "").Contains(search)
                        : (x.Grade.NameEn ?? "").Contains(search)
                    )
                )
                );

            var entity = await query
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
                            Percentage = ins.Percentage,
                        }).ToList()
                    }).ToList(),

                    PaymentMethodIds = x.TuitionFeesPaymentMethods.Where(x => !x.IsDeleted).Select(pa => new PaymentMethodByGradeIdDto
                    {
                        Name = lang.Localize(pa.PaymentMethod.ArabicName ?? "", pa.PaymentMethod.EnglishName ?? ""),
                        PaymentMethodId = pa.PaymentMethodId
                    }).ToList(),

                    TuitionFeesPaidServicesDto = x.PaidServices.Where(x => !x.IsDeleted).Select(ps => new TuitionFeesServiceByGradeIdDto
                    {
                        Id = ps.Id,
                        Amount = ps.Amount,
                        Name = lang.Localize(ps.NameAr ?? "", ps.NameEn ?? ""),
                    }).ToList(),

                    TuitionFeesServicesDto = x.Services.Where(x => !x.IsDeleted).Select(s => new TuitionFeesServiceByGradeIdDto
                    {
                        Name = lang.Localize(s.NameAr ?? "", s.NameEn ?? ""),
                    }).ToList(),

                    Offers = new List<TuitionFeesOfferDto>() // هنعبيها بعدين
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (entity == null)
                return ResponseResult<GetTuitionFeesByGradeIdDto>.Error(_localizer["NOT_FOUND"]);

            var books = _unitOfWork.Repository<Domain.Entities.Books.Book>
                ().GetAllAsNoTracking(x => x.BookGrade.GradeId == request.GradeId &&
                 (x.TotalQuantity - x.SoldQuantity) > 0)
                .Select(x => new TuitionFeesBookDto()
                {
                    Name = x.Name,
                    Code = x.Code,
                    FileName = x.FileName,
                    FilePath = x.FilePath,
                    Price = x.Price
                }).ToList();
            entity.Books.AddRange(books);
            // 2) هات Offers للفرع (سارية) + Conditions
            // مهم: Conditions لازم تتجاب. لو Repo مش بيعمل Include تلقائيًا، محتاج طريقة Include عندك.
            var offersQuery = _unitOfWork.Repository<Domain.Entities.School.Offer>()
                .GetAllAsTracking(o =>
                    !o.IsDeleted &&
                    o.SchoolBrancheId == request.SchoolBrancheId &&
                    o.IsActive &&
                    o.StartDate <= now && o.EndDate >= now
                );

            // لو بتقدر تعمل Include:
            // offersQuery = offersQuery.Include(o => o.Conditions);

            var offers = await offersQuery.ToListAsync(cancellationToken);

            // 3) ابنِ Context (قبل الدفع)
            var ctx = OfferMatchContextFactory.ForTuitionPreview(
                branchId: request.SchoolBrancheId,
                gradeId: request.GradeId,
                tuitionAmount: entity.TuitionAmount
            );

            // 4) فلتر العروض اللي تنطبق على المصروفات فقط
            entity.Offers = offers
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

            return ResponseResult<GetTuitionFeesByGradeIdDto>.Success(entity, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }
}
