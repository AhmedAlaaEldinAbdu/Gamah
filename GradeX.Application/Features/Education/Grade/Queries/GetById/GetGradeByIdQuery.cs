using GradeX.Application.Features.Education.Grade.Dtos;

namespace GradeX.Application.Features.Education.Grade.Queries.GetGradeById
{
    public class GetGradeByIdQuery : IRequest<Ardalis.Result.Result<GradeDto>>
    {
        public Guid Id { get; set; }
    }

    public class GetGradeByIdQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetGradeByIdQuery, Ardalis.Result.Result<GradeDto>>
    {


        public async Task<Ardalis.Result.Result<GradeDto>> Handle(GetGradeByIdQuery request, CancellationToken cancellationToken)
        {
            var grade = await unitOfWork.Repository<Domain.Entities.Education.Grade>().GetByIdAsync(request.Id);

            if (grade == null)
                return Ardalis.Result.Result.Error("NOT_FOUND");

            var response = new GradeDto
            {
                Id = grade.Id,
                NameAr = grade.NameAr,
                NameEn = grade.NameEn,
                age = grade.age,
                AcademicSubSystemId = grade.AcademicSubSystemId
            };
            return Ardalis.Result.Result.Success(response, "RETRIEVED_SUCCESSFULY");

        }
    }
}
