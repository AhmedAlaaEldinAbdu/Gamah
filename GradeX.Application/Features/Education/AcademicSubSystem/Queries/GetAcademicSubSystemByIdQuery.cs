using Ardalis.Result;
using GradeX.Application.Features.Education.AcademicSubSystem.Dtos;
using GradeX.Infrastructure.UnitOfWorks;
using MediatR;

namespace GradeX.Application.Features.Education.AcademicSubSystem.Queries.GetAcademicSubSystemById
{
    public class GetAcademicSubSystemByIdQuery : IRequest<Result<AcademicSubSystemDto>>
    {
        public Guid Id { get; set; }
    }

    public class GetAcademicSubSystemByIdQueryHandler : IRequestHandler<GetAcademicSubSystemByIdQuery, Result<AcademicSubSystemDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetAcademicSubSystemByIdQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<AcademicSubSystemDto>> Handle(GetAcademicSubSystemByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Domain.Entities.Education.AcademicSubSystem>().GetByIdAsync(request.Id);

            if (entity == null)
                return Result.Error("NOT_FOUND");

            var dto = new AcademicSubSystemDto
            {
                Id = entity.Id,
                NameAr = entity.NameAr,
                NameEn = entity.NameEn
            };

            return Result.Success(dto, "RETRIEVED_SUCCESSFULLY");
        }
    }
}
