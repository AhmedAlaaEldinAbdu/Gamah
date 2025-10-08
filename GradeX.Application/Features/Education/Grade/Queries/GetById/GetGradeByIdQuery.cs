using GradeX.Application.Features.Education.Grade.Dtos;
using GradeX.Infrastructure.UnitOfWorks;
using MediatR;

namespace GradeX.Application.Features.Education.Grade.Queries.GetGradeById
{
    public class GetGradeByIdQuery : IRequest<GradeDto?>
    {
        public Guid Id { get; set; }
    }

    public class GetGradeByIdQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetGradeByIdQuery, GradeDto?>
    {
    

        public async Task<GradeDto?> Handle(GetGradeByIdQuery request, CancellationToken cancellationToken)
        {
            var grade = await unitOfWork.Repository<Domain.Entities.Education.Grade>().GetByIdAsync(request.Id);

            if (grade == null)
                return null;

            return new GradeDto
            {
                Id = grade.Id,
                NameAr = grade.NameAr,
                NameEn = grade.NameEn,
                age = grade.age,
                AcademicSubSystemId = grade.AcademicSubSystemId
            };
        }
    }
}
