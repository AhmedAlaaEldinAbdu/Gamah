
namespace GradeX.Application.Features.Classrooms.Queries.GetById
{
    public class GetAcademicSystemByIdQueryHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetClassroomByIdQuery, ResponseResult<ClassroomDto>>
    {
        public async Task<ResponseResult<ClassroomDto>> Handle(GetClassroomByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = await _unitOfWork.Repository<Classroom>()
                            .GetAllAsTracking(x => x.Id == request.Id)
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
                                StudentNumber = x.StudentNumber,

                            })
                            .FirstOrDefaultAsync(cancellationToken);


                if (entity == null)
                    return ResponseResult<ClassroomDto>.Error(_localizer["NOT_FOUND"]);


                return ResponseResult<ClassroomDto>.Success(entity, _localizer["RETRIEVED_SUCCESSFULLY"]);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

}