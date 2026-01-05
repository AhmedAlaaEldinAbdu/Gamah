using GradeX.Application.Features.School.Offer.Dtos;

namespace GradeX.Application.Offers
{
    public static class OfferMatchContextFactory
    {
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
