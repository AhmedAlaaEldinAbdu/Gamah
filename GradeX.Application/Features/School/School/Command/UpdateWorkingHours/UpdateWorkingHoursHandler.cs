namespace GradeX.Application.Features.School.School.Command.UpdateWorkingHours
{
    public class UpdateWorkingHoursHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<UpdateWorkingHoursCommand, ResponseResult<Guid>>
    {
        public async Task<ResponseResult<Guid>> Handle(UpdateWorkingHoursCommand request, CancellationToken cancellationToken)
        {
            var branch = await _unitOfWork.Repository<Domain.Entities.School.SchoolBranches>().GetByIdAsync(request.SchoolBrancheId);

            if (branch == null)
            {
                return ResponseResult<Guid>.Error(_localizer["NOT_FOUND"]);
            }

            branch.WorkingHoursFrom = request.Request.WorkingHoursFrom;
            branch.WorkingHoursTo = request.Request.WorkingHoursTo;


            await _unitOfWork.Repository<SchoolBranches>().UpdateAsync(branch);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return ResponseResult<Guid>.Success(branch.Id, _localizer["UPDATED_SUCCESSFULLY"]);

        }
    }
}
