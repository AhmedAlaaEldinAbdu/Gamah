using GradeX.Application.Features.School.ApplicationsJobAdvertisement.Dto;
using GradeX.Application.Features.School.Contract.Dto;
using GradeX.Domain.Entities.School.Contracts;
using Microsoft.CodeAnalysis.Operations;
using NPOI.SS.Formula.Functions;

namespace GradeX.Application.Features.School.Contract.Query.GetByStudentId
{
    public class GetContractByStudentIdHandler(
    IUnitOfWork _unitOfWork,
    IStringLocalizer<SharedResource> _localizer,
    ICurrentLanguage _currentLanguage)
    : IRequestHandler<GetContractByStudentIdQuery, ResponseResult<ContractDataDto>>
    {
        public async Task<ResponseResult<ContractDataDto>> Handle(GetContractByStudentIdQuery request, CancellationToken cancellationToken)
        {
            var lang = _currentLanguage.Language;

            var data = await _unitOfWork.Repository<Domain.Entities.Students.StudentApplication>()
                .GetAllAsNoTracking(s => s.StudentId == request.StudentId)
                .Select(x => new
                {
                    Entity = x,
                    BranchId = x.SchoolBrancheId,
                    Branch = x.SchoolBranche
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (data == null)
                return ResponseResult<ContractDataDto>.Error(_localizer["NOT_FOUND"]);


            #region GeneratContractNumber
            var year = DateTime.Now.Year;

            var countryCode = data.Branch.LKCountry.CountryCode?.ToUpper() ?? "XX";

            var count = await _unitOfWork.Repository<SchoolContract>()
                .GetAllAsNoTracking(c =>
                    c.SchoolBranchesId == data.BranchId &&
                    c.Created.Year == year)
                .CountAsync();

            var sequence = (count + 1).ToString("D5");

            var contractNumber = $"CTR-{countryCode}-{year}-{sequence}";
            #endregion

            var x = data.Entity;

            #region Currency Arabic / English
            string currencyAr = "";
            string currencyEn = "";

            switch (x.SchoolBranche.LKCountry.CountryCode)
            {
                case "EG":
                    currencyAr = "جنيه مصري";
                    currencyEn = "Egyptian Pound";
                    break;

                case "SA":
                    currencyAr = "ريال سعودي";
                    currencyEn = "Saudi Riyal";
                    break;

                default:
                    currencyAr = "عملة";
                    currencyEn = "Currency";
                    break;
            }
            #endregion

            var total = x.Total ?? 0; //اجمالي الرسوم

            var result = new ContractDataDto
            {
                ContractNumber = contractNumber,

                SchoolBranchId = x.SchoolBrancheId,
                SchoolName = lang.Localize(
                    x.SchoolBranche.School.NameAr ?? "",
                    x.SchoolBranche.School.NameEn ?? ""),

                Place = lang.Localize(
                    x.SchoolBranche.LKCountry.ArabicName ?? "",
                    x.SchoolBranche.LKCountry.EnglishName ?? ""),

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
                    StudentName = $"{x.Student.FirstName} {x.Student.SecondName} {x.Student.ThirdName} {x.Student.FourthName}",

                    ClassroomId = x.Student.ClassroomId ?? Guid.Empty,
                    ClassroomName = lang.Localize(
                        x.Student.Classroom.Name ?? "",
                        x.Student.Classroom.NameEn ?? ""),

                    NationalityId = x.Student.NationalityId,
                    NationalityName = lang.Localize(
                        x.Student.Nationality.ArabicName ?? "",
                        x.Student.Nationality.EnglishName ?? ""),

                    StudentNationalId = x.Student.StudentNationalId,
                    HasDisability = x.Student.HasDisability,
                },

                FinancialDataAndPaymentMethod = new FinancialDataAndPaymentMethodDto
                {
                    TuitionFeesId = x.TuitionFeesId,
                    TuitionAmount = x.TuitionFees.TuitionAmount,

                    AdministrativeFees = x.SchoolBranche.SchoolContracts
                        .Select(c => c.AdministrativeFees)
                        .FirstOrDefault(),
                    ValueAddedtax = x.SchoolBranche.SchoolContracts
                        .Select(c => c.ValueAddedtax)
                        .FirstOrDefault(),

                    TotalNumber = x.Total ?? 0,
                    TotalText = lang.Localize(
                    $"{NumberToWordsHelper.Convert(x.Total, true)} {currencyAr} فقط لا غير",
                    $"{NumberToWordsHelper.Convert(x.Total, false)} {currencyEn} only"),

                    lKPaymentMethodId = x.lKPaymentMethodId,
                    lKPaymentMethodName = lang.Localize(
                        x.lKPaymentMethod.ArabicName ?? "", 
                        x.lKPaymentMethod.EnglishName ?? ""),

                    FinancialDataStudentPaidService = x.StudentAspplicationPaidService
                    .Select( p => new FinancialDataStudentPaidServiceDto
                    {
                        TuitionFeesPaidServiceId = p.TuitionFeesPaidServiceId,
                        TuitionFeesPaidServiceName = lang.Localize(
                            p.TuitionFeesPaidService.NameAr ?? "",
                            p.TuitionFeesPaidService.NameEn ?? "")
                    }).ToList(),
                },
                PaymentDetailsAndDueDate = new PaymentDetailsAndDueDateDto
                {
                    InstallmentPlanId = x.InstallmentPlanId,

                    Installments = x.InstallmentPlan.Installments
                    .OrderBy(i => i.DueDate)
                    .Select(i => new InstallmentItemDto
                    {
                        DueDate = i.DueDate,
                        Percentage = i.Percentage,

                       // Value = Math.Round(total * (i.Percentage / 100m), 2)
                    })
                    .ToList()
                }
            };

            return ResponseResult<ContractDataDto>.Success(result, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }
}
