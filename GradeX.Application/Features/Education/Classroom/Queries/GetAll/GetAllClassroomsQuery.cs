
namespace GradeX.Application.Features.Classrooms.Queries.GetAll
{
    public class GetAllClassroomsQuery : IRequest<ResponseResult<GetAllClassroomDto>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? Name { get; set; }
        public Guid? AcademicSystemId { get; set; }
        public Guid? GradeId { get; set; }
        public Guid? SchoolBranchId { get; set; }

    }
}