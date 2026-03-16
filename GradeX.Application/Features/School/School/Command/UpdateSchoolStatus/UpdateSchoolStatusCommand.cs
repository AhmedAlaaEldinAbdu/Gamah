namespace GradeX.Application.Features.School.School.Command.UpdateSchoolStatus
{
    public class UpdateSchoolStatusCommand : IRequest<Ardalis.Result.Result<string>>
    {
        public Guid SchoolId { get; set; }
        public Domain.Enums.SchoolStatus SchoolStatus { get; set; }
        public string? RejectionReason { get; set; }
    }

    public class UpdateSchoolStatusCommandHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<UpdateSchoolStatusCommand, Ardalis.Result.Result<string>>
    {
        public async Task<Ardalis.Result.Result<string>> Handle(UpdateSchoolStatusCommand request, CancellationToken cancellationToken)
        {
            var school = await _unitOfWork.Repository<Domain.Entities.School.School>()
                .GetByIdAsync(request.SchoolId);

            if (school == null)
                return Ardalis.Result.Result.NotFound(_localizer["NOT_FOUND"]);

            if (request.SchoolStatus == Domain.Enums.SchoolStatus.Reject && string.IsNullOrWhiteSpace(request.RejectionReason))
                return Ardalis.Result.Result.Error(_localizer["REJECTIONREASON_REQUIRED"]);

            (school.SchoolStatus, school.IsDeleted, school.RejectionReason) = request.SchoolStatus switch
            {
                Domain.Enums.SchoolStatus.Deleted => (Domain.Enums.SchoolStatus.Deleted, true, null),
                Domain.Enums.SchoolStatus.Reject => (Domain.Enums.SchoolStatus.Reject, false, request.RejectionReason),
                _ => (request.SchoolStatus, false, null)
            };

            await _unitOfWork.Repository<Domain.Entities.School.School>().UpdateAsync(school);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return Ardalis.Result.Result.Success<string>(_localizer["UPDATED_SUCCESSFULLY"]);
        }
    }
}
