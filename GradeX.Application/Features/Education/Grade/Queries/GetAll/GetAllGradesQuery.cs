using Ardalis.Result;
using GradeX.Application.Features.Education.Grade.Dtos;
using GradeX.Infrastructure.Repostories;
using GradeX.Infrastructure.UnitOfWorks;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace GradeX.Application.Features.Education.Grade.Queries.GetAllGrades
{
    public class GetAllGradesQuery : IRequest<Ardalis.Result.Result<GetlAllGradeResponse>>
    {
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
    }

    public class GetAllGradesQueryHandler : IRequestHandler<GetAllGradesQuery, Ardalis.Result.Result<GetlAllGradeResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetAllGradesQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Ardalis.Result.Result<GetlAllGradeResponse>> Handle(GetAllGradesQuery request, CancellationToken cancellationToken)
        {
            var paginationInfo = new PaginationResultDto();

            var grades = _unitOfWork
                .Repository<Domain.Entities.Education.Grade>()
                .GetAllAsNoTracking(request.PageIndex, request.PageSize, ref paginationInfo);
            if(grades == null|| !grades.Any())
            {
                return Ardalis.Result.Result.Error("NOT_FOUND");
            }

            var gradeDtos = grades.Select(g => new GradeDto
            {
                Id = g.Id,
                NameAr = g.NameAr,
                NameEn = g.NameEn,
                age = g.age,
                AcademicSubSystemId = g.AcademicSubSystemId
            }).ToList();

            var response = new GetlAllGradeResponse
            {
                gradeDtos = gradeDtos,
                TotalItems = paginationInfo.TotalItems,
                TotalPages = paginationInfo.TotalPages,
                PageIndex = paginationInfo.PageIndex,
                PageSize = paginationInfo.PageSize
            };

            return Ardalis.Result.Result.Success(response, "RETRIEVED_SUCCESSFULY");
        }
    }
}
