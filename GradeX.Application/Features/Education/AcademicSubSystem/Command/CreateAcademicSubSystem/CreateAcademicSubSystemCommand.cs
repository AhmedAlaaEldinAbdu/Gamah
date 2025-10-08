using Ardalis.Result;
using GradeX.Application.Features.Education.AcademicSubSystem.Dtos;
using GradeX.Application.Features.Education.AcademicSubSystem.Validation;
using GradeX.Infrastructure.UnitOfWorks;
using MediatR;
using System.Text.Json;

namespace GradeX.Application.Features.Education.AcademicSubSystem.Commands.CreateAcademicSubSystem
{
    public class CreateAcademicSubSystemCommand : IRequest<Result<AcademicSubSystemDto>>
    {
        public string NameAr { get; set; }
        public string NameEn { get; set; }
    }

    public class CreateAcademicSubSystemCommandHandler : IRequestHandler<CreateAcademicSubSystemCommand, Result<AcademicSubSystemDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateAcademicSubSystemCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<AcademicSubSystemDto>> Handle(CreateAcademicSubSystemCommand request, CancellationToken cancellationToken)
        {
            

            var entity = new Domain.Entities.Education.AcademicSubSystem
            {
                NameAr = request.NameAr,
                NameEn = request.NameEn
            };

            await _unitOfWork.Repository<Domain.Entities.Education.AcademicSubSystem>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();

            var dto = new AcademicSubSystemDto
            {
                Id = entity.Id,
                NameAr = entity.NameAr,
                NameEn = entity.NameEn
            };

            return Result.Success(dto, "ADDED_SUCCESSFULY");
        }
    }
}
