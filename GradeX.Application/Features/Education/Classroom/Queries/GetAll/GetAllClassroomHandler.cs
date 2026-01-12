using Ardalis.Result;
using GradeX.Application.Features.Education.Grade.Dtos;
using GradeX.Domain.Entities.School;

namespace GradeX.Application.Features.Classrooms.Queries.GetAll
{
    public class GetAllClassroomHandler(IUnitOfWork _unitOfWork) : IRequestHandler<GetAllClassroomsQuery, ResponseResult<GetAllClassroomDto>>
    {
        public async Task<ResponseResult<GetAllClassroomDto>> Handle(GetAllClassroomsQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();

            Guid? academicSystemId = null;

        


            var items = _unitOfWork.Repository<Classroom>()
                       .GetAllAsTracking(x =>
        (string.IsNullOrEmpty(request.Name) || x.Name.Contains(request.Name)) &&
        (!request.AcademicSystemId.HasValue || x.AcademicSystemId == request.AcademicSystemId.Value) &&
        (!academicSystemId.HasValue || x.AcademicSystemId == academicSystemId.Value) &&
        (!request.GradeId.HasValue || x.GradeId == request.GradeId.Value), request.PageIndex, request.PageSize, ref pagination)
                      .Select(x => new ClassroomDto
                      {
                          Id = x.Id,
                          Name = x.Name,
                          NameEn = x.NameEn,
                          AcademicSystemId = x.AcademicSystemId,
                          AcademicSystemName = x.AcademicSystem.NameAr,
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

            if (!items.Any())
                return ResponseResult<GetAllClassroomDto>.Error("NOT_FOUND");


            var response = new GetAllClassroomDto
            {
                ClassroomDto = items,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return ResponseResult<GetAllClassroomDto>.Success(response, "RETRIEVED_SUCCESSFULLY");
        }
    }
}