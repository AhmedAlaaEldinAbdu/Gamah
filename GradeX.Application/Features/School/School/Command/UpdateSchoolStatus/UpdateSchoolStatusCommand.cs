namespace GradeX.Application.Features.School.School.Command.UpdateSchoolStatus
{
    public class UpdateSchoolStatusCommand : IRequest<Ardalis.Result.Result<string>>
    {
        public Guid SchoolId { get; set; }
        public Domain.Enums.SchoolStatus SchoolStatus { get; set; }
    }

    public class UpdateSchoolStatusCommandHandler(IUnitOfWork _unitOfWork)
        : IRequestHandler<UpdateSchoolStatusCommand, Ardalis.Result.Result<string>>
    {
        public async Task<Ardalis.Result.Result<string>> Handle(UpdateSchoolStatusCommand request, CancellationToken cancellationToken)
        {
            var school = await _unitOfWork.Repository<Domain.Entities.School.School>()
                .GetByIdAsync(request.SchoolId);

            if (school == null)
                return Ardalis.Result.Result.NotFound("NOT_FOUND");

            if (request.SchoolStatus == Domain.Enums.SchoolStatus.Deleted)
            {
                school.IsDeleted = true;
                school.SchoolStatus = Domain.Enums.SchoolStatus.Deleted;
            }

            school.SchoolStatus = request.SchoolStatus;

            await _unitOfWork.Repository<Domain.Entities.School.School>().UpdateAsync(school);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return Ardalis.Result.Result.Success<string>("UPDATED_SUCCESSFULLY");
        }
    }
}
