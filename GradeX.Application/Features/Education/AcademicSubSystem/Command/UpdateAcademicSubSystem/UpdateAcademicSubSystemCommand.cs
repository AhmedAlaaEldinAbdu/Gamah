using Ardalis.Result;
using GradeX.Application.Features.Education.AcademicSubSystem.Dtos;
using GradeX.Infrastructure.UnitOfWorks;
using MediatR;

namespace GradeX.Application.Features.Education.AcademicSubSystem.Commands.UpdateAcademicSubSystem
{
    public class UpdateAcademicSubSystemCommand : IRequest<Result<AcademicSubSystemDto>>
    {
        public Guid Id { get; set; }
        public string NameAr { get; set; }
        public string NameEn { get; set; }
    }

    public class UpdateAcademicSubSystemCommandHandler : IRequestHandler<UpdateAcademicSubSystemCommand, Result<AcademicSubSystemDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateAcademicSubSystemCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<AcademicSubSystemDto>> Handle(UpdateAcademicSubSystemCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Domain.Entities.Education.AcademicSubSystem>().GetByIdAsync(request.Id);

            if (entity == null)
                return Result.Error("NOT_FOUND");

            entity.NameAr = request.NameAr;
            entity.NameEn = request.NameEn;

        await    _unitOfWork.Repository<Domain.Entities.Education.AcademicSubSystem>().UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();

            var dto = new AcademicSubSystemDto
            {
                Id = entity.Id,
                NameAr = entity.NameAr,
                NameEn = entity.NameEn
            };

            return Result.Success(dto, "UPDATED_SUCCESSFULLY");
        }
    }
}
