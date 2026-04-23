using GradeX.Domain.Entities.School.Contracts;

namespace GradeX.Application.Features.School.Contract.Dto
{
    public static class ContractDataBuilder
    {
        public static ContractDataDto Build(
            Domain.Entities.Students.StudentApplication x,
            AppLanguage lang,
            LKCountries country,
            string countryCode,
            string contractNumber,
            string currencyAr,
            string currencyEn,
            LKCountries? nationality,
            SchoolContract? contract,
            decimal adminFees,
            decimal vatRate,
            decimal vatAmount,
            decimal total,
            SignatureDto? signature = null,
            DateTime? contractDate = null)
        {
            return new ContractDataDto
            {
                CountryCode = countryCode,
                Language = lang,
                ContractNumber = contractNumber,

                SchoolBranchId = x.SchoolBrancheId,
                SchoolName = lang.Localize(
                    x.SchoolBranche.School.NameAr ?? "",
                    x.SchoolBranche.School.NameEn ?? ""),
                LogoSchool = x.SchoolBranche.Logo ?? "",
                LandlineNumber = x.SchoolBranche.School.LandlineNumber ?? "",
                PhoneNumber = x.SchoolBranche.School.PhoneNumber ?? "",
                Email = x.SchoolBranche.School.Email ?? "",
                WebSite = x.SchoolBranche.School.WebSite ?? "",

                Place = lang.Localize(
                    country.ArabicName ?? "",
                    country.EnglishName ?? ""),
                Semester = DateTime.Now.Year,

                GradeId = x.GradeId,
                GradeName = lang.Localize(
                    x.Grade.NameAr ?? "",
                    x.Grade.NameEn ?? ""),

                AcademicSubSystem = x.SchoolBranche.School.AcademicSubSystemSchools
                    .Select(a => new ContractDataAcademicSubSystemDto
                    {
                        AcademicSubSystemId = a.AcademicSubSystemId,
                        AcademicSubSystemName = lang.Localize(
                            a.AcademicSubSystem.NameAr ?? "",
                            a.AcademicSubSystem.NameEn ?? "")
                    }).ToList(),

                FirstParty = x.SchoolBranche.SchoolContracts
                    .Select(c => new FirstPartyDataDto
                    {
                        Description = c.Description,
                        CommercialRegister = c.CommercialRegister,
                        TaxNumber = c.SchoolBranches.School.TaxNumber,
                        NationalAddress = c.NationalAddress,
                        RepresentativeName = c.RepresentativeName,
                        RepresentativePosition = c.RepresentativePosition,
                        RepresentativeDocument = c.RepresentativeDocument,
                        Email = c.Email ?? "",
                        PhoneNumber = c.PhoneNumber ?? "",
                        MobileNumber = c.MobileNumber ?? "",
                        IdentityType = c.IdentityType,
                        NationalityId = c.NationalityId,
                    }).FirstOrDefault(),

                secondParty = new SecondPartyDataDto
                {
                    ParentId = x.Student.ParentId,
                    ParentName = x.Student.Parent.User.FullName,
                    RelationshipType = x.RelationshipType,
                    ParentNationalId = x.Student.ParentNationalId ?? string.Empty,
                    MobileNumber = x.Student.Parent.User.PhoneNumber,
                    Email = x.Student.Parent.User.Email,
                    LKCountryId = x.Student.Parent.User.LKCountryId,
                    LKCountryName = lang.Localize(
                        x.Student.Parent.User.lKCountries.ArabicName ?? "",
                        x.Student.Parent.User.lKCountries.EnglishName ?? "")
                },

                SchoolStudentData = new SchoolStudentDataDto
                {
                    StudentId = x.StudentId,
                    StudentName = string.Join(" ", new[]
                    {
                        x.Student.FirstName,
                        x.Student.SecondName,
                        x.Student.ThirdName,
                        x.Student.FourthName
                    }.Where(n => !string.IsNullOrWhiteSpace(n))),

                    ClassroomId = x.Student.ClassroomId ?? Guid.Empty,
                    ClassroomName = lang.Localize(
                        x.Student.Classroom.Name ?? "",
                        x.Student.Classroom.NameEn ?? ""),

                    NationalityId = nationality?.Id ?? Guid.Empty,
                    NationalityName = lang.Localize(
                        nationality?.ArabicName ?? "",
                        nationality?.EnglishName ?? ""),

                    StudentNationalId = x.Student.StudentNationalId,
                    HasDisability = x.Student.HasDisability,
                },

                FinancialDataAndPaymentMethod = new FinancialDataAndPaymentMethodDto
                {
                    TuitionFeesId = x.TuitionFeesId,
                    TuitionAmount = x.TuitionFees.TuitionAmount,
                    AdministrativeFees = adminFees,
                    ValueAddedtax = vatRate,
                    VatAmount = vatAmount,
                    TotalNumber = total,
                    TotalText = lang.Localize(
                        $"{NumberToWordsHelper.Convert(total, true)} {currencyAr} فقط لا غير",
                        $"{NumberToWordsHelper.Convert(total, false)} {currencyEn} only"),
                    lKPaymentMethodId = x.lKPaymentMethodId,
                    lKPaymentMethodName = lang.Localize(
                        x.lKPaymentMethod.ArabicName ?? "",
                        x.lKPaymentMethod.EnglishName ?? ""),
                    FinancialDataStudentPaidService = x.StudentAspplicationPaidService
                        .Select(p => new FinancialDataStudentPaidServiceDto
                        {
                            TuitionFeesPaidServiceId = p.TuitionFeesPaidServiceId,
                            TuitionFeesPaidServiceName = lang.Localize(
                                p.TuitionFeesPaidService.NameAr ?? "",
                                p.TuitionFeesPaidService.NameEn ?? ""),
                            Amount = p.TuitionFeesPaidService.Amount
                        }).ToList(),
                },

                PaymentDetailsAndDueDate = new PaymentDetailsAndDueDateDto
                {
                    InstallmentPlanId = x.InstallmentPlanId,
                    Installments = x.InstallmentPlan != null
                        ? x.InstallmentPlan.Installments
                            .OrderBy(i => i.DueDate)
                            .Select(i => new InstallmentItemDto
                            {
                                DueDate = i.DueDate,
                                Percentage = i.Percentage,
                                Value = Math.Round(total * (i.Percentage / 100m), 2)
                            }).ToList()
                        : new List<InstallmentItemDto>()
                },

                WithdrawalPeriods = contract?.WithdrawalPeriods
                    .Select(w => new WithdrawalPeriodDto
                    {
                        Semester = w.Semester,
                        WithdrawalPeriodText = w.WithdrawalPeriodText,
                        AdminFeeDiscountPercentage = w.AdminFeeDiscountPercentage,
                        TotalFees = w.TotalFees,
                        WithdrawalTime = w.WithdrawalTime
                    }).ToList(),

                Signature = signature,
                ContractDate = contractDate
            };
        }
    }
}