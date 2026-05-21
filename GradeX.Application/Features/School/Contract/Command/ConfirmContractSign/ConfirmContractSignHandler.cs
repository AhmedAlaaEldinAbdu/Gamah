using GradeX.Application.Features.School.Contract.Contract.Dto;
using GradeX.Application.Features.School.Contract.Dto;
using GradeX.Application.Helpers.Services;
using GradeX.Domain.Entities.Parents;

namespace GradeX.Application.Features.School.Contract.Command.ConfirmContractSign
{
    public class ConfirmContractSignHandler(
    IUnitOfWork _unitOfWork,
    IStringLocalizer<SharedResource> _localizer,
    ICurrentLanguage _currentLanguage,
    IOTPService _otpService,
    IPdfService _pdfService,
    UrlHelperService _urlHelper)
    : IRequestHandler<ConfirmContractSignCommand, ResponseResult<ContractResultDto>>
    {
        public async Task<ResponseResult<ContractResultDto>> Handle(ConfirmContractSignCommand request, CancellationToken cancellationToken)
        {
            // ── جيب بيانات الطالب ───────────────────────────
            var data = await _unitOfWork
                .Repository<Domain.Entities.Students.StudentApplication>()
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

            var parentEntity = data.Student.Parent;

            var existingContract = parentEntity.ParentContracts
                .FirstOrDefault(c => c.StudentId == request.StudentId);

            if (existingContract?.IsSigned == true)
                return ResponseResult<ContractResultDto>.Error(_localizer["CONTRACT_ALREADY_SIGNED"]);

            // ── Verify OTP ───────────────────────────────────
            var parent = data.Student.Parent.User;

            var otpResult = await _otpService.OtpConsumptionAsync(
                parent.PhoneNumber,
                parent.CountryCode,
                request.Otp);

            if (!otpResult.IsSuccess)
                return ResponseResult<ContractResultDto>.Error(
                    _localizer[otpResult.Errors.First()]);

            var lang = _currentLanguage.Language;

            var country = await _unitOfWork
                .LKRepository<LKCountries>()
                .GetAllAsNoTracking(c => c.Id == data.SchoolBranche.LKCountryId)
                .FirstOrDefaultAsync(cancellationToken);

            if (country == null)
                return ResponseResult<ContractResultDto>.Error(_localizer["COUNTRY_NOT_FOUND"]);

            var countryCode = country.CountryCode?.ToUpper() ?? "XX";
            var year = DateTime.Now.Year;
            var shortStudentId = data.StudentId.ToString("N")[..8].ToUpper();
            var contractNumber = $"CTR-{countryCode}-{year}-{shortStudentId}";

            var (currencyAr, currencyEn) = countryCode.Trim().ToUpper() switch
            {
                "EGY" => ("جنيه مصري", "Egyptian Pound"),
                "KSA" => ("ريال سعودي", "Saudi Riyal"),
                _ => ("عملة", "Currency")
            };

            var nationality = await _unitOfWork
                .LKRepository<LKCountries>()
                .GetAllAsNoTracking(n => n.Id == data.Student.NationalityId)
                .FirstOrDefaultAsync(cancellationToken);

            var contract = data.SchoolBranche.SchoolContracts.FirstOrDefault();
            var baseTotal = data.Total ?? 0;
            var adminFees = contract?.AdministrativeFees ?? 0;
            var vatRate = contract?.ValueAddedtax ?? 0;
            var adminAndBase = baseTotal + adminFees;
            var vatAmount = Math.Round(adminAndBase * (vatRate / 100m), 2);
            var total = adminAndBase + vatAmount;

            // ── بيانات التوقيع ───────────────────────────────
            var signedAt = DateTime.UtcNow;
            var signatureData = new SignatureDto
            {
                SignerName = parent.FullName,
                SignedAt = signedAt,
                IsSigned = true
            };

            // ── QR Base64 ────────────────────────────────────
            var studentFirstName = data.Student.FirstName ?? "Student";
            var safeName = string.Concat(
                studentFirstName.Where(c => !Path.GetInvalidFileNameChars().Contains(c)));

            var contractRelativePath = $"PdfFolder/SchoolBranch/{data.SchoolBrancheId}/{contractNumber}_{safeName}.pdf";
            var verificationUrl = _urlHelper.ToFullUrl(contractRelativePath);
            var qrBase64 = PdfService.GenerateQrBase64(verificationUrl);

            // ── DTO مع التوقيع ────────────────────────────────
            var contractData = ContractDataBuilder.Build(
                data, lang, country, countryCode, contractNumber,
                currencyAr, currencyEn, nationality, contract,
                adminFees, vatRate, vatAmount, total, signatureData, contractDate: signedAt);

            contractData.IsAlreadySigned = false;
            contractData.QrCodeBase64 = qrBase64;

            // ── Generate PDF ──────────────────────────────────
            var pdfPath = await _pdfService.GenerateContractPdfAsync(contractData);

            if (existingContract == null)
            {
                existingContract = new ParentContract
                {
                    ParentId = parentEntity.Id,
                    StudentId = request.StudentId
                };
                parentEntity.ParentContracts.Add(existingContract);
            }

            existingContract.IsSigned = true;
            existingContract.SignedAt = signedAt;
            existingContract.ContractPdfUrl = pdfPath;
            existingContract.ContractNumber = contractNumber;

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return ResponseResult<ContractResultDto>.Success(
                new ContractResultDto
                {
                    ContractData = contractData,
                    PdfUrl = _urlHelper.ToFullUrl(pdfPath)
                }, _localizer["CONTRACT_SIGNED_SUCCESSFULLY"]);
        }
    }
}