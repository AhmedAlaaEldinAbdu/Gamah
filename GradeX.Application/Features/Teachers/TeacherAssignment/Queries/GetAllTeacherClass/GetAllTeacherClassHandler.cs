using GradeX.Application.Features.Teachers.TeacherAssignment.Dtos;

namespace GradeX.Application.Features.Teachers.TeacherAssignment.Queries.GetAllTeacherClass
{
    public class GetAllTeacherClassHandler(IUnitOfWork _unitOfWork) : IRequestHandler<GetAllTeacherClassQuery, ResponseResult<GetAllTeacherClassDto>>
    {


        public async Task<ResponseResult<GetAllTeacherClassDto>> Handle(GetAllTeacherClassQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = await _unitOfWork.Repository<Teacher>()
                                .GetAllAsTracking(t => t.Id == request.TeacherId)
                                .Select(t => new GetAllTeacherClassDto
                                {
                                    GradeCount = t.TeacherAssignments.Select(a => a.GradeId).Distinct().Count(),
                                    ClassRoomCount = t.TeacherAssignments
                                        .SelectMany(a => a.Classrooms)
                                        .Select(c => c.ClassroomId)
                                        .Distinct()
                                        .Count(),
                                    StudentCount = t.TeacherAssignments
                                        .SelectMany(a => a.Classrooms)
                                        .Select(c => c.Classroom)
                                        .Sum(c => c.StudentNumber),
                                    MaterailCount = t.TeacherAssignments.Select(a => a.MaterialId).Distinct().Count(),
                                    BookCount = t.TeacherAssignments
                                        .SelectMany(a => a.Books)   
                                        .Select(b => b.BookId)
                                        .Distinct()
                                        .Count(),

                                    Grades = t.TeacherAssignments
                                    .Select(a => a.Grade)
                                    .Distinct()
                                    .Select(g => new GradeAssinDto
                                    {
                                        Id = g.Id,
                                        Name = g.NameAr,
                                        ClassRooms = g.Classrooms
                                            .Where(c => string.IsNullOrEmpty(request.ClassName)
                                                     || c.Name.Contains(request.ClassName))
                                            .ToList()
                                            .Select(c => new ClassAssinDto
                                            {
                                                Id = c.Id,
                                                Name = c.Name
                                            }).ToList()
                                    })
                                    .Where(g => string.IsNullOrEmpty(request.GradeName)
                                             || g.Name.Contains(request.GradeName))
                                    .ToList()
                                                        })
                            .FirstOrDefaultAsync(cancellationToken);








                if (entity == null)
                    return ResponseResult<GetAllTeacherClassDto>.Error("NOT_FOUND");


                return ResponseResult<GetAllTeacherClassDto>.Success(entity, "RETRIEVED_SUCCESSFULLY");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

}