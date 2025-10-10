using GradeX.Application.Features.Education.AcademicSubSystem.Dtos;

namespace GradeX.Application.Features.Education.AcademicSubSystem.Commands.UpdateAcademicSubSystem
{
    public class UpdateAcademicSubSystemCommand : IRequest<Ardalis.Result.Result<AcademicSubSystemDto>>
    {
        public Guid Id { get; set; }
        public string NameAr { get; set; }
        public string NameEn { get; set; }
    }

    public class UpdateAcademicSubSystemCommandHandler : IRequestHandler<UpdateAcademicSubSystemCommand, Ardalis.Result.Result<AcademicSubSystemDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateAcademicSubSystemCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Ardalis.Result.Result<AcademicSubSystemDto>> Handle(UpdateAcademicSubSystemCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Domain.Entities.Education.AcademicSubSystem>().GetByIdAsync(request.Id);

            if (entity == null)
                return Ardalis.Result.Result.Error("NOT_FOUND");

            entity.NameAr = request.NameAr;
            entity.NameEn = request.NameEn;

            await _unitOfWork.Repository<Domain.Entities.Education.AcademicSubSystem>().UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = new AcademicSubSystemDto
            {
                Id = entity.Id,
                NameAr = entity.NameAr,
                NameEn = entity.NameEn
            };

            return Ardalis.Result.Result.Success(dto, "UPDATED_SUCCESSFULLY");
        }
    }
}
