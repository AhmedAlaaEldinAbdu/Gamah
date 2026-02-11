

namespace GradeX.Application.Features.School.Preparation.Query.GetByIdMobile
{
    public class GetPreparationByIdMobileQuery : IRequest<TeacherResponseResult<Preparation.Dto.GetPreparationByIdMobileDto>>
    {
        public Guid Id { get; set; }

        public GetPreparationByIdMobileQuery(Guid id)
        {
            Id = id;
        }
    }
}
