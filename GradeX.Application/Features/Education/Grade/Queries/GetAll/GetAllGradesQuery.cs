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
    }

    public class GetAllGradesQueryHandler(IUnitOfWork _unitOfWork) : IRequestHandler<GetAllGradesQuery, Result<GetlAllGradeResponse>>
    {
        public async Task<Result<GetlAllGradeResponse>> Handle(GetAllGradesQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();

            var grades = _unitOfWork.Repository<Domain.Entities.Education.Grade>()
         .GetAll(
             where: g =>
                 (string.IsNullOrEmpty(request.NameAr) || g.NameAr.Contains(request.NameAr)) &&
                 (string.IsNullOrEmpty(request.NameEn) || g.NameEn.Contains(request.NameEn)) &&
                 (!request.AcdemicSubsystemId.HasValue || g.AcademicSubSystemId == request.AcdemicSubsystemId.Value) &&
                 (!request.AcdemicsystemId.HasValue ||
                     g.AcademicSubSystem.AcademicsystemSubSystem.Any(a => a.AcademicSystemId == request.AcdemicsystemId.Value)),

             pageNumber: request.PageIndex,
             pageSize: request.PageSize,
             ref pagination,
             orderBy: g => g.Created,
             descending: false
         ).Select(x => new GetAllGradeDto
         {
             Id = x.Id,
             age = x.age,
             NameAr = x.NameAr,
             NameEn = x.NameEn,
             AcademicSubSystemGradeId = x.AcademicSubSystemId,

             AcademicSubSystemGradeDto = x.AcademicSubSystem == null
        ? null
        : new AcademicSubSystemGradeDto
        {
            Id = x.AcademicSubSystem.Id,
            NameAr = x.AcademicSubSystem.NameAr,
            NameEn = x.AcademicSubSystem.NameEn
        },

             AcademicSystemsDto = x.AcademicSubSystem != null
        ? x.AcademicSubSystem.AcademicsystemSubSystem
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
                return Result<GetlAllGradeResponse>.Error("NOT_FOUND");

            //var subSystemIds = grades.Select(g => g.AcademicSubSystemId).Distinct().ToList();
            //var subSystems = _unitOfWork.Repository<Domain.Entities.Education.AcademicSubSystem>()
            //    .GetAllAsTracking(
            //        where: s => subSystemIds.Contains(s.Id)
            //    )
            //    .ToList();

            //var subSystemSysIds = subSystems
            //    .SelectMany(s => s.AcademicsystemSubSystem.Select(ss => ss.AcademicSystemId))
            //    .Distinct()
            //    .ToList();
            //var systems = _unitOfWork.Repository<Domain.Entities.Education.AcademicSystem>()
            //    .GetAllAsTracking(
            //        where: sys => subSystemSysIds.Contains(sys.Id)
            //    )
            //    .ToList();

            //var gradeDtos = grades.Select(g =>
            //{
            //    var sub = subSystems.FirstOrDefault(s => s.Id == g.AcademicSubSystemId);

            //    var subDto = sub == null ? null : new AcademicSubSystemGradeDto
            //    {
            //        Id = sub.Id,
            //        NameAr = sub.NameAr,
            //        NameEn = sub.NameEn
            //    };

            //    // جلب AcademicSystem المرتبطة بالـ subSystem مع فلترة حسب AcdemicsystemId إذا موجود
            //    var sysDtos = sub?.AcademicsystemSubSystem
            //        .Where(ss => !request.AcdemicsystemId.HasValue || ss.AcademicSystemId == request.AcdemicsystemId.Value)
            //        .Select(ss =>
            //        {
            //            var system = systems.FirstOrDefault(sys => sys.Id == ss.AcademicSystemId);
            //            if (system == null) return null;

            //            return new AcademicSystemsGradeDto
            //            {
            //                Id = system.Id,
            //                NameAr = system.NameAr ?? "",
            //                NameEn = system.NameEn ?? ""
            //            };
            //        })
            //        .Where(dto => dto != null)
            //        .ToList() ?? new List<AcademicSystemsGradeDto>();

            //    return new GetAllGradeDto
            //    {
            //        Id = g.Id,
            //        NameAr = g.NameAr,
            //        NameEn = g.NameEn,
            //        age = g.age,
            //        AcademicSubSystemGradeId = g.AcademicSubSystemId,
            //        AcademicSubSystemGradeDto = subDto,
            //        AcademicSystemsDto = sysDtos
            //    };
            //}).ToList();

            var response = new GetlAllGradeResponse
            {
                gradeDtos = grades,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return Result<GetlAllGradeResponse>.Success(response, "RETRIEVED_SUCCESSFULLY");
        }
    }
}