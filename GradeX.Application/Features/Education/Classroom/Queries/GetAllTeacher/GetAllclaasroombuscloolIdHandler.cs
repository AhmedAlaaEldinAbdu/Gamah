using GradeX.Application.Features.Education.Classroom.Dtos;

namespace GradeX.Application.Features.Education.Classroom.Queries.GetAllTeacher
{
    internal class GetAllclaasroombuscloolIdHandler(
        IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer ,ICurrentLanguage currentLanguage)
        : IRequestHandler<GetAllclaasroombuscloolIdQuery, TeacherResponseResult<List<ClassroomTeacherDto>>>
    {
        public async Task<TeacherResponseResult<List<ClassroomTeacherDto>>> Handle(GetAllclaasroombuscloolIdQuery request, CancellationToken cancellationToken)
        {
            var lang = currentLanguage.Language;

            var items = _unitOfWork.Repository<Domain.Entities.Education.Classroom>()
                .GetAllAsTracking(x =>
                (!request.StageId.HasValue || x.Grade.LKSchoolStageId == request.StageId.Value) &&
                (!request.SchoolBranchId.HasValue || x.SchoolBrancheId == request.SchoolBranchId.Value) &&
                (!request.GradeId.HasValue || x.GradeId == request.GradeId.Value))
                      .Select(x => new ClassroomTeacherDto
                      {
                          Id = x.Id,
                          Name =lang.Localize(x.Name,x.NameEn),
                   
                      })
                        .ToList();

  


        

            return TeacherResponseResult<List<ClassroomTeacherDto>>.Success(items, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }
}