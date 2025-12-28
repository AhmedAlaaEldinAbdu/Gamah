

namespace GradeX.Application.Features.School.Preparation.Query.GetById
{
    public class GetPreparationByIdQuery : IRequest<ResponseResult<Preparation.Dto.PreparationDto>>
    {
        public Guid Id { get; set; }

        public GetPreparationByIdQuery(Guid id)
        {
            Id = id;
        }
    }
}
