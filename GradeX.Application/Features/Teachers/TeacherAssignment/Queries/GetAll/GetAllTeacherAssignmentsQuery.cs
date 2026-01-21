
namespace GradeX.Application.Features.TeacherAssignments.Queries.GetAll
{
    public class GetAllTeacherAssignmentsQuery : IRequest<ResponseResult<GetAllTeacherAssignmentDto>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public Guid? TeacherId { get; set; }
        public string? TeacherName { get; set; }
        public Guid? GrageId { get; set; }
        public Guid? ClassId { get; set; }
        public Guid? MaterialId { get; set; }
        public Guid SchoolBranchesId { get; set; }



    }
}