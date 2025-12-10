using GradeX.Application.Features.Education.Classroom.Dtos.Mobile;

namespace GradeX.Application.Features.Education.Classroom.Queries.GetAllMobile
{
    public class GetAllClassroomMobileQueryHandler(IUnitOfWork _unitOfWork)
        : IRequestHandler<GetAllClassroomMobileQuery, ResponseResult<GetAllClassroomMobileDto>>
    {
        public async Task<ResponseResult<GetAllClassroomMobileDto>> Handle(GetAllClassroomMobileQuery request, CancellationToken cancellationToken)
        {
            var lang = string.Equals(request.Language, "en", StringComparison.OrdinalIgnoreCase)
            ? "en"
            : "ar";

            var pagination = new PaginationResultDto();

            var items = _unitOfWork.Repository<Domain.Entities.Education.Classroom>()
                       .GetAllAsTracking(x =>
        (string.IsNullOrEmpty(request.Name) || x.Name.Contains(request.Name)) &&
        (!request.AcademicSystemId.HasValue || x.AcademicSystemId == request.AcademicSystemId.Value) &&
        (!request.GradeId.HasValue || x.GradeId == request.GradeId.Value), request.PageIndex, request.PageSize, ref pagination)
                      .Select(x => new ClassroomMobileDto
                      {
                          Id = x.Id,
                          Name = lang == "en" ? x.NameEn : x.Name,
                          AcademicSystemId = x.AcademicSystemId,
                          AcademicSystemName = lang == "en" ? x.AcademicSystem.NameEn : x.AcademicSystem.NameAr,
                          Alias = lang == "en" ? x.AliasEn : x.Alias,
                          CreationDate = x.Created,
                          GradeId = x.GradeId,
                          GradeName = lang == "en" ? x.Grade.NameEn : x.Grade.NameAr,
                          ImagePath = x.ImagePath,
                          Note = lang == "en" ? x.NoteEn : x.Note,
                          StudentNumber = x.StudentNumber,
                      })
                        .ToList();

            if (!items.Any())
                return ResponseResult<GetAllClassroomMobileDto>.Error("NOT_FOUND");


            var response = new GetAllClassroomMobileDto
            {
                Classrooms = items,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return ResponseResult<GetAllClassroomMobileDto>.Success(response, "RETRIEVED_SUCCESSFULLY");
        }
    }
}
