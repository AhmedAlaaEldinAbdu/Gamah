using Ardalis.Result;
using GradeX.Application.Features.Education.Grade.Dtos;
using GradeX.Infrastructure.UnitOfWorks;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace GradeX.Application.Features.Education.Grade.Queries.GetGradeById
{
    public class GetGradeByIdQuery : IRequest<Result< GradeDto>>
    {
        public Guid Id { get; set; }
    }

    public class GetGradeByIdQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetGradeByIdQuery, Result<GradeDto>>
    {
    

        public async Task<Result<GradeDto>> Handle(GetGradeByIdQuery request, CancellationToken cancellationToken)
        {
            var grade = await unitOfWork.Repository<Domain.Entities.Education.Grade>().GetByIdAsync(request.Id);

            if (grade == null)
                return Result.Error("NOT_FOUND");

            var response = new GradeDto
            {
                Id = grade.Id,
                NameAr = grade.NameAr,
                NameEn = grade.NameEn,
                age = grade.age,
                AcademicSubSystemId = grade.AcademicSubSystemId
            };
            return Result.Success(response, "RETRIEVED_SUCCESSFULY");

        }
    }
}
