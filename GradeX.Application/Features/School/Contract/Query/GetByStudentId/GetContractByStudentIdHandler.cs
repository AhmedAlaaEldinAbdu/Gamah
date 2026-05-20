using GradeX.Application.Features.School.Contract.Contract.Dto;
using GradeX.Application.Features.School.Contract.Dto;
using GradeX.Application.Features.School.Contract.Query.GetByStudentId;
using GradeX.Application.Helpers.Services;

public class GetContractByStudentIdHandler(
    IUnitOfWork _unitOfWork,
    IStringLocalizer<SharedResource> _localizer,
    ICurrentLanguage _currentLanguage,
    IPdfService _pdfService,
    UrlHelperService _urlHelper)
    : IRequestHandler<GetContractByStudentIdQuery, ResponseResult<ContractResultDto>>
{
    public async Task<ResponseResult<ContractResultDto>> Handle(
        GetContractByStudentIdQuery request,
        CancellationToken cancellationToken)
    {
        var lang = _currentLanguage.Language;

        // ── جيب بيانات الطالب ───────────────────────────
        var data = await _unitOfWork
            .Repository<GradeX.Domain.Entities.Students.StudentApplication>()
            .GetAllAsTracking(s =>
                s.StudentId == request.StudentId &&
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
            .Include(x => x.Student).ThenInclude(s => s.Parent)
                .ThenInclude(p => p.ParentContracts) 
            .Include(x => x.Student).ThenInclude(s => s.Classroom)
            .Include(x => x.Student).ThenInclude(s => s.Nationality)
            .Include(x => x.TuitionFees)
            .Include(x => x.lKPaymentMethod)
            .Include(x => x.StudentApplicationBooks)
                .ThenInclude(p => p.Book)
            .Include(x => x.StudentAspplicationPaidService)
                .ThenInclude(p => p.TuitionFeesPaidService)
            .Include(x => x.InstallmentPlan).ThenInclude(i => i.Installments)
            .FirstOrDefaultAsync(cancellationToken);

        if (data == null)
            return ResponseResult<ContractResultDto>.Error(_localizer["NOT_FOUND"]);

        var contract = data.SchoolBranche.SchoolContracts.FirstOrDefault();

        if (contract == null)
            return ResponseResult<ContractResultDto>.Error(
                _localizer["SCHOOL_CONTRACT_DATA_MISSING"]);

        // ── جيب بيانات الدولة ───────────────────────────
        var country = await _unitOfWork
            .LKRepository<GradeX.Domain.Entities.LookUps.LKCountries>()
            .GetAllAsNoTracking(c => c.Id == data.SchoolBranche.LKCountryId)
            .FirstOrDefaultAsync(cancellationToken);

        if (country == null)
            return ResponseResult<ContractResultDto>.Error(_localizer["COUNTRY_NOT_FOUND"]);

        var countryCode = country.CountryCode?.ToUpper() ?? "XX";
        var shortStudentId = data.StudentId.ToString("N")[..8].ToUpper();
        var contractNumber = $"CTR-{countryCode}-{DateTime.Now.Year}-{shortStudentId}";

        var (currencyAr, currencyEn) = countryCode.Trim().ToUpper() switch
        {
            "EGY" => ("جنيه مصري", "Egyptian Pound"),
            "KSA" => ("ريال سعودي", "Saudi Riyal"),
            _ => ("عملة", "Currency")
        };

        var nationality = await _unitOfWork
            .LKRepository<GradeX.Domain.Entities.LookUps.LKCountries>()
            .GetAllAsNoTracking(n => n.Id == data.Student.NationalityId)
            .FirstOrDefaultAsync(cancellationToken);

        var baseTotal = data.Total ?? 0;
        var adminFees = contract?.AdministrativeFees ?? 0;
        var vatRate = contract?.ValueAddedtax ?? 0;
        var adminAndBase = baseTotal + adminFees;
        var vatAmount = Math.Round(adminAndBase * (vatRate / 100m), 2);
        var total = adminAndBase + vatAmount;

        // ── اسم الطالب الأول عشان اسم الملف ──────────────
        var studentFirstName = data.Student.FirstName ?? "Student";
        var safeName = string.Concat(
            studentFirstName.Where(c => !Path.GetInvalidFileNameChars().Contains(c)));

        var contractRelativePath = $"PdfFolder/SchoolBranch/{data.SchoolBrancheId}/{contractNumber}_{safeName}.pdf";
        var verificationUrl = _urlHelper.ToFullUrl(contractRelativePath);
        var qrBase64 = PdfService.GenerateQrBase64(verificationUrl);

        var parentContract = data.Student.Parent.ParentContracts
            .FirstOrDefault(c => c.StudentId == request.StudentId);

        // ── لو العقد اتوقع قبل كده ──────────────────────
        if (parentContract?.IsSigned == true && parentContract.SignedAt.HasValue)
        {
            var signatureData = new SignatureDto
            {
                SignerName = data.Student.Parent.User.FullName,
                SignedAt = parentContract.SignedAt.Value,        
                IsSigned = true
            };

            var signedContractData = ContractDataBuilder.Build(
                data, lang, country, countryCode, contractNumber,
                currencyAr, currencyEn, nationality, contract,
                adminFees, vatRate, vatAmount, total,
                signatureData,
                contractDate: parentContract.SignedAt.Value);     

            signedContractData.IsAlreadySigned = true;
            signedContractData.QrCodeBase64 = qrBase64;

            var signedPdfPath = await _pdfService.GenerateContractPdfAsync(signedContractData);

            return ResponseResult<ContractResultDto>.Success(
                new ContractResultDto
                {
                    ContractData = signedContractData,
                    PdfUrl = _urlHelper.ToFullUrl(signedPdfPath)
                }, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }

        // ── عقد لسه مش متوقع ────────────────────────────
        var contractData = ContractDataBuilder.Build(
            data, lang, country, countryCode, contractNumber,
            currencyAr, currencyEn, nationality, contract,
            adminFees, vatRate, vatAmount, total,
            contractDate: null);

        contractData.QrCodeBase64 = qrBase64;

        var pdfPath = await _pdfService.GenerateContractPdfAsync(contractData);

        return ResponseResult<ContractResultDto>.Success(
            new ContractResultDto
            {
                ContractData = contractData,
                PdfUrl = _urlHelper.ToFullUrl(pdfPath)
            }, _localizer["RETRIEVED_SUCCESSFULLY"]);
    }
}