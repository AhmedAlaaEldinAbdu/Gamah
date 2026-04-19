using GradeX.Application.Features.School.Contract.Contract.Dto;
using GradeX.Application.Features.School.Contract.Dto;
using GradeX.Application.Helpers.Services;
using GradeX.Domain.Entities.School.Contracts;
using MaxMind.GeoIP2.Model;

namespace GradeX.Application.Features.School.Contract.Query.GetByStudentId
{
    public class GetContractByStudentIdHandler(
        IUnitOfWork _unitOfWork,
        IStringLocalizer<SharedResource> _localizer,
        ICurrentLanguage _currentLanguage,
        IPdfService _pdfService)           // ← inject هنا
        : IRequestHandler<GetContractByStudentIdQuery, ResponseResult<ContractResultDto>>
    {
        public async Task<ResponseResult<ContractResultDto>> Handle(
            GetContractByStudentIdQuery request,
            CancellationToken cancellationToken)
        {
            var lang = _currentLanguage.Language;

            // ── 1. جيب بيانات الطالب ───────────────────────────
            var data = await _unitOfWork
             .Repository<Domain.Entities.Students.StudentApplication>()
             .GetAllAsTracking(s => s.StudentId == request.StudentId &&
                 s.Status == StudentApplicationStatus.Accept)

             .Include(x => x.SchoolBranche).ThenInclude(b => b.LKCountry)
             .Include(x => x.SchoolBranche).ThenInclude(b => b.School)
                 .ThenInclude(s => s.AcademicSubSystemSchools)
                     .ThenInclude(a => a.AcademicSubSystem)
             .Include(x => x.SchoolBranche).ThenInclude(b => b.SchoolContracts)
                 .ThenInclude(c => c.WithdrawalPeriods)
             .Include(x => x.Grade)
             .Include(x => x.Student).ThenInclude(s => s.Parent)
                 .ThenInclude(p => p.User).ThenInclude(u => u.lKCountries)
             .Include(x => x.Student).ThenInclude(s => s.Classroom)
             .Include(x => x.Student).ThenInclude(s => s.Nationality)
             .Include(x => x.TuitionFees)
             .Include(x => x.lKPaymentMethod)
             .Include(x => x.StudentAspplicationPaidService)
                 .ThenInclude(p => p.TuitionFeesPaidService)
             .Include(x => x.InstallmentPlan).ThenInclude(i => i.Installments)
             .FirstOrDefaultAsync(cancellationToken);


            if (data == null)
                return ResponseResult<ContractResultDto>.Error(_localizer["NOT_FOUND"]);

            // ── 2. ولّد رقم العقد ────────────────────────────────
            var year = DateTime.Now.Year;

            var country = await _unitOfWork
            .LKRepository<GradeX.Domain.Entities.LookUps.LKCountries>()
            .GetAllAsNoTracking(c => c.Id == data.SchoolBranche.LKCountryId)
            .FirstOrDefaultAsync(cancellationToken);

           
            if (country == null)
                return ResponseResult<ContractResultDto>.Error(_localizer["COUNTRY_NOT_FOUND"]);

            var countryCode = country.CountryCode?.ToUpper() ?? "XX";
            // var countryCode = data.SchoolBranche.LKCountry?.CountryCode?.ToUpper() ?? "XX";
            var count = await _unitOfWork
                .Repository<SchoolContract>()
                .GetAllAsNoTracking(c =>
                    c.SchoolBranchesId == data.SchoolBrancheId &&
                    c.Created.Year == year)
                .CountAsync(cancellationToken);

            var contractNumber = $"CTR-{countryCode}-{year}-{(count + 1):D5}";

            // ── 3. حدد العملة ────────────────────────────────────
            var (currencyAr, currencyEn) = countryCode.Trim().ToUpper() switch
            {
                "EGY" => ("جنيه مصري", "Egyptian Pound"),
                "KSA" => ("ريال سعودي", "Saudi Riyal"),
                _ => ("عملة", "Currency")
            };
            // ← بعد ما جبت country
            var x = data;
            var nationality = await _unitOfWork
           .LKRepository<GradeX.Domain.Entities.LookUps.LKCountries>()
           .GetAllAsNoTracking(n => n.Id == x.Student.NationalityId)
           .FirstOrDefaultAsync(cancellationToken);
            // Debug: شوف كل حاجة مش null
            Console.WriteLine($"SchoolBranche: {x.SchoolBranche != null}");
            Console.WriteLine($"School: {x.SchoolBranche?.School != null}");
            Console.WriteLine($"AcademicSubSystemSchools: {x.SchoolBranche?.School?.AcademicSubSystemSchools != null}");
            Console.WriteLine($"SchoolContracts: {x.SchoolBranche?.SchoolContracts != null}");
            Console.WriteLine($"Grade: {x.Grade != null}");
            Console.WriteLine($"Student: {x.Student != null}");
            Console.WriteLine($"Parent: {x.Student?.Parent != null}");
            Console.WriteLine($"User: {x.Student?.Parent?.User != null}");
            Console.WriteLine($"lKCountries (User): {x.Student?.Parent?.User?.lKCountries != null}");
            Console.WriteLine($"Classroom: {x.Student?.Classroom != null}");
            Console.WriteLine($"Nationality: {nationality != null}");
            Console.WriteLine($"TuitionFees: {x.TuitionFees != null}");
            Console.WriteLine($"lKPaymentMethod: {x.lKPaymentMethod != null}");

            var contract = x.SchoolBranche.SchoolContracts.FirstOrDefault();

            // ── حساب الـ Total ──────────────────────────────────
            var tuition = x.TuitionFees.TuitionAmount;
            var paidServicesTotal = x.StudentAspplicationPaidService
                .Sum(p => p.TuitionFeesPaidService.Amount);

            var baseTotal = x.Total ?? 0;
            var adminFees = contract?.AdministrativeFees ?? 0;
            var vatRate = contract?.ValueAddedtax ?? 0;

            var adminAndBase = baseTotal + adminFees; // الأساس + الرسوم الإدارية
            var vatAmount = Math.Round(adminAndBase * (vatRate / 100m), 2); // الضريبة على المجموع
            var total = adminAndBase + vatAmount;   // الإجمالي النهائي

            // ── 4. ابني الـ DTO ──────────────────────────────────
            var contractData = new ContractDataDto
            {
                CountryCode = countryCode,
                Language = lang,
                ContractNumber = contractNumber,

                SchoolBranchId = x.SchoolBrancheId,
                SchoolName = lang.Localize(
                    x.SchoolBranche.School.NameAr ?? "",
                    x.SchoolBranche.School.NameEn ?? ""),
                LogoSchool = x.SchoolBranche.Logo ?? "",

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
                        TaxNumber = c.TaxNumber,
                        NationalAddress = c.NationalAddress,
                        RepresentativeName = c.RepresentativeName,
                        RepresentativePosition = c.RepresentativePosition,
                        RepresentativeDocument = c.RepresentativeDocument,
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

                    NationalityId = nationality.Id ,
                    NationalityName = lang.Localize(
                        nationality.ArabicName ?? "",
                        nationality.EnglishName ?? ""),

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
                    }).ToList()
            };

            // ── 5. ولّد الـ PDF ──────────────────────────────────
            var pdfPath = await _pdfService.GenerateContractPdfAsync(contractData);

            // ── 6. رجّع النتيجة ──────────────────────────────────
            return ResponseResult<ContractResultDto>.Success(
                new ContractResultDto
                {
                    ContractData = contractData,
                    PdfUrl = pdfPath
                },
                _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }
}