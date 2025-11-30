using GradeX.Application.Features.Teachers.Dto;

namespace GradeX.Application.Features.Teachers.Query.GetPersonalDateById
{
    public class GetPersonalDateByIdQuery : IRequest<ResponseResult<GetPersonalDateByIdDto>>
    {
        public Guid Id { get; set; }
    }

}
