namespace GradeX.Application.Features.Teachers.JobAdvertisement.ApplyForJobAdvertisment.Command.Post
{
    public class ApplyForJobAdvertismentValidator : AbstractValidator<ApplyForJobAdvertismentCommand>
    {
        public ApplyForJobAdvertismentValidator(IUnitOfWork unitOfWork, ICurrentUser _currentUser, IStringLocalizer<SharedResource> _localizer)
        {
            RuleFor(x => x.Dto.JobAdvertismentId)
                .NotEmpty()
                .WithMessage(_localizer[_localizer["JOB_ADVERTISMENT_ID_IS_REQUIRED"]])
                .MustAsync(async (id, cancellation) =>
                {
                    var exists = await unitOfWork
                        .Repository<Domain.Entities.School.JobAdvertisement>()
                        .GetAllAsNoTracking(j => j.Id == id)
                        .AnyAsync(cancellation);

                    return exists;
                })
                .WithMessage(_localizer[_localizer["JOB_ADVERTISMENT_NOT_FOUND"]]);

            RuleFor(x => x.Dto.JobAdvertismentId)
                .MustAsync(async (jobId, cancellation) =>
                {
                    var teacherId = _currentUser.Id;

                    var alreadyApplied = await unitOfWork
                        .Repository<ApplicationsJobAdvertisement>()
                        .GetAllAsNoTracking(a => a.JobAdvertisementId == jobId
                                                  && a.Teacher.UserId == teacherId.ToString())
                        .AnyAsync(cancellation);

                    return !alreadyApplied;
                })
                .WithMessage(_localizer["YOU_HAVE_ALREADY_APPLIED_FOR_THIS_JOB"]);


            RuleFor(x => x)
                .Custom((x, context) =>
                {
                    if (x.Dto.NoticePeriod == NoticePeriod.DeterminDate)
                    {
                        if (!x.Dto.NoticePeriodDate.HasValue)
                        {
                            context.AddFailure(_localizer["NOTICE_PERIOD_DATE_IS_REQUIRED"]);
                        }
                        else if (x.Dto.NoticePeriodDate.Value.Date < DateTime.UtcNow.Date)
                        {
                            context.AddFailure(_localizer["NOTICE_PERIOD_DATE_CANNOT_BE_IN_THE_PAST"]);
                        }
                    }

                    if (!x.Dto.UseProfileResume && x.Dto.ResumeFile == null)
                    {
                        context.AddFailure(_localizer["RESUME_FILE_IS_REQUIRED"]);
                    }
                });
        }
    }
}