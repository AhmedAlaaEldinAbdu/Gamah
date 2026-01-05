using GradeX.Application.Features.School.Offer.Dtos;

namespace GradeX.Application.Offers
{
    public static class OfferMatchContextFactory
    {
        public static OfferMatchContext ForPayment(
          Guid branchId,
          Guid gradeId,
          decimal tuitionAmount,
          decimal paidAmount,
          decimal remainingAmount,
          Guid paymentMethodId,
          DateTime paymentDate,
          DateTime? dueDate = null,
          // student info optional:
          Guid? studentId = null,
          Guid? stageId = null,
          Guid? classroomId = null,
          bool isNewStudent = false,
          bool hasSibling = false,
          int siblingsCount = 0,
          string? gender = null,
          Guid? nationalityId = null,
          int? birthYear = null,
          int? installmentsCount = null,
          bool isInstallment = false,
          Guid? paidServiceId = null,
          DateTime? now = null)
        {
            var isFull = remainingAmount <= 0; // أو حسب منطقك
            var isEarly = dueDate.HasValue && paymentDate.Date <= dueDate.Value.Date;

            return new OfferMatchContext
            {
                SchoolBranchId = branchId,
                StudentId = studentId,
                GradeId = gradeId,
                StageId = stageId,
                ClassroomId = classroomId,

                IsNewStudent = isNewStudent,
                HasSibling = hasSibling,
                SiblingsCount = siblingsCount,
                Gender = gender,
                NationalityId = nationalityId,
                BirthYear = birthYear,

                TuitionAmount = tuitionAmount,
                ApplicationFeesAmount = 0m,
                PaidAmount = paidAmount,
                RemainingAmount = remainingAmount,

                InstallmentsCount = installmentsCount,
                IsInstallment = isInstallment,

                PaidServiceId = paidServiceId,

                PaymentMethodId = paymentMethodId,
                PaymentDate = paymentDate,
                DueDate = dueDate,

                IsFullPayment = isFull,
                IsEarlyPayment = isEarly,

                Now = now ?? DateTime.Now
            };
        }
        public static OfferMatchContext ForTuitionPreview(
            Guid branchId,
            Guid gradeId,
            decimal tuitionAmount,
            Guid? studentId = null,
            Guid? stageId = null,
            Guid? classroomId = null,
            bool isNewStudent = false,
            bool hasSibling = false,
            int siblingsCount = 0,
            string? gender = null,
            Guid? nationalityId = null,
            int? birthYear = null,
            decimal applicationFeesAmount = 0m,
            decimal paidAmount = 0m,
            decimal remainingAmount = 0m,
            int? installmentsCount = null,
            bool isInstallment = false,
            Guid? paidServiceId = null,
            DateTime? now = null)
        {
            return new OfferMatchContext
            {
                SchoolBranchId = branchId,
                StudentId = studentId,
                GradeId = gradeId,
                StageId = stageId,
                ClassroomId = classroomId,

                IsNewStudent = isNewStudent,
                HasSibling = hasSibling,
                SiblingsCount = siblingsCount,
                Gender = gender,
                NationalityId = nationalityId,
                BirthYear = birthYear,

                TuitionAmount = tuitionAmount,
                ApplicationFeesAmount = applicationFeesAmount,
                PaidAmount = paidAmount,
                RemainingAmount = remainingAmount,

                InstallmentsCount = installmentsCount,
                IsInstallment = isInstallment,

                PaidServiceId = paidServiceId,

                PaymentMethodId = null,
                PaymentDate = null,
                DueDate = null,

                IsFullPayment = false,
                IsEarlyPayment = false,

                Now = now ?? DateTime.Now
            };
        }
    }
}
