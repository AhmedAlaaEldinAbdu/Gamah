
namespace GradeX.Application.Features.TeacherAssignments.Queries.GetAll
{
    public class GetAllTeacherAssignmentHandler(IUnitOfWork _unitOfWork) : IRequestHandler<GetAllTeacherAssignmentsQuery, ResponseResult<GetAllTeacherAssignmentDto>>
    {


        public async Task<ResponseResult<GetAllTeacherAssignmentDto>> Handle(GetAllTeacherAssignmentsQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();

            var items = _unitOfWork.Repository<TeacherAssignment>()
                       .GetAllAsTracking(x=>x.TeacherId==request.TeacherId, request.PageIndex, request.PageSize, ref pagination)
                     .Select(x => new TeacherAssignmentDto
                     {
                         Id = x.Id,
                         TeacherId = x.TeacherId,
                         TeacherName = x.Teacher.User.FullName,
                         GradeId = x.GradeId,
                         GradeNameAR = x.Grade.NameAr,
                         GradeNameEN = x.Grade.NameEn,
                         MaterialId = x.MaterialId,
                         MaterialNameAR = x.Material.Name,
                         MaterialNameEN=x.Material.NameEn,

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
                              NameAR = b.Book.Name
                          }).ToList()
                             })
                                .ToList();



            if (!items.Any())
                return ResponseResult<GetAllTeacherAssignmentDto>.Error("NOT_FOUND");


            var response = new GetAllTeacherAssignmentDto
            {
                TeacherAssignmentDto = items,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return ResponseResult<GetAllTeacherAssignmentDto>.Success(response, "RETRIEVED_SUCCESSFULLY");
        }
    }

}