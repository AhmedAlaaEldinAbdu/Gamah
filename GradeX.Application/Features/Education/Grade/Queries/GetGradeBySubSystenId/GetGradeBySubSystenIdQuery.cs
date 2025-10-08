using Ardalis.Result;
using Azure;
using GradeX.Application.Features.Education.Grade.Dtos;
using GradeX.Infrastructure.Repostories;
using GradeX.Infrastructure.UnitOfWorks;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace GradeX.Application.Features.Education.Grade.Queries.GetGradeBySubSystemId
{
    public class GetGradeBySubSystemIdQuery : IRequest<Result<GetlAllGradeResponse>>
    {
        public Guid AcademicSubSystemId { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
    }

    public class GetGradeBySubSystemIdQueryHandler(IUnitOfWork unitOfWork)
        : IRequestHandler<GetGradeBySubSystemIdQuery, Result<GetlAllGradeResponse>>
    {
        public async Task<Result<GetlAllGradeResponse>> Handle(GetGradeBySubSystemIdQuery request, CancellationToken cancellationToken)
        {
            var paginationInfo = new PaginationResultDto();

            var grades = await unitOfWork.Repository<Domain.Entities.Education.Grade>()
                .GetAllAsNoTracking(x => x.AcademicSubSystemId == request.AcademicSubSystemId , request.PageIndex, request.PageSize, ref paginationInfo)
                .Select(x => new GradeDto
                {
                    Id = x.Id,
                    NameAr = x.NameAr,
                    NameEn = x.NameEn,
                    age = x.age,
                    AcademicSubSystemId = x.AcademicSubSystemId
                })
                .ToListAsync(cancellationToken);

            if (grades == null || !grades.Any())
                return Result.Error("NOT_FOUND");
            var response = new GetlAllGradeResponse
            {
                gradeDtos = grades,
                TotalItems = paginationInfo.TotalItems,
                TotalPages = paginationInfo.TotalPages,
                PageIndex = paginationInfo.PageIndex,
                PageSize = paginationInfo.PageSize
            };

            return Result.Success(response, "RETRIEVED_SUCCESSFULY");
        }
    }
}
