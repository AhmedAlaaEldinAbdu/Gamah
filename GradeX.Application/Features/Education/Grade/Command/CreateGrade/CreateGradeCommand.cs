using GradeX.Application.Features.Education.Grade.Dtos;
using GradeX.Infrastructure.UnitOfWorks;
using MediatR;
using Microsoft.EntityFrameworkCore;


namespace GradeX.Application.Features.Education.Grade.Command.CreateGrade
{
    public class CreateGradeCommand : IRequest<List<GradeDto>>
    {
        public List<CreateGradeDto> createGradeDtos { get; set; } = new();
    }

    public class CreateGradeCommandHandler : IRequestHandler<CreateGradeCommand, List<GradeDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateGradeCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<GradeDto>> Handle(CreateGradeCommand request, CancellationToken cancellationToken)
        {
            if (request.createGradeDtos == null || !request.createGradeDtos.Any())
                throw new ArgumentException("No grades provided");

            var subSystemIds = request.createGradeDtos
                .Select(x => x.AcademicSubSystemId)
                .Distinct()
                .ToList();

            var existingIds = await _unitOfWork.Repository<Domain.Entities.Education.AcademicSubSystem>()
                .GetAllNoTracking()
                .Where(x => subSystemIds.Contains(x.Id))
                .Select(x => x.Id)
                .ToListAsync(cancellationToken);

            var missingIds = subSystemIds.Except(existingIds).ToList();

            if (missingIds.Any())
            {
                throw new ArgumentException($"Some AcademicSubSystemIds do not exist: {string.Join(", ", missingIds)}");
            }

            var grades = request.createGradeDtos.Select(dto => new Domain.Entities.Education.Grade
            {
                NameAr = dto.NameAr,
                NameEn = dto.NameEn,
                age = dto.age,
                AcademicSubSystemId = dto.AcademicSubSystemId
            }).ToList();

            await _unitOfWork.Repository<Domain.Entities.Education.Grade>().AddRangeAsync(grades);
            await _unitOfWork.SaveChangesAsync();

            var resultDtos = grades.Select(g => new GradeDto
            {
                Id = g.Id,
                NameAr = g.NameAr,
                NameEn = g.NameEn,
                age = g.age,
                AcademicSubSystemId = g.AcademicSubSystemId
            }).ToList();

            return resultDtos;
        }
    }
}
