namespace GradeX.Application.Features.School.School.Queries.GetAllSchoolBranch
{
    public class GetAllSchoolBranchQuery : IRequest<ResponseResult<List<SchoolBranchDto>>>
    { }
    public class GetAllSchoolBranchQueryHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
 : IRequestHandler<GetAllSchoolBranchQuery, ResponseResult<List<SchoolBranchDto>>>
    {
        public async Task<ResponseResult<List<SchoolBranchDto>>> Handle(
            GetAllSchoolBranchQuery request,
            CancellationToken cancellationToken)
        {
            var schoolBranches = await _unitOfWork
                .Repository<Domain.Entities.School.SchoolBranches>()
                .GetAllAsTracking()
                .Select(x => new SchoolBranchDto
                {
                    Id = x.Id,
                    NameAr = x.School.NameAr,
                    NameEn = x.School.NameEn
                })
                .ToListAsync(cancellationToken);

            if (!schoolBranches.Any())
            {
                return ResponseResult<List<SchoolBranchDto>>.Error(_localizer["NOT_FOUND"]);
            }

            return ResponseResult<List<SchoolBranchDto>>
                .Success(schoolBranches, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }
}

