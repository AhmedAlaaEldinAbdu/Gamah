using GradeX.Application.Features.School.TuitionFees.Dto;
using GradeX.Application.Offers;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace GradeX.Application.Features.School.TuitionFees.Queries.CalculationTuitionFees
{
    public class CalculationTuitionFeesHandler(IUnitOfWork _unitOfWork)
        : IRequestHandler<CalculationTuitionFeesQuery, ResponseResult<CalculationTuitionFeesResponseDto>>
    {
        public async Task<ResponseResult<CalculationTuitionFeesResponseDto>> Handle(
            CalculationTuitionFeesQuery request,
            CancellationToken cancellationToken)
        {
            var now = DateTime.Now;

            // 1) Validate student belongs to branch (عدّلي Entity/Props حسب عندك)
            var student = await _unitOfWork.Repository<Domain.Entities.Students.Student>()
                .GetAllAsNoTracking(s =>
                    !s.IsDeleted &&
                    s.Id == request.StudentId &&
                    s.SchoolBrancheId == request.SchoolBranchId
                )
                .Select(s => new
                {
                    s.Id,
                    s.SchoolBrancheId,
                    s.GradeId
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (student == null)
                return ResponseResult<CalculationTuitionFeesResponseDto>.Error("STUDENT_NOT_FOUND");

            // لو تحبي تجبري الجريد من الطالب بدل request:
            // var gradeId = student.GradeId;
            var gradeId = request.GradeId;

            // 2) Get TuitionFees (Branch + Grade) + PaidServices + PaymentMethods + Installments
            var tuition = await _unitOfWork.Repository<Domain.Entities.School.TuitionFees>()
                .GetAllAsTracking(tf =>
                    !tf.IsDeleted &&
                    tf.SchoolBrancheId == request.SchoolBranchId &&
                    tf.GradeId == gradeId
                )
                .Select(tf => new
                {
                    tf.Id,
                    tf.TuitionAmount,

                    // Payment methods (لو موجودة عندك بنفس الاسم)
                    PaymentMethodIds = tf.TuitionFeesPaymentMethods
                        .Select(pm => pm.PaymentMethodId)
                        .ToList(),

                    // Paid services (مدفوعة)
                    PaidServices = tf.PaidServices.Select(ps => new
                    {
                        ps.Id,
                        ps.Amount,
                        ps.NameAr,
                        ps.NameEn
                    }).ToList(),

                    // Installment plans
                    InstallmentPlans = tf.InstallmentPlans.Select(pl => new
                    {
                        pl.Id,
                        pl.DistributionType,
                        InstallmentsCount = pl.InstallmentsCount ?? 0,
                        Installments = pl.Installments.Select(ins => new
                        {
                            ins.DueDate,
                            Percentage = ins.Percentage
                        }).ToList()
                    }).ToList()
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (tuition == null)
                return ResponseResult<CalculationTuitionFeesResponseDto>.Error("TUITION_FEES_NOT_FOUND");

            // 3) Validate PaymentMethodId if provided
            if (request.PaymentMethodId.HasValue)
            {
                var isValidPaymentMethod = tuition.PaymentMethodIds.Contains(request.PaymentMethodId.Value);
                if (!isValidPaymentMethod)
                    return ResponseResult<CalculationTuitionFeesResponseDto>.Error("INVALID_PAYMENT_METHOD");
            }

            // 4) Selected books
            var bookIds = request.BookIds?.Distinct().ToList() ?? new();
            var books = new List<bookAmountDto>();

            if (bookIds.Count > 0)
            {
                books = await _unitOfWork.Repository<Domain.Entities.Books.Book>()
                    .GetAllAsNoTracking(b =>
                        bookIds.Contains(b.Id)
                        && (b.TotalQuantity - b.SoldQuantity) > 0
                    // لو لازم الكتاب يكون لنفس الجريد فعّلي السطر ده:
                    // && b.BookGrade.GradeId == gradeId
                    )
                    .Select(b => new bookAmountDto
                    {
                        Id = b.Id,
                        Name = b.Name ?? "",
                        Price = b.Price
                    })
                    .ToListAsync(cancellationToken);
            }

            // 5) Selected paid services (من اللي متاح في TuitionFees)
            var paidServiceIds = request.PaidServiceIds?.Distinct().ToList() ?? new();
            var paidServices = tuition.PaidServices
                .Where(ps => paidServiceIds.Contains(ps.Id))
                .Select(ps => new serviceAmountDto
                {
                    Id = ps.Id,
                    Name = ps.NameAr ?? ps.NameEn ?? "",
                    Amount = ps.Amount
                })
                .ToList();

            // 6) Totals before discount
            var tuitionAmount = tuition.TuitionAmount;
            var booksTotal = books.Sum(x => x.Price);
            var paidServicesTotal = paidServices.Sum(x => x.Amount);

            var subTotal = tuitionAmount + (decimal)booksTotal + paidServicesTotal;

            // 7) Get ALL active offers for branch (السيستم يختار اللي ينطبق)
            var offers = await _unitOfWork.Repository<Domain.Entities.School.Offer>()
                .GetAllAsTracking(o =>
                    !o.IsDeleted &&
                    o.SchoolBrancheId == request.SchoolBranchId &&
                    o.IsActive &&
                    o.StartDate <= now &&
                    o.EndDate >= now
                )
                .ToListAsync(cancellationToken);

            // 8) Apply offers using Offer engine
            var ctx = OfferMatchContextFactory.ForTuitionPreview(
                branchId: request.SchoolBranchId,
                gradeId: gradeId,
                tuitionAmount: subTotal
            );

            var applicableOffers = offers
                .Where(o => OfferMatcher.IsApplicable(o, ctx, OfferApplyOn.TuitionFees))
                .ToList();

            decimal discountTotal = 0m;
            var appliedOffers = new List<AppliedOfferDto>();

            foreach (var offer in applicableOffers)
            {
                decimal discount = 0m;

                // Percentage أو Amount
                if (offer.Percentage.HasValue && offer.Percentage.Value > 0)
                    discount = subTotal * (offer.Percentage.Value / 100m);
                else if (offer.Amount.HasValue && offer.Amount.Value > 0)
                    discount = offer.Amount.Value;

                // حماية: الخصم لا يتعدى الإجمالي
                discount = Math.Min(discount, subTotal - discountTotal);
                if (discount <= 0) continue;

                discountTotal += discount;

                appliedOffers.Add(new AppliedOfferDto
                {
                    Id = offer.Id,
                    Name = offer.NameAr ?? offer.NameEn ?? "",
                    DiscountAmount = discount,
                    Percentage = offer.Percentage,
                    FixedAmount = offer.Amount,
                    OfferType = (int)offer.OfferType
                });

                if (discountTotal >= subTotal) break;
            }

            var grandTotal = Math.Max(0m, subTotal - discountTotal);

            // 9) Installment plan calculation (optional)
            InstallmentPlanCalcDto? installmentPlan = null;

            if (request.InstallmentPlanId.HasValue)
            {
                var plan = tuition.InstallmentPlans.FirstOrDefault(p => p.Id == request.InstallmentPlanId.Value);
                if (plan == null)
                    return ResponseResult<CalculationTuitionFeesResponseDto>.Error("INVALID_INSTALLMENT_PLAN");

                installmentPlan = new InstallmentPlanCalcDto
                {
                    Id = plan.Id,
                    DistributionType = plan.DistributionType,
                    InstallmentsCount = plan.InstallmentsCount,
                    Installments = plan.Installments.Select(i => new InstallmentCalcItemDto
                    {
                        DueDate = i.DueDate,
                        Percentage = i.Percentage,
                        Amount = grandTotal * (i.Percentage / 100m)
                    }).ToList()
                };
            }

            // 10) Response
            var response = new CalculationTuitionFeesResponseDto
            {
                TuitionAmount = tuitionAmount,
                BooksTotal = booksTotal,
                PaidServicesTotal = paidServicesTotal,

                SubTotal = subTotal,
                DiscountTotal = discountTotal,
                GrandTotal = grandTotal,

                Books = books,
                PaidServices = paidServices,
                AppliedOffers = appliedOffers,
                InstallmentPlan = installmentPlan
            };

            return ResponseResult<CalculationTuitionFeesResponseDto>
                .Success(response, "CALCULATED_SUCCESSFULLY");
        }
    }
}
