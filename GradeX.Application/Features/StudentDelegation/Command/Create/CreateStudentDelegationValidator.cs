using System.Text.RegularExpressions;

namespace GradeX.Application.Features.StudentDelegation.Command.Create
{
    public class CreateStudentDelegationValidator : AbstractValidator<CreateStudentDelegationCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateStudentDelegationValidator(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> _localizer)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.Dto.FullName)
               .NotEmpty();

            RuleFor(x => x.Dto.OtherPersonName)
                .NotEmpty()
                .When(x => x.Dto.PersonType == DelegationPersonType.Other);

            RuleFor(x => x.Dto.CarPlateLetters)
                .NotEmpty()
                .When(x => x.Dto.PersonType == DelegationPersonType.Driver);

            RuleFor(x => x.Dto.CarPlateNumbers)
                .NotEmpty()
                .When(x => x.Dto.PersonType == DelegationPersonType.Driver);

            RuleFor(x => x.Dto.DrivingLicenseImagePath)
                .NotEmpty()
                .When(x => x.Dto.PersonType == DelegationPersonType.Driver);

            RuleFor(x => x.Dto.StudentId)
            .MustAsync(async (studentId, cancellation) =>
            {

                return await _unitOfWork.Repository<Domain.Entities.Students.Student>()
                    .GetAllNoTracking()
                    .AnyAsync(g => g.Id == studentId, cancellationToken: cancellation);
            }).WithMessage(_localizer["StudentNotFound"]);

            RuleFor(x => x.Dto.IdentityNumber)
                .NotEmpty()
                .WithMessage(_localizer["IdentityNumberIsRequired"])
                .MustAsync(async (command, identityNumber, cancellation) =>
                {
                    // جيب الطالب مع الـ Nationality (CountryCode)
                    var student = await _unitOfWork.Repository<Domain.Entities.Students.Student>()
                        .GetAllNoTracking()
                        .Include(s => s.Nationality)
                        .FirstOrDefaultAsync(s => s.Id == command.Dto.StudentId, cancellation);

                    // لو مفيش جنسية → نعدي (أو ترفضي، حسب البيزنس)
                    if (student?.Nationality == null)
                        return true;

                    var countryCode = student.Nationality.CountryCode?.ToUpper();

                    return countryCode switch
                    {
                        //السعودية: 10 أرقام يبدأ بـ 1 (مواطن) أو 2 (مقيم)
                        "KSA" => Regex.IsMatch(identityNumber, @"^[12]\d{9}$"),

                        //مصر: 14 رقم
                        "EGY" => Regex.IsMatch(identityNumber, @"^\d{14}$"),

                        //باقي الدول: 5 لـ 20 خانة أرقام وحروف
                        _ => Regex.IsMatch(identityNumber, @"^[a-zA-Z0-9]{5,20}$")
                    };
                })
                .WithMessage(_localizer["InvalidIdentityNumberForNationality"]);

            RuleFor(x => x.Dto.IdentityNumber)
            .NotEmpty()
            .WithMessage(_localizer["IdentityNumberIsRequired"])

            .Matches(@"^\d{14}$")
            .WithMessage(_localizer["TheIdentityNumberMustbe14Digits"]);

            When(x => x.Dto.DurationType == DelegationDurationType.Temporary, () =>
            {
                RuleFor(x => x.Dto.StartDate)
                    .NotNull()
                    .WithMessage(_localizer["StartDateIsRequiredForTemporaryDelegation"]);

                RuleFor(x => x.Dto.EndDate)
                    .NotNull()
                    .WithMessage(_localizer["EndDateIsRequiredForTemporaryDelegation"]);

                RuleFor(x => x)
                    .Must(x => x.Dto.EndDate > x.Dto.StartDate)
                    .WithMessage(_localizer["EndDateMustBeLaterThanStartDate"]);
            });

            When(x => x.Dto.DurationType == DelegationDurationType.Permanent, () =>
            {
                RuleFor(x => x.Dto.StartDate)
                    .Null()
                    .WithMessage(_localizer["StartDateShouldn'tBeProvidedForPermanentDelegation"]);

                RuleFor(x => x.Dto.EndDate)
                    .Null()
                    .WithMessage(_localizer["EndDateShouldn'tBeProvidedForPermanentDelegation"]);
            });

        }
    }
}
