using GradeX.Application.Features.Education.Grade.Dtos;


namespace GradeX.Application.Features.Education.Grade.Command.CreateGrade
{
    public class CreateGradeCommand : IRequest<Ardalis.Result.Result<List<GradeDto>>>
    {
        public List<CreateGradeDto> createGradeDtos { get; set; } = new();
    }

    public class CreateGradeCommandHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<CreateGradeCommand, Ardalis.Result.Result<List<GradeDto>>>
    {
        public async Task<Ardalis.Result.Result<List<GradeDto>>> Handle(CreateGradeCommand request, CancellationToken cancellationToken)
        {

            var grades = request.createGradeDtos.Select(dto => new Domain.Entities.Education.Grade
            {
                NameAr = dto.NameAr,
                NameEn = dto.NameEn,
                age = dto.age,
                AcademicSubSystemId = dto.AcademicSubSystemId
            }).ToList();

            await _unitOfWork.Repository<Domain.Entities.Education.Grade>().AddRangeAsync(grades);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();
            var resultDtos = grades.Select(g => new GradeDto
            {
                Id = g.Id,
                NameAr = g.NameAr,
                NameEn = g.NameEn,
                age = g.age,
                AcademicSubSystemId = g.AcademicSubSystemId
            }).ToList();

            return Ardalis.Result.Result.Success(resultDtos, _localizer["ADDED_SUCCESSFULY"]);
        }
    }
}
