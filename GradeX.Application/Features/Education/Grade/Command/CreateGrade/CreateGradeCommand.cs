using Ardalis.Result;
using GradeX.Application.Features.Education.Grade.Dtos;
using GradeX.Infrastructure.UnitOfWorks;
using MediatR;
using Microsoft.EntityFrameworkCore;


namespace GradeX.Application.Features.Education.Grade.Command.CreateGrade
{
    public class CreateGradeCommand : IRequest<Ardalis.Result.Result<List<GradeDto>>>
    {
        public List<CreateGradeDto> createGradeDtos { get; set; } = new();
    }

    public class CreateGradeCommandHandler : IRequestHandler<CreateGradeCommand, Result<List<GradeDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateGradeCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<List<GradeDto>>> Handle(CreateGradeCommand request, CancellationToken cancellationToken)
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

            var resultDtos = grades.Select(g => new GradeDto
            {
                Id = g.Id,
                NameAr = g.NameAr,
                NameEn = g.NameEn,
                age = g.age,
                AcademicSubSystemId = g.AcademicSubSystemId
            }).ToList();

            return Result.Success(resultDtos, "ADDED_SUCCESSFULY");
        }
    }
}
