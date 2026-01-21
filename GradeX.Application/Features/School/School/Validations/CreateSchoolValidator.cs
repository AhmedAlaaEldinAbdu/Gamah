using GradeX.Application.Features.School.School.Command.CreateSchool;
using System.Text.RegularExpressions;

namespace GradeX.Application.Features.School.School.Validations
{
    public class CreateSchoolValidator : AbstractValidator<CreateSchoolCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateSchoolValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork=unitOfWork;

            // تحقق من عدم تكرار اسم المدرسة
                RuleFor(x => x.createSchoolDto)
                .MustAsync(async (dto, cancellation) =>
                {
                    var repository = _unitOfWork.Repository<Domain.Entities.School.School>();
                    var exists = await repository.GetAllNoTracking()
                    .AnyAsync(s => !s.IsDeleted &&
                    (s.NameAr == dto.NameAr || s.NameEn == dto.NameEn), cancellation);
                    return !exists;
                })
                .WithMessage(x =>
                $"A school with Name '{x.createSchoolDto.NameAr ?? x.createSchoolDto.NameEn}' already exists");

            RuleFor(x => x.createSchoolDto.NameAr)
                .NotEmpty().WithMessage("NAME_IS_REQUIRED")
                .Matches(@"^[\u0600-\u06FF\s]+$") 
                .WithMessage("NAME_MUST_BE_ARABIC");

            RuleFor(x => x.createSchoolDto.NameEn)
                .NotEmpty().WithMessage("NAME_IS_REQUIRED")
                .Matches(@"^[A-Za-z\s]+$") 
                .WithMessage("NAME_MUST_BE_ENGLISH");

            //التحقق من وجود AcademicSystemId
            RuleFor(x => x.createSchoolDto.AcademicSystemIds)
        .NotNull()
        .WithMessage("ACADEMIC_SYSTEM_IDS_REQUIRED")
        .Must(ids => ids != null && ids.Any())
        .WithMessage("ACADEMIC_SYSTEM_IDS_REQUIRED")
        .MustAsync(AcademicSystemsExist)
        .WithMessage(x => $"ACADEMIC_SYSTEM_IDS_NOT_FOUND: {string.Join(",", x.createSchoolDto.AcademicSystemIds ?? new List<Guid>())}");


            //التحقق من وجود ApplicationFeaturesId
            RuleFor(x => x.createSchoolDto.ApplicationFeaturesId)
                .MustAsync(ApplicationFeaturesExist)
                .WithMessage(x => $"ApplicationFeaturesId '{x.createSchoolDto.ApplicationFeaturesId}' NOT_FOUND");

            //التحقق من وجود LKFacilitiesId في كل مرفق من مرافق المدرسة
            RuleForEach(x => x.createSchoolDto.Facilities)
              .ChildRules(facility =>
              {
                  // Seed facility must exist
                  facility.RuleFor(f => f.Id)
                      .MustAsync(async (id, cancellation) => id == null || await LkFacalitiesExists(id.Value, cancellation))
                      .WithMessage(f => $"LKFacilitiesId '{f.Id}' NOT_FOUND");

                  // Arabic Name
                  facility.RuleFor(f => f.ArabicName)
                      .Matches(@"^[\u0600-\u06FF\s]+$").WithMessage("Name in Arabic must be written in Arabic.");

                  // English Name
                  facility.RuleFor(f => f.EnglishName)
                      .Matches(@"^[A-Za-z\s]+$").WithMessage("Name in English must be written in English.");
              });

            //التحقق من وجود LKCountryId في كل فرع من فروع المدرسة
            RuleForEach(x => x.createSchoolDto.SchoolBranches)
                .MustAsync(async (branch, cancellation) =>
                await CountryExists(branch.LKCountryId, cancellation))
                .WithMessage(b => $"LKCountryId '{b.createSchoolDto.SchoolBranches.Select(b => b.LKCountryId)}' NOT_FOUND");

            RuleFor(x => x.createSchoolDto.FoundingDate)
               .LessThanOrEqualTo(DateTime.UtcNow)
               .WithMessage("FoundingDate cannot be in the future.");
            //IBAN حسب كل دولة
            RuleFor(x => x.createSchoolDto.FinancialData.IBAN)
             .NotEmpty().WithMessage("IBAN is required.")
             .MustAsync(ValidateIbanByCountries)
             .WithMessage("Invalid IBAN format for the provided countries.")
             .MustAsync(async (command, iban, cancellation) =>
             {
                 var repo = _unitOfWork.Repository<Domain.Entities.School.School>();
                 var exists = await repo.GetAllNoTracking()
                     .AnyAsync(s => !s.IsDeleted &&
                                    s.FinancialData != null &&
                                    s.FinancialData.IBAN == iban, cancellation);

                 return !exists;
             })
             .WithMessage("This IBAN is already used by another school.");


            //AccountNumber
            RuleFor(x => x.createSchoolDto.FinancialData.AccountNumber)
                .NotEmpty().WithMessage("AccountNumber is required.")
                .Matches(@"^\d{6,20}$").WithMessage("AccountNumber must contain only digits (6-20 length).");
            //Email
            RuleFor(x => x.createSchoolDto.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid Email format.");
            //Website
            RuleFor(x => x.createSchoolDto.WebSite)
                .Matches(@"^(http|https)://").WithMessage("Website must start with http:// or https://");
            //الرقم حسب كل دولة
            RuleFor(x => x.createSchoolDto.PhoneNumber)
                .NotEmpty().WithMessage("Phone number is required.")
                .MustAsync(ValidatePhoneByCountry)
                .WithMessage("Invalid phone number format");

            RuleFor(x => x)
                .Must(IsUniqueNameCombination)
                .WithMessage("The combination of NameAr and NameEn must be unique.");

        }

        private async Task<bool> AcademicSystemsExist(List<Guid> ids, CancellationToken cancellationToken)
        {
            if (ids == null || ids.Count == 0)
                return true; // أو false حسب منطقك (لو عايزها mandatory خليك مع NotEmpty فوق)

            var uniqueIds = ids.Distinct().ToList();

            var existingCount = await _unitOfWork
                .Repository<Domain.Entities.Education.AcademicSystem>()
                .GetAllNoTracking()
                .Where(x => !x.IsDeleted && uniqueIds.Contains(x.Id))
                .CountAsync(cancellationToken);

            return existingCount == uniqueIds.Count;
        }

        private async Task<bool> LkFacalitiesExists(Guid id, CancellationToken cancellationToken)
        {
            return await _unitOfWork
                .LKRepository<Domain.Entities.LookUps.LKFacilities>()
                .GetAllNoTracking()
                .AnyAsync(x => x.Id == id && !x.IsDeleted, cancellationToken);
        }
        private async Task<bool> ApplicationFeaturesExist(List<Guid> ids, CancellationToken cancellationToken)
        {
            if (ids == null || !ids.Any())
                return true;

            var existingIds = await _unitOfWork
                .LKRepository<Domain.Entities.LookUps.LKApplicationFeatures>()
                .GetAllNoTracking()
                .Where(x => !x.IsDeleted && ids.Contains(x.Id))
                .Select(x => x.Id)
                .ToListAsync(cancellationToken);

            return ids.All(id => existingIds.Contains(id));
        }
        private async Task<bool> CountryExists(Guid id, CancellationToken cancellationToken)
        {
            return await _unitOfWork
                .LKRepository<Domain.Entities.LookUps.LKCountries>()
                .GetAllNoTracking()
                .AnyAsync(x => x.Id == id && !x.IsDeleted, cancellationToken);
        }
        private async Task<bool> ValidateIbanByCountries(CreateSchoolCommand command, string iban, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(iban))
                return false;

            var countryIds = command.createSchoolDto.SchoolBranches.Select(b => b.LKCountryId).Distinct().ToList();

            var countryCodes = await _unitOfWork
                .LKRepository<Domain.Entities.LookUps.LKCountries>()
                .GetAllNoTracking()
                .Where(c => countryIds.Contains(c.Id))
                .Select(c => c.CountryCode)
                .ToListAsync(cancellationToken);

            foreach (var code in countryCodes)
            {
                if (!IsValidIbanForCountry(code, iban))
                    return false;
            }

            return true;
        }
        private bool IsValidIbanForCountry(string countryCode, string iban)
        {
            iban = iban?.Replace(" ", "").ToUpper();
            if (string.IsNullOrEmpty(iban))
                return false;

            return countryCode switch
            {
                "EGY" => Regex.IsMatch(iban, @"^EG\d{27}$"), // مصر
                "KSA" => Regex.IsMatch(iban, @"^SA\d{22}$"), // السعودية
                _ => Regex.IsMatch(iban, @"^[A-Z]{2}\d{2}[A-Z0-9]{11,30}$")
            };
        }
        private async Task<bool> ValidatePhoneByCountry(CreateSchoolCommand command, string phone, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return false;

            var countryIds = command.createSchoolDto.SchoolBranches.Select(b => b.LKCountryId).Distinct().ToList();

            var countryCodes = await _unitOfWork
                .LKRepository<Domain.Entities.LookUps.LKCountries>()
                .GetAllNoTracking()
                .Where(c => countryIds.Contains(c.Id))
                .Select(c => c.CountryCode)
                .ToListAsync(cancellationToken);

            foreach (var code in countryCodes)
            {
                if (IsValidPhoneForCountry(code, phone))
                    return true;
            }

            return false;
        }
        private bool IsValidPhoneForCountry(string countryCode, string phone)
        {
            phone = phone.Replace(" ", "").Trim();

            return countryCode switch
            {
                "EGY" => Regex.IsMatch(phone, @"^(\+20|0)?1[0-2,5]\d{8}$"),
                "KSA" => Regex.IsMatch(phone, @"^(\+966|0)?5\d{8}$"),
                _ => Regex.IsMatch(phone, @"^\+?\d{7,15}$")                // fallback عام
            };
        }
        private bool IsUniqueNameCombination(CreateSchoolCommand command)
        {
            var repository = _unitOfWork.LKRepository<Domain.Entities.LookUps.LKFacilities>();

            var facilities = repository.GetAllNoTracking()
                .Where(x => !x.IsDeleted)
                .AsEnumerable(); // هنا التحويل لل memory

            var duplicate = facilities.FirstOrDefault(x =>
                command.createSchoolDto.Facilities.Any(f =>
                    f.ArabicName == x.ArabicName || f.EnglishName == x.EnglishName));

            return duplicate == null;
        }
    }
}
