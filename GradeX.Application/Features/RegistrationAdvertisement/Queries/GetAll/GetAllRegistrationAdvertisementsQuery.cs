
namespace GradeX.Application.Features.RegistrationAdvertisements.Queries.GetAll
{
    public class GetAllRegistrationAdvertisementsQuery : IRequest<ResponseResult<GetAllRegistrationAdvertisementDto>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public Guid SchoolBranchesId { get; set; }



    }
}