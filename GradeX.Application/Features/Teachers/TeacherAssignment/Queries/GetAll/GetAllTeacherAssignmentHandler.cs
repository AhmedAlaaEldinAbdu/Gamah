
namespace GradeX.Application.Features.TeacherAssignments.Queries.GetAll
{
    public class GetAllTeacherAssignmentHandler(IUnitOfWork _unitOfWork) : IRequestHandler<GetAllTeacherAssignmentsQuery, ResponseResult<GetAllTeacherAssignmentDto>>
    {


        public async Task<ResponseResult<GetAllTeacherAssignmentDto>> Handle(GetAllTeacherAssignmentsQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();

                                var items = _unitOfWork.Repository<TeacherAssignment>()
                         .GetAllAsTracking(
                             a =>
                                a.SchoolBranchesId == request.SchoolBranchesId &&

                             (  request.TeacherId==null||  a.TeacherId == request.TeacherId) &&

                                 (string.IsNullOrEmpty(request.TeacherName)
                                     || a.Teacher.User.FullName.Contains( request.TeacherName)) &&

                                 (request.GrageId == null
                                     || a.GradeId == request.GrageId) &&

                                 (request.MaterialId == null
                                     || a.MaterialId == request.MaterialId) &&

                                 (request.ClassId == null
                                     || a.Classrooms.Any(c => c.Id == request.ClassId)),

                             request.PageIndex,
                             request.PageSize,
                             ref pagination
                         )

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
                         SchoolBranchesId=x.SchoolBranchesId,
                         CountryCode=x.Teacher.User.CountryCode,
                         phone=x.Teacher.User.PhoneNumber,
                         Email=x.Teacher.User.Email,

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
                              Name = b.Book.Name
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