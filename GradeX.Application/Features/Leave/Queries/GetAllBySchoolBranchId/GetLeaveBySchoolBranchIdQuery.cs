
namespace GradeX.Application.Features.Leaves.Queries.GetAll
{
    public class GetLeaveBySchoolBranchIdQuery : IRequest<Ardalis.Result.Result<GetAllLeaveDto>>
    {

        public Guid SchoolBrancheId { get; set; }


    }
}