using Ardalis.Result;
using GradeX.Application.Features.Education.Grade.Dtos;

namespace GradeX.Application.Features.Education.Grade.Queries.GetAllGrades
{
    public class GetAllGradesQuery : IRequest<Result<GetlAllGradeResponse>>
    {
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public string? NameAr { get; set; }
        public string? NameEn { get; set; }
        public Guid? AcdemicSubsystemId { get; set; }
        public Guid? AcdemicsystemId { get; set; }
        public Guid SchoolBranchId { get; set; }
    }

    public class GetAllGradesQueryHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetAllGradesQuery, Result<GetlAllGradeResponse>>
    {
        public async Task<Result<GetlAllGradeResponse>> Handle(GetAllGradesQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();
            var academicsubSystemIds = new List<Guid>();

          
                academicsubSystemIds = _unitOfWork
                    .Repository<SchoolBranches>()
                    .GetAllAsNoTracking(x => x.Id == request.SchoolBranchId)
                    .SelectMany(x => x.School.AcademicSubSystemSchools)
                    .Select(x => x.AcademicSubSystemId)
                    .Distinct()
                    .ToList();

                // ✅ لو مفيش IDs يبقى الفرع مش موجود/مش مرتبط (حسب تصميمك)
                if (!academicsubSystemIds.Any())
                    return Result<GetlAllGradeResponse>.Error(_localizer["SCHOOL_BRANCH_NOT_FOUND"]);
            


            var grades = _unitOfWork.Repository<Domain.Entities.Education.Grade>()
         .GetAll(
             where: g =>
                 (string.IsNullOrEmpty(request.NameAr) || g.NameAr.Contains(request.NameAr)) &&
                 (string.IsNullOrEmpty(request.NameEn) || g.NameEn.Contains(request.NameEn)) &&
                 (!request.AcdemicSubsystemId.HasValue || g.AcademicSubSystemId == request.AcdemicSubsystemId.Value) &&
                 (!request.AcdemicsystemId.HasValue ||
                     g.AcademicSubSystem.AcademicsystemSubSystems.Any(a => a.AcademicSystemId == request.AcdemicsystemId.Value))
                     && (!academicsubSystemIds.Any() || academicsubSystemIds.Contains(g.AcademicSubSystemId)),


             pageNumber: request.PageIndex,
             pageSize: request.PageSize,
             ref pagination,
             orderBy: g => g.Created,
             descending: false
         ).Select(x => new GetAllGradeDto
         {
             Id = x.Id,
             age = x.age,
             classroomCount= x.Classrooms.Count(),
             ClassroomPrecentage = x.Classrooms.Any() ? (int)((double)x.Classrooms.Count() / 8 * 100) : 0,
             NameAr = x.NameAr,
             CreatedDate = x.Created,
             NameEn = x.NameEn,
             AcademicSubSystemGradeId = x.AcademicSubSystemId,
             LKSchoolStageId = x.LKSchoolStageId,
             LKSchoolStageNameAr=x.LKSchoolStage.ArabicName,
             LKSchoolStageNameEn=x.LKSchoolStage.EnglishName,
             AcademicSubSystemGradeDto = x.AcademicSubSystem == null
        ? null
        : new AcademicSubSystemGradeDto
        {
            Id = x.AcademicSubSystem.Id,
            NameAr = x.AcademicSubSystem.NameAr,
            NameEn = x.AcademicSubSystem.NameEn
        },

             AcademicSystemsDto = x.AcademicSubSystem != null
        ? x.AcademicSubSystem.AcademicsystemSubSystems
            .Where(a => a.AcademicSystem != null)
            .Select(a => new AcademicSystemsGradeDto
            {
                Id = a.AcademicSystem.Id,
                NameAr = a.AcademicSystem.NameAr,
                NameEn = a.AcademicSystem.NameEn
            })
            .ToList()
        : new List<AcademicSystemsGradeDto>()
         })
.ToList();


            if (!grades.Any())
                return Result<GetlAllGradeResponse>.Error(_localizer["NOT_FOUND"]);



            var response = new GetlAllGradeResponse
            {
                gradeDtos = grades,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return Result<GetlAllGradeResponse>.Success(response, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }
}