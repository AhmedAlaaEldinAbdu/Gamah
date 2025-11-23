
namespace GradeX.Application.Features.Leaves.Queries.GetAll
{
    public class GetAllLeavesQuery : IRequest<Ardalis.Result.Result<GetAllLeaveDto>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public Guid? LKCountryId { get; set; }


    }
}