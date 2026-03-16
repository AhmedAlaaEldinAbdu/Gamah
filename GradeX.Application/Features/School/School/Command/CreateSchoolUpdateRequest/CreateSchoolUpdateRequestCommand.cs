namespace GradeX.Application.Features.School.School.Command.CreateSchoolUpdateRequest
{
    public class CreateSchoolUpdateRequestCommand : IRequest<Ardalis.Result.Result<string>>
    {
        public Guid SchoolId { get; set; }
        public string RequestText { get; set; }
    }
    public class CreateSchoolUpdateRequestCommandHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<CreateSchoolUpdateRequestCommand, Ardalis.Result.Result<string>>
    {
        public async Task<Ardalis.Result.Result<string>> Handle(CreateSchoolUpdateRequestCommand request, CancellationToken cancellationToken)
        {
            var school = await _unitOfWork.Repository<Domain.Entities.School.School>()
                .GetByIdAsync(request.SchoolId);
            if (school == null)
                return Ardalis.Result.Result.NotFound(_localizer["NOT_FOUND"]);

            if (string.IsNullOrWhiteSpace(request.RequestText))
                return Ardalis.Result.Result.Error(_localizer["REQUESTTEXT_REQUIRED"]);

            var updateRequest = new Domain.Entities.School.SchoolUpdateRequest
            {
                SchoolId = request.SchoolId,
                RequestText = request.RequestText
            };

            await _unitOfWork.Repository<Domain.Entities.School.SchoolUpdateRequest>().AddAsync(updateRequest);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();
            return Ardalis.Result.Result.Success<string>(_localizer[_localizer["ADDED_SUCCESSFULY"]]);
        }
    }
}
