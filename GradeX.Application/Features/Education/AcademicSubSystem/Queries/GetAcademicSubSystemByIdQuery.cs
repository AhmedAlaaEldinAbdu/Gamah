using GradeX.Application.Features.Education.AcademicSubSystem.Dtos;

namespace GradeX.Application.Features.Education.AcademicSubSystem.Queries.GetAcademicSubSystemById
{
    public class GetAcademicSubSystemByIdQuery : IRequest<Ardalis.Result.Result<AcademicSubSystemDto>>
    {
        public Guid Id { get; set; }
    }
    public class GetAcademicSubSystemByIdQueryHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetAcademicSubSystemByIdQuery, Ardalis.Result.Result<AcademicSubSystemDto>>
    {
        public async Task<Ardalis.Result.Result<AcademicSubSystemDto>> Handle(GetAcademicSubSystemByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Domain.Entities.Education.AcademicSubSystem>().GetByIdAsync(request.Id);

            if (entity == null)
                return Ardalis.Result.Result.Error(_localizer["NOT_FOUND"]);

            var dto = new AcademicSubSystemDto
            {
                Id = entity.Id,
                NameAr = entity.NameAr,
                NameEn = entity.NameEn
            };

            return Ardalis.Result.Result.Success(dto, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }
}
