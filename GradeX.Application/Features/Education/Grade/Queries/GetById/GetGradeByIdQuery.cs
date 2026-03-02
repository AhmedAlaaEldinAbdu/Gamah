using GradeX.Application.Features.Education.Grade.Dtos;

namespace GradeX.Application.Features.Education.Grade.Queries.GetGradeById
{
    public class GetGradeByIdQuery : IRequest<Ardalis.Result.Result<GetAllGradeDto>>
    {
        public Guid Id { get; set; }
    }

    public class GetGradeByIdQueryHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetGradeByIdQuery, Ardalis.Result.Result<GetAllGradeDto>>
    {
        public async Task<Ardalis.Result.Result<GetAllGradeDto>> Handle(GetGradeByIdQuery request, CancellationToken cancellationToken)
        {

            var grade = unitOfWork.Repository<Domain.Entities.Education.Grade>()
               .GetAllAsTracking(x => x.Id == request.Id)
            .Select(x => new GetAllGradeDto
            {
                Id = x.Id,
                age = x.age,
                NameAr = x.NameAr,
                CreatedDate = x.Created,
                NameEn = x.NameEn,
                AcademicSubSystemGradeId = x.AcademicSubSystemId,
                LKSchoolStageId = x.LKSchoolStageId,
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
.FirstOrDefault();
            if (grade == null)
                return Ardalis.Result.Result.Error(_localizer["NOT_FOUND"]);

          
            return Ardalis.Result.Result.Success(grade, _localizer["RETRIEVED_SUCCESSFULY"]);

        }
    }
}
