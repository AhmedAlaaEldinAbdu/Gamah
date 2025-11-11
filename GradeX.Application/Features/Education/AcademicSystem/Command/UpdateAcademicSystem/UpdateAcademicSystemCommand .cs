using GradeX.Application.Features.Education.AcademicSystem.Dtos;
using GradeX.Domain.Entities.Education;

namespace GradeX.Application.Features.Education.AcademicSystems.Command.UpdateAcademicSystem
{
    public class UpdateAcademicSystemCommand : IRequest<Ardalis.Result.Result<AcademicSystemDto>>
    {
        public AcademicSystemDto Dto { get; set; } = new();
    }

    public class UpdateAcademicSystemCommandHandler : IRequestHandler<UpdateAcademicSystemCommand, Ardalis.Result.Result<AcademicSystemDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateAcademicSystemCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Ardalis.Result.Result<AcademicSystemDto>> Handle(UpdateAcademicSystemCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var dto = request.Dto;

                // التحقق من وجود النظام
                var academicSystem = await _unitOfWork.Repository<Domain.Entities.Education.AcademicSystem>()
                    .GetByIdAsync(dto.Id);

                if (academicSystem == null)
                    return Ardalis.Result.Result.NotFound("Academic system not found");

                // تحديث الاسم
                academicSystem.NameAr = dto.NameAr;
                academicSystem.NameEn = dto.NameEn;

                // ---------------------
                // تحديث الـ SubSystems
                // ---------------------
                var existingSubRelations = await _unitOfWork.Repository<AcademicsystemSubSystem>()
                    .GetAllAsTracking(s => s.AcademicSystemId == dto.Id)
                    .ToListAsync(cancellationToken);

                await _unitOfWork.Repository<AcademicsystemSubSystem>()
                    .DeleteRangeAsync(existingSubRelations);

                if (dto.SubSystemIds != null && dto.SubSystemIds.Any())
                {
                    var newSubRelations = dto.SubSystemIds.Select(subId => new AcademicsystemSubSystem
                    {
                        AcademicSystemId = dto.Id,
                        AcademicSubSystemId = subId
                    }).ToList();

                    await _unitOfWork.Repository<AcademicsystemSubSystem>()
                        .AddRangeAsync(newSubRelations);
                }

                // ---------------------
                // تحديث الـ Countries
                // ---------------------
                var existingCountryRelations = await _unitOfWork.Repository<AcademicSystemCountry>()
                    .GetAllAsTracking(c => c.AcademicSystemId == dto.Id)
                    .ToListAsync(cancellationToken);

                await _unitOfWork.Repository<AcademicSystemCountry>()
                    .DeleteRangeAsync(existingCountryRelations);

                if (dto.CountryIds != null && dto.CountryIds.Any())
                {
                    var newCountryRelations = dto.CountryIds.Select(countryId => new AcademicSystemCountry
                    {
                        AcademicSystemId = dto.Id,
                        LKCountryId = countryId
                    }).ToList();

                    await _unitOfWork.Repository<AcademicSystemCountry>()
                        .AddRangeAsync(newCountryRelations);
                }

                // تحديث النظام
                await _unitOfWork.Repository<Domain.Entities.Education.AcademicSystem>().UpdateAsync(academicSystem);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();

                // تجهيز النتيجة
                var updatedDto = new AcademicSystemDto
                {
                    Id = academicSystem.Id,
                    NameAr = academicSystem.NameAr,
                    NameEn = academicSystem.NameEn,
                    SubSystemIds = dto.SubSystemIds,
                    CountryIds = dto.CountryIds
                };

                return Ardalis.Result.Result.Success(updatedDto, "UPDATED_SUCCESSFULLY");
            }
            catch (Exception ex)
            {
                return Ardalis.Result.Result.Error($"Error updating Academic System: {ex.Message}");
            }
        }
    }
}