
namespace GradeX.Application.Features.LKQualifications.Queries.GetById
{
    public class GetLKQualificationByIdQuery : IRequest<ResponseResult<LKQualificationDto>>
    {
        public Guid Id { get; set; }
    }
}