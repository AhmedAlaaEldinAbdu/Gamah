namespace GradeX.Application.Features.TeacherAssignments.Queries.GetById
{
    public class GetAcademicSystemByIdQueryHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetTeacherAssignmentByIdQuery, ResponseResult<TeacherAssignmentDto>>
    {
        public async Task<ResponseResult<TeacherAssignmentDto>> Handle(GetTeacherAssignmentByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = await _unitOfWork.Repository<TeacherAssignment>()
          .GetAllAsTracking(x => x.Id == request.Id)
          .Select(x => new TeacherAssignmentDto
          {
              SchoolBranchesId = x.SchoolBranchesId,
              Id = x.Id,
              TeacherId = x.TeacherId,
              TeacherName = x.Teacher.User.FullName,
              GradeId = x.GradeId,
              GradeNameAR = x.Grade.NameAr,
              GradeNameEN = x.Grade.NameEn,
              MaterialId = x.MaterialId,
              MaterialNameAR = x.Material.Name,
              MaterialNameEN = x.Material.NameEn,
              CountryCode = x.Teacher.User.CountryCode,
              phone = x.Teacher.User.PhoneNumber,
              Email = x.Teacher.User.Email,

              Classrooms = x.Classrooms
                  .Select(c => new ClassroomsDto
                  {
                      Id = c.Classroom.Id,
                      NameAR = c.Classroom.Name,
                      NameEN = c.Classroom.NameEn,

                  }).ToList(),

              Books = x.Books
                  .Select(b => new BooksDto
                  {
                      Id = b.Book.Id,
                      Name = b.Book.Name,
                  }).ToList()
          })
          .FirstOrDefaultAsync(cancellationToken);

                if (entity == null)
                    return ResponseResult<TeacherAssignmentDto>.Error(_localizer["NOT_FOUND"]);


                return ResponseResult<TeacherAssignmentDto>.Success(entity, _localizer["RETRIEVED_SUCCESSFULLY"]);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}