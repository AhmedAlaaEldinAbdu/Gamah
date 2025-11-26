
namespace GradeX.Application.Features.LKQualifications.Queries.GetAll
{
    public class GetAllLKQualificationsQuery : IRequest<ResponseResult<GetAllLKQualificationDto>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;


    }
}