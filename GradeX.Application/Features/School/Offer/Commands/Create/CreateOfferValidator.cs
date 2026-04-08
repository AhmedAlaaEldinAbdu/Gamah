namespace GradeX.Application.Features.Offers.Commands.Create
{
    public class CreateOfferValidator : AbstractValidator<CreateOfferCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateOfferValidator(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> _localizer)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.Dto).NotNull();

            // School Branch
            RuleFor(x => x.Dto.SchoolBranchId)
                .NotEmpty().WithMessage(_localizer["SCHOOL_BRANCH_REQUIRED"])
                .MustAsync(SchoolBranchExists).WithMessage(_localizer["SCHOOL_BRANCH_NOT_FOUND"]);

            RuleFor(x => x.Dto.NameAr)
                .NotEmpty().WithMessage(_localizer["NAME_AR_REQUIRED"])
                .MaximumLength(200);

            RuleFor(x => x.Dto.NameEn)
                .MaximumLength(200)
                .When(x => x.Dto.NameEn != null);

            RuleFor(x => x.Dto.StartDate)
                .LessThan(x => x.Dto.EndDate)
                .WithMessage(_localizer["StartDateMustBeBeforeEndDate"]);

            // ✅ Amount/Percentage حسب OfferType (نفس الـ CheckConstraint)
            When(x => x.Dto.OfferType == OfferType.Amount, () =>
            {
                RuleFor(x => x.Dto.Amount)
                    .NotNull().WithMessage(_localizer["AmountIsRequiredForAmountOffers"])
                    .GreaterThan(0).WithMessage(_localizer["AmountMustBeGreaterThanZero"]);

                RuleFor(x => x.Dto.Percentage)
                    .Null().WithMessage(_localizer["PercentageMustBeEmptyOrAmountOffers"]);
            });

            When(x => x.Dto.OfferType == OfferType.Percentage, () =>
            {
                RuleFor(x => x.Dto.Percentage)
                    .NotNull().WithMessage(_localizer["PercentageIsRequiredForPercentageOffers"])
                    .GreaterThan(0).WithMessage(_localizer["PercentageMustBeGreaterThanZero"])
                    .LessThanOrEqualTo(100).WithMessage(_localizer["PercentageMustBeLessThanOrEqualTo100"]);

                RuleFor(x => x.Dto.Amount)
                    .Null().WithMessage(_localizer["AmountMustBeEmptyForPercentageOffers"]);
            });

            // ✅ ApplyOn لازم يكون قيمة صحيحة (لو enum)
            RuleFor(x => x.Dto.ApplyOn)
                .IsInEnum();

  

            // ✅ Conditions Validation
            RuleForEach(x => x.Dto.Conditions).ChildRules(c =>
            {
                c.RuleFor(z => z.Value)
                    .NotEmpty()
                    .MaximumLength(500);

                c.RuleFor(z => z.Field).IsInEnum();
                c.RuleFor(z => z.Operator).IsInEnum();

                // GradeId: Guid أو List<Guid> لو In/NotIn
                c.When(z => z.Field == OfferField.GradeId, () =>
                {
                    c.RuleFor(z => z.Value)
                     .Must((parent, value) =>
                     {
                         return parent.Operator switch
                         {
                             OfferOperator.In or OfferOperator.NotIn => IsGuidList(value),
                             _ => Guid.TryParse(value, out _)
                         };
                     })
                     .WithMessage(_localizer["GradeIdConditionValueMustBeAGuidOrGuidList"]);
                });


                // TuitionAmount/ApplicationFeesAmount: decimal أو Between (min|max)
                c.When(z => z.Field == OfferField.TuitionAmount
             || z.Field == OfferField.ApplicationFeesAmount, () =>
             {
                 c.RuleFor(z => z.Value)
              .Must((parent, value) =>
         {
             return parent.Operator == OfferOperator.Between
                 ? IsBetweenDecimal(value)
                 : decimal.TryParse(value, out _);
         })
              .WithMessage(_localizer["AmountValueMustBeDecimalOr'min|max'"]);
             });


                // PaymentMethodId: Guid
                c.When(z => z.Field == OfferField.PaymentMethodId, () =>
                {
                    c.RuleFor(z => z.Value)
                        .Must(v => Guid.TryParse(v, out _))
                        .WithMessage(_localizer["PaymentMethodIdValueMustBeAGuid"]);
                });

                // PaymentDate: تاريخ
                c.When(z => z.Field == OfferField.PaymentDate, () =>
                {
                    c.RuleFor(z => z.Value)
                        .Must(v => DateTime.TryParse(v, out _))
                        .WithMessage(_localizer["PaymentDateValueMustBeAValidDate(e.g., 2026-02-01)"]);
                });

                // Booleans
                c.When(z => z.Field == OfferField.IsNewStudent || z.Field == OfferField.HasSibling, () =>
                {
                    c.RuleFor(z => z.Value)
                        .Must(v => bool.TryParse(v, out _))
                        .WithMessage(_localizer["BooleanConditionValueMustBe(true/false)"]);
                });
            });

            // ✅ (اختياري) منع تكرار نفس الشرط (Field+Operator+Value)
            RuleFor(x => x.Dto.Conditions)
                .Must(list =>
                {
                    if (list == null || list.Count == 0) return true;
                    var keys = list.Select(c => $"{(int)c.Field}|{(int)c.Operator}|{c.Value?.Trim()}").ToList();
                    return keys.Distinct().Count() == keys.Count;
                })
                .WithMessage(_localizer["DuplicateConditionsAren'tAllowed"]);

       
        }

        private static bool IsGuidList(string value)
        {
            var parts = value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            return parts.Length > 0 && parts.All(p => Guid.TryParse(p, out _));
        }

        private static bool IsBetweenDecimal(string value)
        {
            var parts = value.Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            return parts.Length == 2
                   && decimal.TryParse(parts[0], out _)
                   && decimal.TryParse(parts[1], out _);
        }
        private async Task<bool> SchoolBranchExists(Guid branchId, CancellationToken ct)
        {
            return await _unitOfWork.Repository<SchoolBranches>()
                .ExistsAsync(x => x.Id == branchId);
        }
    }
}
