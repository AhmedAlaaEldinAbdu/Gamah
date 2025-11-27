using GradeX.Application.Features.Teachers.TeacherAssignment.Dtos;
using GradeX.Domain.Entities.Teachers;

namespace GradeX.Application.Features.Teachers.TeacherAssignment.Queries.GetAllTeacherClass
{
    public class GetAllTeacherClassHandler(IUnitOfWork _unitOfWork) : IRequestHandler<GetAllTeacherClassQuery, ResponseResult<GetAllTeacherClassDto>>
    {


        public async Task<ResponseResult<GetAllTeacherClassDto>> Handle(GetAllTeacherClassQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var teacher = await _unitOfWork.Repository<Teacher>()
                                .GetAllAsTracking(t => t.Id == request.TeacherId)
                                .FirstOrDefaultAsync(cancellationToken);

                if (teacher == null)
                    return null;

                var assignments = teacher.TeacherAssignments;

                var entity = new GetAllTeacherClassDto
                {
                    GradeCount = assignments
                        .Select(a => a.GradeId)
                        .Distinct()
                        .Count(),

                    ClassRoomCount = assignments
                        .SelectMany(a => a.Classrooms)
                        .Select(c => c.ClassroomId)
                        .Distinct()
                        .Count(),

                    StudentCount = assignments
                        .SelectMany(a => a.Classrooms)
                        .Sum(c => c.Classroom.StudentNumber),

                    MaterailCount = assignments
                        .Select(a => a.MaterialId)
                        .Distinct()
                        .Count(),

                    BookCount = assignments
                        .SelectMany(a => a.Books)
                        .Select(b => b.BookId)
                        .Distinct()
                        .Count(),

                    Grades = assignments
                        .Select(a => a.Grade)
                        .Distinct()
                        .Where(g => string.IsNullOrEmpty(request.GradeName)
                                 || g.NameAr.Contains(request.GradeName))
                        .Select(g => new GradeAssinDto
                        {
                            Id = g.Id,
                            Name = g.NameAr,
                            NameEN=g.NameEn,

                            ClassRooms = assignments
                            .SelectMany(a => a.Classrooms)
                            .Select(a => a.Classroom)
                            .Distinct()
                                .Where(c => string.IsNullOrEmpty(request.ClassName)
                                         || c.Name.Contains(request.ClassName))
                                .Select(c => new ClassAssinDto
                                {
                                    Id = c.Id,
                                    Name = c.Name,
                                    NameEN=c.NameEn
                                    
                                }).ToList()
                        }).ToList()
                };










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