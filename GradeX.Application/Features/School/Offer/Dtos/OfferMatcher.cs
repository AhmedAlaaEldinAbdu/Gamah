using GradeX.Application.Features.School.Offer.Dtos;
using GradeX.Domain.Entities.School;
using GradeX.Domain.Enums;

namespace GradeX.Application.Offers
{
    public static class OfferMatcher
    {
        public static bool IsApplicable(Offer offer, OfferMatchContext ctx, OfferApplyOn requestedApplyOn)
        {
            if (!offer.IsActive) return false;

            if (offer.StartDate > ctx.Now || offer.EndDate < ctx.Now) return false;

            if (offer.SchoolBrancheId.HasValue && offer.SchoolBrancheId.Value != ctx.SchoolBranchId)
                return false;

            if (!AppliesTo(offer.ApplyOn, requestedApplyOn))
                return false;

            if (offer.Conditions == null || offer.Conditions.Count == 0)
                return true;

            var results = offer.Conditions.Select(c => EvaluateCondition(c, ctx)).ToList();
            return offer.MatchAllConditions ? results.All(x => x) : results.Any(x => x);
        }

        private static bool AppliesTo(OfferApplyOn offerApplyOn, OfferApplyOn requested)
        {
            if (offerApplyOn == OfferApplyOn.Both) return true;
            if (requested == OfferApplyOn.Both) return true;
            return offerApplyOn == requested;
        }

        private static bool EvaluateCondition(OfferCondition c, OfferMatchContext ctx)
        {
            var value = (c.Value ?? "").Trim();

            return c.Field switch
            {
                // الطالب/الملف الدراسي
                OfferField.StudentId => CompareNullableGuid(ctx.StudentId, c.Operator, value),
                OfferField.GradeId => CompareGuid(ctx.GradeId, c.Operator, value),
                OfferField.StageId => CompareNullableGuid(ctx.StageId, c.Operator, value),
                OfferField.ClassroomId => CompareNullableGuid(ctx.ClassroomId, c.Operator, value),

                OfferField.IsNewStudent => CompareBool(ctx.IsNewStudent, c.Operator, value),
                OfferField.HasSibling => CompareBool(ctx.HasSibling, c.Operator, value),
                OfferField.SiblingsCount => CompareInt(ctx.SiblingsCount, c.Operator, value),

                OfferField.Gender => CompareString(ctx.Gender, c.Operator, value),
                OfferField.NationalityId => CompareNullableGuid(ctx.NationalityId, c.Operator, value),
                OfferField.BirthYear => CompareNullableInt(ctx.BirthYear, c.Operator, value),

                // المصروفات/الرسوم
                OfferField.TuitionAmount => CompareDecimal(ctx.TuitionAmount, c.Operator, value),
                OfferField.ApplicationFeesAmount => CompareDecimal(ctx.ApplicationFeesAmount, c.Operator, value),
                OfferField.RemainingAmount => CompareDecimal(ctx.RemainingAmount, c.Operator, value),
                OfferField.PaidAmount => CompareDecimal(ctx.PaidAmount, c.Operator, value),

                OfferField.InstallmentsCount => CompareNullableInt(ctx.InstallmentsCount, c.Operator, value),
                OfferField.IsInstallment => CompareBool(ctx.IsInstallment, c.Operator, value),

                // الخدمات
                OfferField.PaidServiceId => CompareNullableGuid(ctx.PaidServiceId, c.Operator, value),

                // الدفع (Guid)
                OfferField.PaymentMethodId => CompareNullableGuid(ctx.PaymentMethodId, c.Operator, value),
                OfferField.PaymentDate => CompareNullableDate(ctx.PaymentDate, c.Operator, value),
                OfferField.DueDate => CompareNullableDate(ctx.DueDate, c.Operator, value),

                OfferField.IsFullPayment => CompareBool(ctx.IsFullPayment, c.Operator, value),
                OfferField.IsEarlyPayment => CompareBool(ctx.IsEarlyPayment, c.Operator, value),

                OfferField.AlwaysTrue => CompareBool(true, c.Operator, value),

                _ => false
            };
        }

        // ===== Guid =====
        private static bool CompareGuid(Guid actual, OfferOperator op, string value)
        {
            return op switch
            {
                OfferOperator.Equals => Guid.TryParse(value, out var g) && actual == g,
                OfferOperator.NotEquals => Guid.TryParse(value, out var g2) && actual != g2,
                OfferOperator.In => OfferValueParsers.ParseGuidList(value).Contains(actual),
                OfferOperator.NotIn => !OfferValueParsers.ParseGuidList(value).Contains(actual),
                _ => false
            };
        }

        private static bool CompareNullableGuid(Guid? actual, OfferOperator op, string value)
        {
            if (actual is null) return false;
            return CompareGuid(actual.Value, op, value);
        }

        // ===== Decimal =====
        private static bool CompareDecimal(decimal actual, OfferOperator op, string value)
        {
            switch (op)
            {
                case OfferOperator.Equals:
                    return decimal.TryParse(value, out var eq) && actual == eq;
                case OfferOperator.NotEquals:
                    return decimal.TryParse(value, out var ne) && actual != ne;
                case OfferOperator.GreaterThan:
                    return decimal.TryParse(value, out var gt) && actual > gt;
                case OfferOperator.GreaterThanOrEqual:
                    return decimal.TryParse(value, out var gte) && actual >= gte;
                case OfferOperator.LessThan:
                    return decimal.TryParse(value, out var lt) && actual < lt;
                case OfferOperator.LessThanOrEqual:
                    return decimal.TryParse(value, out var lte) && actual <= lte;
                case OfferOperator.Between:
                    if (!OfferValueParsers.TryParseDecimalRange(value, out var min, out var max)) return false;
                    return actual >= min && actual <= max;
                default:
                    return false;
            }
        }

        // ===== Int =====
        private static bool CompareInt(int actual, OfferOperator op, string value)
        {
            switch (op)
            {
                case OfferOperator.Equals:
                    return int.TryParse(value, out var eq) && actual == eq;
                case OfferOperator.NotEquals:
                    return int.TryParse(value, out var ne) && actual != ne;
                case OfferOperator.GreaterThan:
                    return int.TryParse(value, out var gt) && actual > gt;
                case OfferOperator.GreaterThanOrEqual:
                    return int.TryParse(value, out var gte) && actual >= gte;
                case OfferOperator.LessThan:
                    return int.TryParse(value, out var lt) && actual < lt;
                case OfferOperator.LessThanOrEqual:
                    return int.TryParse(value, out var lte) && actual <= lte;
                case OfferOperator.Between:
                    if (!OfferValueParsers.TryParseIntRange(value, out var min, out var max)) return false;
                    return actual >= min && actual <= max;
                default:
                    return false;
            }
        }

        private static bool CompareNullableInt(int? actual, OfferOperator op, string value)
        {
            if (actual is null) return false;
            return CompareInt(actual.Value, op, value);
        }

        // ===== Bool =====
        private static bool CompareBool(bool actual, OfferOperator op, string value)
        {
            if (!bool.TryParse(value, out var v)) return false;

            return op switch
            {
                OfferOperator.Equals => actual == v,
                OfferOperator.NotEquals => actual != v,
                _ => false
            };
        }

        // ===== Date =====
        private static bool CompareNullableDate(DateTime? actual, OfferOperator op, string value)
        {
            if (actual is null) return false;
            if (!DateTime.TryParse(value, out var d)) return false;

            var a = actual.Value.Date;
            var b = d.Date;

            return op switch
            {
                OfferOperator.Equals => a == b,
                OfferOperator.NotEquals => a != b,
                OfferOperator.GreaterThan => a > b,
                OfferOperator.GreaterThanOrEqual => a >= b,
                OfferOperator.LessThan => a < b,
                OfferOperator.LessThanOrEqual => a <= b,
                _ => false
            };
        }

        // ===== String =====
        private static bool CompareString(string? actual, OfferOperator op, string value)
        {
            if (string.IsNullOrWhiteSpace(actual)) return false;
            var a = actual.Trim();

            return op switch
            {
                OfferOperator.Equals => string.Equals(a, value, StringComparison.OrdinalIgnoreCase),
                OfferOperator.NotEquals => !string.Equals(a, value, StringComparison.OrdinalIgnoreCase),

                OfferOperator.In => value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .Any(v => string.Equals(a, v, StringComparison.OrdinalIgnoreCase)),

                OfferOperator.NotIn => !value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .Any(v => string.Equals(a, v, StringComparison.OrdinalIgnoreCase)),

                _ => false
            };
        }
    }
}
