using GradeX.Application.Features.Education.AcademicSubSystem.Dtos;

namespace GradeX.Application.Features.Education.AcademicSubSystem.Commands.CreateAcademicSubSystem
{
    public class CreateAcademicSubSystemCommand : IRequest<Ardalis.Result.Result<AcademicSubSystemDto>>
    {
        public string NameAr { get; set; }
        public string NameEn { get; set; }
    }

    public class CreateAcademicSubSystemCommandHandler : IRequestHandler<CreateAcademicSubSystemCommand, Ardalis.Result.Result<AcademicSubSystemDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateAcademicSubSystemCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Ardalis.Result.Result<AcademicSubSystemDto>> Handle(CreateAcademicSubSystemCommand request, CancellationToken cancellationToken)
        {


            var entity = new Domain.Entities.Education.AcademicSubSystem
            {
                NameAr = request.NameAr,
                NameEn = request.NameEn
            };

            await _unitOfWork.Repository<Domain.Entities.Education.AcademicSubSystem>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = new AcademicSubSystemDto
            {
                Id = entity.Id,
                NameAr = entity.NameAr,
                NameEn = entity.NameEn
            };

            return Ardalis.Result.Result.Success(dto, "ADDED_SUCCESSFULY");
        }
    }
}
