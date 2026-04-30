namespace GradeX.Application.Features.Classrooms.Queries.GetAll
{
    public class GetAllClassroomHandler(
        IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer) 
        : IRequestHandler<GetAllClassroomsQuery, ResponseResult<GetAllClassroomDto>>
    {
        public async Task<ResponseResult<GetAllClassroomDto>> Handle(GetAllClassroomsQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();


            var items = _unitOfWork.Repository<Classroom>()
                .GetAllAsTracking(x =>
                (string.IsNullOrEmpty(request.Name) || x.Name.Contains(request.Name)) &&
                (!request.AcademicSystemId.HasValue || x.AcademicSystemId == request.AcademicSystemId.Value) &&
                ( x.SchoolBrancheId == request.SchoolBranchId) &&
                (!request.GradeId.HasValue || x.GradeId == request.GradeId.Value), request.PageIndex, request.PageSize, ref pagination)
                      .Select(x => new ClassroomDto
                      {
                          Id = x.Id,
                          Name = x.Name,
                          NameEn = x.NameEn,
                          AcademicSystemId = x.AcademicSystemId,
                          AcademicSystemName = x.AcademicSystem.NameAr,
                          StudentPercentage = x.Students.Any() ? (int)((double)x.Students.Count / x.StudentNumber * 100) : 0,
                          Alias = x.Alias,
                          AliasEn = x.AliasEn,
                          CreationDate = x.Created,
                          GradeId = x.GradeId,
                          GradeName = x.Grade.NameAr,
                          ImagePath = x.ImagePath,
                          Note = x.Note,
                          NoteEn = x.NoteEn,
                          StudentNumber = x.StudentNumber
                      })
                        .ToList();

            //if (!items.Any())
            //    return ResponseResult<GetAllClassroomDto>.Error(_localizer["NOT_FOUND"]);
            var studentCounts = _unitOfWork.Repository<Domain.Entities.Students.Student>()
                .GetAllAsNoTracking(x => x.SchoolBrancheId == request.SchoolBranchId)
                .GroupBy(x => x.ClassroomId)
                .Select(g => new
                {
                    ClassroomId = g.Key,
                    Count = g.Count()
                })
                .ToDictionary(x => x.ClassroomId, x => x.Count);
            foreach (var item in items)
            {
                var students = studentCounts.ContainsKey(item.Id)
                    ? studentCounts[item.Id]
                    : 0;

                item.Percentage = item.StudentNumber > 0
                    ? ((decimal)students / item.StudentNumber) * 100
                    : 0;
            }
            var response = new GetAllClassroomDto
            {
                ClassroomDto = items,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return ResponseResult<GetAllClassroomDto>.Success(response, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }
}