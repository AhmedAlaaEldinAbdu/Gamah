using GradeX.Application.Features.Student.Dtos;

namespace GradeX.Application.Features.Student.Queries.GetByClassroomId
{
    public class GetByClassroomIdHandler(IUnitOfWork _unitOfWork)
        : IRequestHandler<GetByClassroomIdQuery, TeacherResponseResult<List<GetByClassroomDto>>>
    {
        public async Task<TeacherResponseResult<List<GetByClassroomDto>>> Handle(GetByClassroomIdQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();

            var items = _unitOfWork.Repository<Domain.Entities.Students.Student>()
                       .GetAllAsTracking(x => x.ClassroomId == request.ClassroomId)
                      .Select(x => new GetByClassroomDto
                      {
                          Id = x.Id,
                          Name=x.FirstName+" "+x.SecondName+" "+x.ThirdName+" "+x.FourthName,
                       
                      })
                        .ToList();


     
            return TeacherResponseResult<List<GetByClassroomDto>>.Success(items, "RETRIEVED_SUCCESSFULLY");
        }
    }
}